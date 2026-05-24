using RentalProperty.Application.DTOs;

namespace RentalProperty.Application.CQRS.Properties.Commands
{
    /// <summary>
    /// Command to create a new property
    /// </summary>
    public class CreatePropertyCommand : ICommand<PropertyResponseDto>
    {
        public CreatePropertyDto PropertyData { get; set; }
        public int OwnerId { get; set; }

        public CreatePropertyCommand(CreatePropertyDto propertyData, int ownerId)
        {
            PropertyData = propertyData;
            OwnerId = ownerId;
        }
    }

    /// <summary>
    /// Command to update an existing property
    /// </summary>
    public class UpdatePropertyCommand : ICommand<PropertyResponseDto>
    {
        public UpdatePropertyDto PropertyData { get; set; }
        public int OwnerId { get; set; }

        public UpdatePropertyCommand(UpdatePropertyDto propertyData, int ownerId)
        {
            PropertyData = propertyData;
            OwnerId = ownerId;
        }
    }

    /// <summary>
    /// Command to delete a property
    /// </summary>
    public class DeletePropertyCommand : ICommand<bool>
    {
        public int PropertyId { get; set; }
        public int OwnerId { get; set; }

        public DeletePropertyCommand(int propertyId, int ownerId)
        {
            PropertyId = propertyId;
            OwnerId = ownerId;
        }
    }

    /// <summary>
    /// Command to activate/deactivate a property
    /// </summary>
    public class TogglePropertyActiveCommand : ICommand<PropertyResponseDto>
    {
        public int PropertyId { get; set; }
        public bool IsActive { get; set; }
        public int OwnerId { get; set; }

        public TogglePropertyActiveCommand(int propertyId, bool isActive, int ownerId)
        {
            PropertyId = propertyId;
            IsActive = isActive;
            OwnerId = ownerId;
        }
    }
}
