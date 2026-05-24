using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using RentalProperty.Application.DTOs;
using RentalProperty.Application.Interfaces;

namespace RentalProperty.API.Controllers
{
    /// <summary>
    /// Booking controller handling booking operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        /// <summary>
        /// Gets all bookings (Admin only)
        /// GET: api/booking
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet]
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
        /// Gets a specific booking by ID
        /// GET: api/booking/{id}
        /// </summary>
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponseDto<BookingResponseDto>>> GetBookingById(int id)
        {
            var booking = await _bookingService.GetBookingByIdAsync(id);
            return booking != null ? Ok(new ApiResponseDto<BookingResponseDto>
            {
                Success = true,
                Message = "Booking retrieved successfully",
                Data = booking
            }) : NotFound(new ApiResponseDto<object>
            {
                Success = false,
                Message = "Booking not found"
            });
        }

        /// <summary>
        /// Gets bookings by property ID
        /// GET: api/booking/property/{propertyId}
        /// </summary>
        [Authorize]
        [HttpGet("property/{propertyId}")]
        public async Task<ActionResult<ApiListResponseDto<BookingResponseDto>>> GetBookingsByProperty(int propertyId)
        {
            var bookings = await _bookingService.GetBookingsByPropertyAsync(propertyId);
            return Ok(new ApiListResponseDto<BookingResponseDto>
            {
                Success = true,
                Message = "Property bookings retrieved successfully",
                Data = bookings,
                TotalCount = bookings.Count()
            });
        }

        /// <summary>
        /// Gets bookings by renter ID (authenticated user)
        /// GET: api/booking/renter/me
        /// </summary>
        [Authorize]
        [HttpGet("renter/me")]
        public async Task<ActionResult<ApiListResponseDto<BookingResponseDto>>> GetMyBookings()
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

            var bookings = await _bookingService.GetBookingsByRenterAsync(userId);
            return Ok(new ApiListResponseDto<BookingResponseDto>
            {
                Success = true,
                Message = "Your bookings retrieved successfully",
                Data = bookings,
                TotalCount = bookings.Count()
            });
        }

        /// <summary>
        /// Gets pending bookings for properties owned by authenticated user
        /// GET: api/booking/pending/me
        /// </summary>
        [Authorize(Roles = "Owner,Admin")]
        [HttpGet("pending/me")]
        public async Task<ActionResult<ApiListResponseDto<BookingResponseDto>>> GetPendingBookingsForOwner()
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

            var bookings = await _bookingService.GetPendingBookingsForOwnerAsync(userId);
            return Ok(new ApiListResponseDto<BookingResponseDto>
            {
                Success = true,
                Message = "Pending bookings retrieved successfully",
                Data = bookings,
                TotalCount = bookings.Count()
            });
        }

        /// <summary>
        /// Creates a new booking
        /// POST: api/booking
        /// </summary>
        [Authorize(Roles = "Renter,Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponseDto<BookingResponseDto>>> CreateBooking(
            [FromBody] CreateBookingDto createDto)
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

            var booking = await _bookingService.CreateBookingAsync(createDto, userId);
            return CreatedAtAction(nameof(GetBookingById), new { id = booking.Id }, 
                new ApiResponseDto<BookingResponseDto>
                {
                    Success = true,
                    Message = "Booking created successfully",
                    Data = booking
                });
        }

        /// <summary>
        /// Updates booking status (Approve/Reject/Cancel)
        /// PUT: api/booking/{id}/status
        /// </summary>
        [Authorize(Roles = "Owner,Admin")]
        [HttpPut("{id}/status")]
        public async Task<ActionResult<ApiResponseDto<BookingResponseDto>>> UpdateBookingStatus(
            int id,
            [FromBody] UpdateBookingStatusDto updateDto)
        {
            updateDto.Id = id;

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new ApiResponseDto<object>
                {
                    Success = false,
                    Message = "User not authenticated"
                });
            }

            var booking = await _bookingService.UpdateBookingStatusAsync(updateDto, userId);
            return booking != null ? Ok(new ApiResponseDto<BookingResponseDto>
            {
                Success = true,
                Message = "Booking status updated successfully",
                Data = booking
            }) : Forbid();
        }

        /// <summary>
        /// Cancels a booking
        /// DELETE: api/booking/{id}
        /// </summary>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponseDto<object>>> CancelBooking(int id)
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

            var success = await _bookingService.CancelBookingAsync(id, userId);
            return success ? Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Booking cancelled successfully"
            }) : Forbid();
        }
    }
}
