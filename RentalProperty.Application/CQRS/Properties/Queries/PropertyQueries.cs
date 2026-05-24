using RentalProperty.Application.DTOs;

namespace RentalProperty.Application.CQRS.Properties.Queries
{
    /// <summary>
    /// Query to get all properties with LINQ support
    /// </summary>
    public class GetAllPropertiesQuery : IQuery<List<PropertyResponseDto>>
    {
        public int? OwnerId { get; set; }
        public bool? IsActive { get; set; }
    }

    /// <summary>
    /// Query to get a property by ID
    /// </summary>
    public class GetPropertyByIdQuery : IQuery<PropertyResponseDto?>
    {
        public int PropertyId { get; set; }

        public GetPropertyByIdQuery(int propertyId)
        {
            PropertyId = propertyId;
        }
    }

    /// <summary>
    /// Query to search properties with LINQ filtering
    /// </summary>
    public class SearchPropertiesQuery : IQuery<List<PropertyResponseDto>>
    {
        public string? Title { get; set; }
        public string? Address { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string? PropertyType { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    /// Query to get properties by owner
    /// </summary>
    public class GetPropertiesByOwnerQuery : IQuery<List<PropertyResponseDto>>
    {
        public int OwnerId { get; set; }

        public GetPropertiesByOwnerQuery(int ownerId)
        {
            OwnerId = ownerId;
        }
    }
}
