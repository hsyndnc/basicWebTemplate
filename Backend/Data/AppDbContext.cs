using Microsoft.EntityFrameworkCore;
using Backend.Models;
using System.Text.Json;

namespace Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Listing> Listings { get; set; }
        public DbSet<Admin> Admins { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings => 
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure ImageUrls conversion (List<string> to JSON string)
            modelBuilder.Entity<Listing>()
                .Property(l => l.ImageUrls)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null) ?? new List<string>()
                );

            // Seed Initial Data
            modelBuilder.Entity<Listing>().HasData(
                new Listing
                {
                    Id = 1,
                    Title = "Modern Villa with Sea View",
                    Description = "A stunning 4-bedroom villa located on the coast with panoramic views.",
                    Price = 12500000m,
                    Currency = "TL",
                    Type = "Satılık",
                    Category = "House",
                    Location = "Bodrum, Turkey",
                    Bedrooms = 4,
                    Bathrooms = 3,
                    AreaSqM = 350,
                    ImageUrls = new List<string> { "/ilan-resimleri/ilan1.jpg", "/ilan-resimleri/ilan2.jpg" },
                    IsFeatured = true,
                    BuildingAge = 5,
                    FloorNumber = 1,
                    HeatingType = "Klima", 
                    IsFurnished = true,
                    ListingDate = new DateTime(2025, 1, 1)
                },
                new Listing
                {
                    Id = 2,
                    Title = "Luxury Apartment in City Center",
                    Description = "High-end apartment walking distance to all amenities.",
                    Price = 35000m,
                    Currency = "TL",
                    Type = "Kiralık",
                    Category = "Apartment",
                    Location = "Istanbul, Turkey",
                    Bedrooms = 2,
                    Bathrooms = 2,
                    AreaSqM = 120,
                    ImageUrls = new List<string>
                    {
                        "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?q=80&w=2670&auto=format&fit=crop",
                        "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?q=80&w=2680&auto=format&fit=crop"
                    },
                    IsFeatured = true,
                    BuildingAge = 2,
                    FloorNumber = 15,
                    HeatingType = "Merkezi",
                    IsFurnished = true,
                    ListingDate = new DateTime(2025, 1, 1)
                },
                new Listing
                {
                    Id = 3,
                    Title = "Cozy Cottage near Forest",
                    Description = "Perfect getaway home surrounded by nature.",
                    Price = 4500000m,
                    Currency = "TL",
                    Type = "Satılık",
                    Category = "House",
                    Location = "Bolu, Turkey",
                    Bedrooms = 3,
                    Bathrooms = 1,
                    AreaSqM = 150,
                    ImageUrls = new List<string>
                    {
                        "https://images.unsplash.com/photo-1542718610-a1d656d1884c?q=80&w=2670&auto=format&fit=crop",
                        "https://images.unsplash.com/photo-1587595431973-160d0d94add1?q=80&w=2676&auto=format&fit=crop"
                    },
                    IsFeatured = false,
                    BuildingAge = 10,
                    FloorNumber = 1,
                    HeatingType = "Şömine",
                    IsFurnished = true,
                    ListingDate = new DateTime(2025, 1, 1)
                },
                new Listing
                {
                    Id = 4,
                    Title = "Commercial Land Plot",
                    Description = "Great investment opportunity for developers.",
                    Price = 8000000m,
                    Currency = "TL",
                    Type = "Satılık",
                    Category = "Land",
                    Location = "Antalya, Turkey",
                    Bedrooms = 0,
                    Bathrooms = 0,
                    AreaSqM = 1000,
                    ImageUrls = new List<string>
                    {
                        "https://images.unsplash.com/photo-1500382017468-9049fed747ef?q=80&w=2832&auto=format&fit=crop",
                        "https://images.unsplash.com/photo-1449844908441-8829872d2607?q=80&w=2670&auto=format&fit=crop"
                    },
                    IsFeatured = false,
                    BuildingAge = 0,
                    FloorNumber = 0,
                    HeatingType = "Yok",
                    IsFurnished = false,
                    ListingDate = new DateTime(2025, 1, 1)
                },
                 new Listing
                {
                    Id = 5,
                    Title = "Modern Penthouse",
                    Description = "Luxurious penthouse with city skyline views.",
                    Price = 15000000m,
                    Currency = "TL",
                    Type = "Satılık",
                    Category = "Apartment",
                    Location = "Izmir, Turkey",
                    Bedrooms = 3,
                    Bathrooms = 2,
                    AreaSqM = 200,
                    ImageUrls = new List<string>
                    {
                         "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?q=80&w=2670&auto=format&fit=crop"
                    },
                    IsFeatured = true,
                    BuildingAge = 1,
                    FloorNumber = 20,
                    HeatingType = "Yerden Isıtma",
                    IsFurnished = false,
                    ListingDate = new DateTime(2025, 1, 1)
                },
                new Listing
                {
                    Id = 6,
                    Title = "Seaside Villa",
                    Description = "Exclusive villa right on the beach.",
                    Price = 25000000m,
                    Currency = "TL",
                    Type = "Satılık",
                    Category = "Villa",
                    Location = "Cesme, Turkey",
                    Bedrooms = 5,
                    Bathrooms = 4,
                    AreaSqM = 450,
                    ImageUrls = new List<string>
                    {
                        "https://images.unsplash.com/photo-1542718610-a1d656d1884c?q=80&w=2670&auto=format&fit=crop"
                    },
                    IsFeatured = true,
                    BuildingAge = 0,
                    FloorNumber = 1,
                    HeatingType = "VRF",
                    IsFurnished = true,
                }
            );
        }
    }
}
