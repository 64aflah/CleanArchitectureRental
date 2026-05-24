using AutoMapper;
using RentalProperty.Application.DTOs;
using RentalProperty.Domain.Entities;

namespace RentalProperty.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for mapping between domain entities and DTOs
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ========================
            // Property Mappings
            // ========================
            CreateMap<Property, PropertyResponseDto>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Owner!.Name));

            CreateMap<CreatePropertyDto, Property>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Owner, opt => opt.Ignore())
                .ForMember(dest => dest.Bookings, opt => opt.Ignore());

            CreateMap<UpdatePropertyDto, Property>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Owner, opt => opt.Ignore())
                .ForMember(dest => dest.Bookings, opt => opt.Ignore());

            // ========================
            // Booking Mappings
            // ========================
            CreateMap<Booking, BookingResponseDto>()
                .ForMember(dest => dest.PropertyTitle, opt => opt.MapFrom(src => src.Property!.Title))
                .ForMember(dest => dest.RenterName, opt => opt.MapFrom(src => src.Renter!.Name))
                .ForMember(dest => dest.RenterEmail, opt => opt.MapFrom(src => src.Renter!.Email));

            CreateMap<CreateBookingDto, Booking>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => "Pending"))
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Property, opt => opt.Ignore())
                .ForMember(dest => dest.Renter, opt => opt.Ignore())
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes ?? string.Empty));

            CreateMap<UpdateBookingStatusDto, Booking>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Property, opt => opt.Ignore())
                .ForMember(dest => dest.Renter, opt => opt.Ignore())
                .ForMember(dest => dest.MoveInDate, opt => opt.Ignore())
                .ForMember(dest => dest.MoveOutDate, opt => opt.Ignore())
                .ForMember(dest => dest.PropertyId, opt => opt.Ignore())
                .ForMember(dest => dest.RenterId, opt => opt.Ignore())
                .ForMember(dest => dest.Notes, opt => opt.Ignore());

            // ========================
            // User Mappings
            // ========================
            CreateMap<User, UserResponseDto>();

            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.OwnedProperties, opt => opt.Ignore())
                .ForMember(dest => dest.Bookings, opt => opt.Ignore());
        }
    }

    /// <summary>
    /// DTO for user response
    /// </summary>
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
