using RentalProperty.Application.DTOs;
using RentalProperty.Application.Interfaces;
using RentalProperty.Domain.Entities;

namespace RentalProperty.Application.Services
{
    /// <summary>
    /// Property service implementation
    /// Handles all property-related business logic
    /// </summary>
    public class PropertyService : IPropertyService
    {
        private readonly IRepository<Property> _propertyRepository;
        private readonly IRepository<User> _userRepository;

        public PropertyService(
            IRepository<Property> propertyRepository,
            IRepository<User> userRepository)
        {
            _propertyRepository = propertyRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Gets all properties
        /// </summary>
        public async Task<IEnumerable<PropertyResponseDto>> GetAllPropertiesAsync()
        {
            var properties = await _propertyRepository.GetAllAsync();
            return properties.Select(p => MapToResponseDto(p)).ToList();
        }

        /// <summary>
        /// Gets only active properties
        /// </summary>
        public async Task<IEnumerable<PropertyResponseDto>> GetActivePropertiesAsync()
        {
            var properties = await _propertyRepository.FindAsync(p => p.IsActive);
            return properties.Select(p => MapToResponseDto(p)).ToList();
        }

        /// <summary>
        /// Gets a property by ID
        /// </summary>
        public async Task<PropertyResponseDto?> GetPropertyByIdAsync(int propertyId)
        {
            var property = await _propertyRepository.GetByIdAsync(propertyId);
            return property != null ? MapToResponseDto(property) : null;
        }

        /// <summary>
        /// Gets all properties owned by a user
        /// </summary>
        public async Task<IEnumerable<PropertyResponseDto>> GetPropertiesByOwnerAsync(int ownerId)
        {
            var properties = await _propertyRepository.FindAsync(p => p.OwnerId == ownerId);
            return properties.Select(p => MapToResponseDto(p)).ToList();
        }

        /// <summary>
        /// Creates a new property
        /// </summary>
        public async Task<PropertyResponseDto> CreatePropertyAsync(CreatePropertyDto createDto, int ownerId)
        {
            var property = new Property
            {
                Title = createDto.Title,
                Description = createDto.Description,
                Address = createDto.Address,
                Price = createDto.Price,
                Bedrooms = createDto.Bedrooms,
                Bathrooms = createDto.Bathrooms,
                PropertyType = createDto.PropertyType,
                ImageUrl = createDto.ImageUrl,
                OwnerId = ownerId,
                IsActive = true
            };

            await _propertyRepository.AddAsync(property);
            return MapToResponseDto(property);
        }

        /// <summary>
        /// Updates an existing property
        /// </summary>
        public async Task<PropertyResponseDto?> UpdatePropertyAsync(UpdatePropertyDto updateDto, int ownerId)
        {
            var property = await _propertyRepository.GetByIdAsync(updateDto.Id);

            if (property == null || property.OwnerId != ownerId)
            {
                return null; // Unauthorized or not found
            }

            property.Title = updateDto.Title;
            property.Description = updateDto.Description;
            property.Address = updateDto.Address;
            property.Price = updateDto.Price;
            property.Bedrooms = updateDto.Bedrooms;
            property.Bathrooms = updateDto.Bathrooms;
            property.PropertyType = updateDto.PropertyType;
            property.ImageUrl = updateDto.ImageUrl;
            property.UpdatedAt = DateTime.UtcNow;

            await _propertyRepository.UpdateAsync(property);
            return MapToResponseDto(property);
        }

        /// <summary>
        /// Deletes a property
        /// </summary>
        public async Task<bool> DeletePropertyAsync(int propertyId, int ownerId)
        {
            var property = await _propertyRepository.GetByIdAsync(propertyId);

            if (property == null || property.OwnerId != ownerId)
            {
                return false; // Unauthorized or not found
            }

            await _propertyRepository.DeleteAsync(propertyId);
            return true;
        }

        /// <summary>
        /// Toggles property active status
        /// </summary>
        public async Task<PropertyResponseDto?> TogglePropertyStatusAsync(int propertyId, bool isActive)
        {
            var property = await _propertyRepository.GetByIdAsync(propertyId);

            if (property == null)
            {
                return null;
            }

            property.IsActive = isActive;
            property.UpdatedAt = DateTime.UtcNow;

            await _propertyRepository.UpdateAsync(property);
            return MapToResponseDto(property);
        }

        /// <summary>
        /// Maps Property entity to PropertyResponseDto
        /// </summary>
        private PropertyResponseDto MapToResponseDto(Property property)
        {
            return new PropertyResponseDto
            {
                Id = property.Id,
                Title = property.Title,
                Description = property.Description,
                Address = property.Address,
                Price = property.Price,
                Bedrooms = property.Bedrooms,
                Bathrooms = property.Bathrooms,
                PropertyType = property.PropertyType,
                ImageUrl = property.ImageUrl,
                IsActive = property.IsActive,
                OwnerId = property.OwnerId,
                OwnerName = property.Owner?.Name ?? "Unknown",
                CreatedAt = property.CreatedAt,
                UpdatedAt = property.UpdatedAt
            };
        }
    }
}
