using Microsoft.EntityFrameworkCore;
using RentalProperty.Domain.Entities;

namespace RentalProperty.Infrastructure.Data
{
    /// <summary>
    /// Entity Framework Core database context for the Rental Property Management System.
    /// Configures all entities, relationships, and database mappings.
    /// </summary>
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Constructor accepting DbContextOptions for dependency injection
        /// </summary>
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // DbSets representing database tables
        /// <summary>
        /// Users table - stores all system users
        /// </summary>
        public DbSet<User> Users { get; set; }

        /// <summary>
        /// Properties table - stores all rental properties
        /// </summary>
        public DbSet<Property> Properties { get; set; }

        /// <summary>
        /// Bookings table - stores all rental bookings
        /// </summary>
        public DbSet<Booking> Bookings { get; set; }

        /// <summary>
        /// Configures the model, relationships, and database constraints.
        /// Called during context initialization.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                // Email should be unique (each user has unique email)
                entity.HasIndex(e => e.Email)
                    .IsUnique();

                entity.Property(e => e.PasswordHash)
                    .IsRequired();

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // One User can own many Properties
                entity.HasMany(e => e.OwnedProperties)
                    .WithOne(p => p.Owner)
                    .HasForeignKey(p => p.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict); // Prevent deleting users with properties

                // One User can have many Bookings (as renter)
                entity.HasMany(e => e.Bookings)
                    .WithOne(b => b.Renter)
                    .HasForeignKey(b => b.RenterId)
                    .OnDelete(DeleteBehavior.Restrict); // Prevent deleting users with bookings
            });

            // Configure Property entity
            modelBuilder.Entity<Property>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.Property(e => e.Price)
                    .HasColumnType("decimal(10, 2)")
                    .IsRequired();

                entity.Property(e => e.PropertyType)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.ImageUrl)
                    .HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Foreign key configuration (already configured in User entity)
                entity.HasOne(e => e.Owner)
                    .WithMany(u => u.OwnedProperties)
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                // One Property can have many Bookings
                entity.HasMany(e => e.Bookings)
                    .WithOne(b => b.Property)
                    .HasForeignKey(b => b.PropertyId)
                    .OnDelete(DeleteBehavior.Cascade); // Delete bookings if property is deleted
            });

            // Configure Booking entity
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(e => e.Notes)
                    .HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Foreign key configuration (already configured in User and Property entities)
                entity.HasOne(e => e.Property)
                    .WithMany(p => p.Bookings)
                    .HasForeignKey(e => e.PropertyId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Renter)
                    .WithMany(u => u.Bookings)
                    .HasForeignKey(e => e.RenterId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
