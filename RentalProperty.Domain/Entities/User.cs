namespace RentalProperty.Domain.Entities
{
    
    public class User
    {
        
        public int Id { get; set; }

        
        public string Name { get; set; } = string.Empty;

        
        public string Email { get; set; } = string.Empty;

        
        public string PasswordHash { get; set; } = string.Empty;

        
        public string Role { get; set; } = "Renter"; // Default role is Renter

        
        public bool IsActive { get; set; } = true;

        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        
        public ICollection<Property> OwnedProperties { get; set; } = new List<Property>();

        
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
