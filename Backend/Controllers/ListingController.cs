using Microsoft.AspNetCore.Mvc;
using Backend.Models;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListingController : ControllerBase
    {
        private static readonly List<Listing> Listings = new()
        {
            new Listing
            {
                Id = 1,
                Title = "Modern Villa with Sea View",
                Description = "A stunning 4-bedroom villa located on the coast with panoramic views.",
                Price = 12500000,
                Currency = "TL",
                Type = "Satılık",
                Category = "House",
                Location = "Bodrum, Turkey",
                Bedrooms = 4,
                Bathrooms = 3,
                AreaSqM = 350,
                ImageUrls = new List<string>
                {
                    "/ilan-resimleri/ilan1.jpg", 
                    "/ilan-resimleri/ilan2.jpg"
                },
                IsFeatured = true
            },
            new Listing
            {
                Id = 2,
                Title = "Luxury Apartment in City Center",
                Description = "High-end apartment walking distance to all amenities.",
                Price = 35000,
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
                IsFeatured = true
            },
            new Listing
            {
                Id = 3,
                Title = "Cozy Cottage near Forest",
                Description = "Perfect getaway home surrounded by nature.",
                Price = 4500000,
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
                IsFeatured = false
            },
            new Listing
            {
                Id = 4,
                Title = "Commercial Land Plot",
                Description = "Great investment opportunity for developers.",
                Price = 8000000,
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
                IsFeatured = false
            },

            new Listing
            {
                Id = 5,
                Title = "Commercial Land Plot",
                Description = "Great investment opportunity for developers.",
                Price = 8000000,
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
                IsFeatured = false
            },
            new Listing
            {
                Id = 6,
                Title = "Commercial Land Plot",
                Description = "Great investment opportunity for developers.",
                Price = 8000000,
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
                IsFeatured = false
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Listing>> GetAll(
            [FromQuery] string? type,
            [FromQuery] string? category,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string? search)
        {
            var query = Listings.AsQueryable();

            if (!string.IsNullOrEmpty(type) && type != "All")
            {
                query = query.Where(l => l.Type == type);
            }

            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                query = query.Where(l => l.Category == category);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(l => l.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(l => l.Price <= maxPrice.Value);
            }

            if (!string.IsNullOrEmpty(search))
            {
                var lowerSearch = search.ToLower();
                query = query.Where(l => 
                    l.Title.ToLower().Contains(lowerSearch) || 
                    l.Location.ToLower().Contains(lowerSearch));
            }

            return Ok(query.ToList());
        }

        [HttpGet("{id}")]
        public ActionResult<Listing> GetById(int id)
        {
            var listing = Listings.FirstOrDefault(l => l.Id == id);
            if (listing == null)
            {
                return NotFound();
            }
            return Ok(listing);
        }
    }
}
