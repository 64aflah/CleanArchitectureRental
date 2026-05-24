using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using RentalProperty.Application.DTOs;
using RentalProperty.Application.Interfaces;

namespace RentalProperty.API.Controllers
{
    /// <summary>
    /// Property controller handling property operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly IPropertyService _propertyService;

        public PropertyController(IPropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        /// <summary>
        /// Gets all properties (paginated)
        /// GET: api/property
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiListResponseDto<PropertyResponseDto>>> GetAllProperties()
        {
            var properties = await _propertyService.GetAllPropertiesAsync();
            return Ok(new ApiListResponseDto<PropertyResponseDto>
            {
                Success = true,
                Message = "Properties retrieved successfully",
                Data = properties,
                TotalCount = properties.Count()
            });
        }

        /// <summary>
        /// Gets only active properties
        /// GET: api/property/active
        /// </summary>
        [HttpGet("active")]
        public async Task<ActionResult<ApiListResponseDto<PropertyResponseDto>>> GetActiveProperties()
        {
            var properties = await _propertyService.GetActivePropertiesAsync();
            return Ok(new ApiListResponseDto<PropertyResponseDto>
            {
                Success = true,
                Message = "Active properties retrieved successfully",
                Data = properties,
                TotalCount = properties.Count()
            });
        }

        /// <summary>
        /// Gets a specific property by ID
        /// GET: api/property/{id}
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponseDto<PropertyResponseDto>>> GetPropertyById(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            return property != null ? Ok(new ApiResponseDto<PropertyResponseDto>
            {
                Success = true,
                Message = "Property retrieved successfully",
                Data = property
            }) : NotFound(new ApiResponseDto<object>
            {
                Success = false,
                Message = "Property not found"
            });
        }

        /// <summary>
        /// Gets properties owned by authenticated user
        /// GET: api/property/owner/me
        /// </summary>
        [Authorize]
        [HttpGet("owner/me")]
        public async Task<ActionResult<ApiListResponseDto<PropertyResponseDto>>> GetMyProperties()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "User not authenticated"
                });
            }

            var properties = await _propertyService.GetPropertiesByOwnerAsync(userId);
            return Ok(new ApiListResponseDto<PropertyResponseDto>
            {
                Success = true,
                Message = "Your properties retrieved successfully",
                Data = properties,
                TotalCount = properties.Count()
            });
        }

        /// <summary>
        /// Gets properties by specific owner ID
        /// GET: api/property/owner/{ownerId}
        /// </summary>
        [HttpGet("owner/{ownerId}")]
        public async Task<ActionResult<ApiListResponseDto<PropertyResponseDto>>> GetPropertiesByOwner(int ownerId)
        {
            var properties = await _propertyService.GetPropertiesByOwnerAsync(ownerId);
            return Ok(new ApiListResponseDto<PropertyResponseDto>
            {
                Success = true,
                Message = "Owner properties retrieved successfully",
                Data = properties,
                TotalCount = properties.Count()
            });
        }

        /// <summary>
        /// Creates a new property
        /// POST: api/property
        /// </summary>
        [Authorize(Roles = "Owner,Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponseDto<PropertyResponseDto>>> CreateProperty(
            [FromBody] CreatePropertyDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "Invalid input data",
                    Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "User not authenticated"
                });
            }

            var property = await _propertyService.CreatePropertyAsync(createDto, userId);
            return CreatedAtAction(nameof(GetPropertyById), new { id = property.Id }, 
                new ApiResponseDto<PropertyResponseDto>
                {
                    Success = true,
                    Message = "Property created successfully",
                    Data = property
                });
        }

        /// <summary>
        /// Updates an existing property
        /// PUT: api/property/{id}
        /// </summary>
        [Authorize(Roles = "Owner,Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponseDto<PropertyResponseDto>>> UpdateProperty(
            int id,
            [FromBody] UpdatePropertyDto updateDto)
        {
            if (id != updateDto.Id)
            {
                return BadRequest(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "ID mismatch"
                });
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "User not authenticated"
                });
            }

            var property = await _propertyService.UpdatePropertyAsync(updateDto, userId);
            return property != null ? Ok(new ApiResponseDto<PropertyResponseDto>
            {
                Success = true,
                Message = "Property updated successfully",
                Data = property
            }) : Forbid();
        }

        /// <summary>
        /// Deletes a property
        /// DELETE: api/property/{id}
        /// </summary>
        [Authorize(Roles = "Owner,Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponseDto<object>>> DeleteProperty(int id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "User not authenticated"
                });
            }

            var success = await _propertyService.DeletePropertyAsync(id, userId);
            return success ? Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Property deleted successfully"
            }) : Forbid();
        }

        /// <summary>
        /// Toggles property active status (Admin only)
        /// PUT: api/property/{id}/status
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/status")]
        public async Task<ActionResult<ApiResponseDto<PropertyResponseDto>>> TogglePropertyStatus(
            int id,
            [FromBody] TogglePropertyStatusDto statusDto)
        {
            var property = await _propertyService.TogglePropertyStatusAsync(id, statusDto.IsActive);
            return property != null ? Ok(new ApiResponseDto<PropertyResponseDto>
            {
                Success = true,
                Message = "Property status updated successfully",
                Data = property
            }) : NotFound(new ApiResponseDto<object>
            {
                Success = false,
                Message = "Property not found"
            });
        }
    }
}
