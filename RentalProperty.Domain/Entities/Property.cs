namespace RentalProperty.Domain.Entities
{
    
    public class Property
    {
        
        public int Id { get; set; }

        
        public string Title { get; set; } = string.Empty;

        
        public string Description { get; set; } = string.Empty;

        
        public string Address { get; set; } = string.Empty;

        
        public decimal Price { get; set; }

        
        public int Bedrooms { get; set; }

        
        public int Bathrooms { get; set; }

        
        public string PropertyType { get; set; } = string.Empty;

       
        public string ImageUrl { get; set; } = string.Empty;

        
        public bool IsActive { get; set; } = true;

        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        
        public int OwnerId { get; set; }

        
        public User Owner { get; set; } = null!;

        
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
