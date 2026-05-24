using RentalProperty.Application.DTOs;

namespace RentalProperty.Application.Interfaces
{
    /// <summary>
    /// Interface for booking service operations
    /// </summary>
    public interface IBookingService
    {
        /// <summary>
        /// Gets all bookings
        /// </summary>
        Task<IEnumerable<BookingResponseDto>> GetAllBookingsAsync();

        /// <summary>
        /// Gets a booking by ID
        /// </summary>
        Task<BookingResponseDto?> GetBookingByIdAsync(int bookingId);

        /// <summary>
        /// Gets bookings for a specific property
        /// </summary>
        Task<IEnumerable<BookingResponseDto>> GetBookingsByPropertyAsync(int propertyId);

        /// <summary>
        /// Gets bookings made by a specific renter
        /// </summary>
        Task<IEnumerable<BookingResponseDto>> GetBookingsByRenterAsync(int renterId);

        /// <summary>
        /// Gets pending bookings for properties owned by a user
        /// </summary>
        Task<IEnumerable<BookingResponseDto>> GetPendingBookingsForOwnerAsync(int ownerId);

        /// <summary>
        /// Creates a new booking
        /// </summary>
        Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto createDto, int renterId);

        /// <summary>
        /// Updates booking status (Approve, Reject, Cancel)
        /// </summary>
        Task<BookingResponseDto?> UpdateBookingStatusAsync(UpdateBookingStatusDto updateDto, int ownerId);

        /// <summary>
        /// Cancels a booking
        /// </summary>
        Task<bool> CancelBookingAsync(int bookingId, int renterId);
    }
}
