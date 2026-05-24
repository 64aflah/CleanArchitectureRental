using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using RentalProperty.Application.CQRS.Properties.Commands;
using RentalProperty.Application.DTOs;
using RentalProperty.Infrastructure.Data;

namespace RentalProperty.API.Handlers
{
    /// <summary>
    /// Command handlers for Property operations using LINQ and EF Core
    /// </summary>
    public class CreatePropertyCommandHandler : IRequestHandler<CreatePropertyCommand, PropertyResponseDto>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CreatePropertyCommandHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PropertyResponseDto> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
        {
            var property = _mapper.Map<Domain.Entities.Property>(request.PropertyData);
            property.OwnerId = request.OwnerId;
            property.IsActive = true;
            property.CreatedAt = DateTime.UtcNow;
            property.UpdatedAt = DateTime.UtcNow;

            _context.Properties.Add(property);
            await _context.SaveChangesAsync(cancellationToken);

            await _context.Entry(property).Reference(p => p.Owner).LoadAsync(cancellationToken);

            return _mapper.Map<PropertyResponseDto>(property);
        }
    }

    public class UpdatePropertyCommandHandler : IRequestHandler<UpdatePropertyCommand, PropertyResponseDto>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UpdatePropertyCommandHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PropertyResponseDto> Handle(UpdatePropertyCommand request, CancellationToken cancellationToken)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == request.PropertyData.Id && p.OwnerId == request.OwnerId, cancellationToken)
                ?? throw new InvalidOperationException("Property not found or unauthorized");

            _mapper.Map(request.PropertyData, property);
            property.UpdatedAt = DateTime.UtcNow;

            _context.Properties.Update(property);
            await _context.SaveChangesAsync(cancellationToken);

            await _context.Entry(property).Reference(p => p.Owner).LoadAsync(cancellationToken);

            return _mapper.Map<PropertyResponseDto>(property);
        }
    }

    public class DeletePropertyCommandHandler : IRequestHandler<DeletePropertyCommand, bool>
    {
        private readonly AppDbContext _context;

        public DeletePropertyCommandHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeletePropertyCommand request, CancellationToken cancellationToken)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == request.PropertyId && p.OwnerId == request.OwnerId, cancellationToken)
                ?? throw new InvalidOperationException("Property not found or unauthorized");

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }

    public class TogglePropertyActiveCommandHandler : IRequestHandler<TogglePropertyActiveCommand, PropertyResponseDto>
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public TogglePropertyActiveCommandHandler(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PropertyResponseDto> Handle(TogglePropertyActiveCommand request, CancellationToken cancellationToken)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.Id == request.PropertyId && p.OwnerId == request.OwnerId, cancellationToken)
                ?? throw new InvalidOperationException("Property not found or unauthorized");

            property.IsActive = request.IsActive;
            property.UpdatedAt = DateTime.UtcNow;

            _context.Properties.Update(property);
            await _context.SaveChangesAsync(cancellationToken);

            await _context.Entry(property).Reference(p => p.Owner).LoadAsync(cancellationToken);

            return _mapper.Map<PropertyResponseDto>(property);
        }
    }
}
