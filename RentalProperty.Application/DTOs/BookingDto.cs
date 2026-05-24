namespace RentalProperty.Application.DTOs
{
    
    public class CreateBookingDto
    {
        public int PropertyId { get; set; }
        public DateTime MoveInDate { get; set; }
        public DateTime MoveOutDate { get; set; }
        public string Notes { get; set; } = string.Empty;
    }

    
    public class UpdateBookingStatusDto
    {
        public int Id { get; set; }
        public string Status { get; set; } = string.Empty; 
    }

    
    public class BookingResponseDto
    {
        public int Id { get; set; }
        public int PropertyId { get; set; }
        public string PropertyTitle { get; set; } = string.Empty;
        public int RenterId { get; set; }
        public string RenterName { get; set; } = string.Empty;
        public string RenterEmail { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime MoveInDate { get; set; }
        public DateTime MoveOutDate { get; set; }
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    
    public class BookingFilterDto
    {
        public int? PropertyId { get; set; }
        public int? RenterId { get; set; }
        public string? Status { get; set; }
    }
}
