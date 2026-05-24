using RentalProperty.Application.DTOs;
using RentalProperty.Application.Interfaces;
using RentalProperty.Domain.Entities;

namespace RentalProperty.Application.Services
{
    /// <summary>
    /// Booking service implementation
    /// Handles all booking-related business logic
    /// </summary>
    public class BookingService : IBookingService
    {
        private readonly IRepository<Booking> _bookingRepository;
        private readonly IRepository<Property> _propertyRepository;
        private readonly IRepository<User> _userRepository;

        public BookingService(
            IRepository<Booking> bookingRepository,
            IRepository<Property> propertyRepository,
            IRepository<User> userRepository)
        {
            _bookingRepository = bookingRepository;
            _propertyRepository = propertyRepository;
            _userRepository = userRepository;
        }

        /// <summary>
        /// Gets all bookings
        /// </summary>
        public async Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync()
        {
            var bookings = await _bookingRepository.GetAllAsync();
            var result = new List<BookingResponseDto>();

            foreach (var booking in bookings)
            {
                var dto = await MapToResponseDtoAsync(booking);
                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// Gets a booking by ID
        /// </summary>
        public async Task<BookingResponseDto?> GetBookingByIdAsync(int bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);
            return booking != null ? await MapToResponseDtoAsync(booking) : null;
        }

        /// <summary>
        /// Gets bookings for a specific property
        /// </summary>
        public async Task<IEnumerable<BookingResponseDto>> GetBookingsByPropertyAsync(int propertyId)
        {
            var bookings = await _bookingRepository.FindAsync(b => b.PropertyId == propertyId);
            var result = new List<BookingResponseDto>();

            foreach (var booking in bookings)
            {
                var dto = await MapToResponseDtoAsync(booking);
                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// Gets bookings made by a specific renter
        /// </summary>
        public async Task<IEnumerable<BookingResponseDto>> GetBookingsByRenterAsync(int renterId)
        {
            var bookings = await _bookingRepository.FindAsync(b => b.RenterId == renterId);
            var result = new List<BookingResponseDto>();

            foreach (var booking in bookings)
            {
                var dto = await MapToResponseDtoAsync(booking);
                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// Gets pending bookings for properties owned by a user
        /// </summary>
        public async Task<IEnumerable<BookingResponseDto>> GetPendingBookingsForOwnerAsync(int ownerId)
        {
            // Get all properties owned by this user
            var properties = await _propertyRepository.FindAsync(p => p.OwnerId == ownerId);
            var propertyIds = properties.Select(p => p.Id).ToList();

            // Get pending bookings for these properties
            var bookings = await _bookingRepository.FindAsync(b =>
                propertyIds.Contains(b.PropertyId) && b.Status == "Pending");

            var result = new List<BookingResponseDto>();

            foreach (var booking in bookings)
            {
                var dto = await MapToResponseDtoAsync(booking);
                result.Add(dto);
            }

            return result;
        }

        /// <summary>
        /// Creates a new booking
        /// </summary>
        public async Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto createDto, int renterId)
        {
            var booking = new Booking
            {
                PropertyId = createDto.PropertyId,
                RenterId = renterId,
                MoveInDate = createDto.MoveInDate,
                MoveOutDate = createDto.MoveOutDate,
                Notes = createDto.Notes,
                Status = "Pending"
            };

            await _bookingRepository.AddAsync(booking);
            return await MapToResponseDtoAsync(booking);
        }

        /// <summary>
        /// Updates booking status (Approve, Reject, Cancel)
        /// </summary>
        public async Task<BookingResponseDto?> UpdateBookingStatusAsync(UpdateBookingStatusDto updateDto, int ownerId)
        {
            var booking = await _bookingRepository.GetByIdAsync(updateDto.Id);

            if (booking == null)
            {
                return null;
            }

            // Verify that the owner of the property is the one updating the status
            var property = await _propertyRepository.GetByIdAsync(booking.PropertyId);
            if (property == null || property.OwnerId != ownerId)
            {
                return null; // Unauthorized
            }

            booking.Status = updateDto.Status;
            booking.UpdatedAt = DateTime.UtcNow;

            await _bookingRepository.UpdateAsync(booking);
            return await MapToResponseDtoAsync(booking);
        }

        /// <summary>
        /// Cancels a booking
        /// </summary>
        public async Task<bool> CancelBookingAsync(int bookingId, int renterId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);

            if (booking == null || booking.RenterId != renterId)
            {
                return false; // Unauthorized or not found
            }

            booking.Status = "Cancelled";
            booking.UpdatedAt = DateTime.UtcNow;

            await _bookingRepository.UpdateAsync(booking);
            return true;
        }

        /// <summary>
        /// Maps Booking entity to BookingResponseDto
        /// </summary>
        private async Task<BookingResponseDto> MapToResponseDtoAsync(Booking booking)
        {
            var property = await _propertyRepository.GetByIdAsync(booking.PropertyId);
            var renter = await _userRepository.GetByIdAsync(booking.RenterId);

            return new BookingResponseDto
            {
                Id = booking.Id,
                PropertyId = booking.PropertyId,
                PropertyTitle = property?.Title ?? "Unknown",
                RenterId = booking.RenterId,
                RenterName = renter?.Name ?? "Unknown",
                RenterEmail = renter?.Email ?? "Unknown",
                Status = booking.Status,
                MoveInDate = booking.MoveInDate,
                MoveOutDate = booking.MoveOutDate,
                Notes = booking.Notes,
                CreatedAt = booking.CreatedAt,
                UpdatedAt = booking.UpdatedAt
            };
        }
    }
}
