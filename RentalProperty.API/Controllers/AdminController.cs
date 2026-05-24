using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalProperty.Application.DTOs;
using RentalProperty.Application.Interfaces;

namespace RentalProperty.API.Controllers
{
    /// <summary>
    /// Admin controller for admin operations
    /// Accessible by Admin role only
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IRepository<Domain.Entities.User> _userRepository;
        private readonly IPropertyService _propertyService;
        private readonly IBookingService _bookingService;

        public AdminController(
            IRepository<Domain.Entities.User> userRepository,
            IPropertyService propertyService,
            IBookingService bookingService)
        {
            _userRepository = userRepository;
            _propertyService = propertyService;
            _bookingService = bookingService;
        }

        /// <summary>
        /// Gets all users
        /// GET: api/admin/users
        /// </summary>
        [HttpGet("users")]
        public async Task<ActionResult<ApiListResponseDto<UserResponseDto>>> GetAllUsers()
        {
            var users = await _userRepository.GetAllAsync();
            var userDtos = users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            });

            return Ok(new ApiListResponseDto<UserResponseDto>
            {
                Success = true,
                Message = "Users retrieved successfully",
                Data = userDtos,
                TotalCount = userDtos.Count()
            });
        }

        /// <summary>
        /// Gets all properties
        /// GET: api/admin/properties
        /// </summary>
        [HttpGet("properties")]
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
        /// Gets all bookings
        /// GET: api/admin/bookings
        /// </summary>
        [HttpGet("bookings")]
        public async Task<ActionResult<ApiListResponseDto<BookingResponseDto>>> GetAllBookings()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(new ApiListResponseDto<BookingResponseDto>
            {
                Success = true,
                Message = "Bookings retrieved successfully",
                Data = bookings,
                TotalCount = bookings.Count()
            });
        }

        /// <summary>
        /// Toggles user active status
        /// PUT: api/admin/users/{id}/status
        /// </summary>
        [HttpPut("users/{id}/status")]
        public async Task<ActionResult<ApiResponseDto<UserResponseDto>>> ToggleUserStatus(int id, [FromBody] bool isActive)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "User not found"
                });
            }

            user.IsActive = isActive;
            await _userRepository.UpdateAsync(user);

            var userDto = new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

            return Ok(new ApiResponseDto<UserResponseDto>
            {
                Success = true,
                Message = "User status updated successfully",
                Data = userDto
            });
        }

        /// <summary>
        /// Dashboard statistics
        /// GET: api/admin/statistics
        /// </summary>
        [HttpGet("statistics")]
        public async Task<ActionResult<ApiResponseDto<object>>> GetStatistics()
        {
            var users = await _userRepository.GetAllAsync();
            var properties = await _propertyService.GetAllPropertiesAsync();
            var bookings = await _bookingService.GetAllBookingsAsync();

            var stats = new
            {
                TotalUsers = users.Count(),
                TotalProperties = properties.Count(),
                TotalBookings = bookings.Count(),
                ActiveProperties = properties.Count(p => p.IsActive),
                PendingBookings = bookings.Count(b => b.Status == "Pending"),
                ApprovedBookings = bookings.Count(b => b.Status == "Approved"),
                RejectedBookings = bookings.Count(b => b.Status == "Rejected")
            };

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Statistics retrieved successfully",
                Data = stats
            });
        }
    }
}
