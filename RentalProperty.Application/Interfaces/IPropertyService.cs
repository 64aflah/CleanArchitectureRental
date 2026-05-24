using RentalProperty.Application.DTOs;

namespace RentalProperty.Application.Interfaces
{
    /// <summary>
    /// Interface for property service operations
    /// </summary>
    public interface IPropertyService
    {
        /// <summary>
        /// Gets all properties
        /// </summary>
        Task<IEnumerable<PropertyResponseDto>> GetAllPropertiesAsync();

        /// <summary>
        /// Gets only active properties
        /// </summary>
        Task<IEnumerable<PropertyResponseDto>> GetActivePropertiesAsync();

        /// <summary>
        /// Gets a property by ID
        /// </summary>
        Task<PropertyResponseDto?> GetPropertyByIdAsync(int propertyId);

        /// <summary>
        /// Gets all properties owned by a user
        /// </summary>
        Task<IEnumerable<PropertyResponseDto>> GetPropertiesByOwnerAsync(int ownerId);

        /// <summary>
        /// Creates a new property
        /// </summary>
        Task<PropertyResponseDto> CreatePropertyAsync(CreatePropertyDto createDto, int ownerId);

        /// <summary>
        /// Updates an existing property
        /// </summary>
        Task<PropertyResponseDto?> UpdatePropertyAsync(UpdatePropertyDto updateDto, int ownerId);

        /// <summary>
        /// Deletes a property
        /// </summary>
        Task<bool> DeletePropertyAsync(int propertyId, int ownerId);

        /// <summary>
        /// Toggles property active status
        /// </summary>
        Task<PropertyResponseDto?> TogglePropertyStatusAsync(int propertyId, bool isActive);
    }
}
