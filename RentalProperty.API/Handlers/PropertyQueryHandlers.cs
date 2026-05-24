using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RentalProperty.Application.CQRS.Properties.Queries;
using RentalProperty.Application.DTOs;
using RentalProperty.Infrastructure.Data;

namespace RentalProperty.API.Handlers
{
    /// <summary>
    /// Query handlers for Property operations using LINQ and EF Core
    /// </summary>
    public class GetAllPropertiesQueryHandler : IRequestHandler<GetAllPropertiesQuery, List<PropertyResponseDto>>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GetAllPropertiesQueryHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PropertyResponseDto>> Handle(GetAllPropertiesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Properties.Include(p => p.Owner).AsQueryable();

            if (request.OwnerId.HasValue)
                query = query.Where(p => p.OwnerId == request.OwnerId.Value);

            if (request.IsActive.HasValue)
                query = query.Where(p => p.IsActive == request.IsActive.Value);

            var properties = await query.ToListAsync(cancellationToken);
            return _mapper.Map<List<PropertyResponseDto>>(properties);
        }
    }

    public class GetPropertyByIdQueryHandler : IRequestHandler<GetPropertyByIdQuery, PropertyResponseDto?>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GetPropertyByIdQueryHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PropertyResponseDto?> Handle(GetPropertyByIdQuery request, CancellationToken cancellationToken)
        {
            var property = await _context.Properties
                .Include(p => p.Owner)
                .FirstOrDefaultAsync(p => p.Id == request.PropertyId, cancellationToken);

            return property == null ? null : _mapper.Map<PropertyResponseDto>(property);
        }
    }

    public class SearchPropertiesQueryHandler : IRequestHandler<SearchPropertiesQuery, List<PropertyResponseDto>>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public SearchPropertiesQueryHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PropertyResponseDto>> Handle(SearchPropertiesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Properties.Include(p => p.Owner).AsQueryable();

            if (!string.IsNullOrEmpty(request.Title))
                query = query.Where(p => p.Title.Contains(request.Title));

            if (!string.IsNullOrEmpty(request.Address))
                query = query.Where(p => p.Address.Contains(request.Address));

            if (request.MinPrice.HasValue)
                query = query.Where(p => p.Price >= request.MinPrice.Value);

            if (request.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= request.MaxPrice.Value);

            if (!string.IsNullOrEmpty(request.PropertyType))
                query = query.Where(p => p.PropertyType == request.PropertyType);

            query = query
                .OrderByDescending(p => p.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize);

            var properties = await query.ToListAsync(cancellationToken);
            return _mapper.Map<List<PropertyResponseDto>>(properties);
        }
    }

    public class GetPropertiesByOwnerQueryHandler : IRequestHandler<GetPropertiesByOwnerQuery, List<PropertyResponseDto>>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public GetPropertiesByOwnerQueryHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PropertyResponseDto>> Handle(GetPropertiesByOwnerQuery request, CancellationToken cancellationToken)
        {
            var properties = await _context.Properties
                .Include(p => p.Owner)
                .Where(p => p.OwnerId == request.OwnerId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync(cancellationToken);

            return _mapper.Map<List<PropertyResponseDto>>(properties);
        }
    }
}
