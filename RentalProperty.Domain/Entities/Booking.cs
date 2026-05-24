namespace RentalProperty.Domain.Entities
{
    
    public class Booking
    {
        
        public int Id { get; set; }

        
        public string Status { get; set; } = "Pending"; 
        public DateTime MoveInDate { get; set; }

       
        public DateTime MoveOutDate { get; set; }

        
        public string Notes { get; set; } = string.Empty;

        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

       
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        
        public int PropertyId { get; set; }

       
        public int RenterId { get; set; }

        public Property Property { get; set; } = null!;

        
        public User Renter { get; set; } = null!;
    }
}
