using EventCatalogApi.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventCatalogApi.Data
{
    public class EventContext : DbContext
    {
        public EventContext(DbContextOptions<EventContext> options) : base(options)
        {
        }

        public DbSet<Location> Locations { get; set; }
        public DbSet<EventType> EventTypes { get; set; }
        public DbSet<Event> EventCatalog { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // specify the schema for the Location Table
            modelBuilder.Entity<Location>(e =>
                {
                    e.Property(c => c.Id).IsRequired().ValueGeneratedOnAdd();
                    e.Property(c => c.City).IsRequired().HasMaxLength(100);
                }
            );

            // specify the schema for the EventType Table
            modelBuilder.Entity<EventType>(e =>
                {
                    e.Property(c => c.Id).IsRequired().ValueGeneratedOnAdd();
                    e.Property(c => c.Category).IsRequired().HasMaxLength(100);
                }
            );

            // specify the schema for the Event Table
            modelBuilder.Entity<Event>(e =>
            {
                e.Property(c => c.Id).IsRequired().ValueGeneratedOnAdd();
                e.Property(c => c.Name).IsRequired().HasMaxLength(250);
                e.Property(c => c.Description).IsRequired().HasMaxLength(500);
                e.Property(c => c.Date).IsRequired();
                e.Property(c => c.StartTime).IsRequired();
                e.Property(c => c.EndTime).IsRequired();
                e.Property(c => c.Price).IsRequired().HasPrecision(10, 2);
                e.Property(c => c.Venue).IsRequired().HasMaxLength(100);

                e.HasOne(c => c.Location)
                .WithMany()
                .HasForeignKey(c => c.LocationId);

                e.HasOne(c => c.Type)
                .WithMany()
                .HasForeignKey(c => c.TypeId);
            });

        }
    
    }

}
