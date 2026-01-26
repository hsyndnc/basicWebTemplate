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

            // Seed Admin (admin/admin123)
            modelBuilder.Entity<Admin>().HasData(
                new Admin { Id = 1, Username = "admin", PasswordHash = "admin123" } 
            );
        }
    }
}
//login olunmuyor ------ şifremi göster ekle
