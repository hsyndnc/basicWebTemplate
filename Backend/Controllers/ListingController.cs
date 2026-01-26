using Microsoft.AspNetCore.Mvc;
using Backend.Models;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListingController : ControllerBase
    {
        private readonly Backend.Data.AppDbContext _context;

        public ListingController(Backend.Data.AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Listing>> GetAll(
            [FromQuery] string? type,
            [FromQuery] string? category,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] string? search)
        {
            var query = _context.Listings.AsQueryable();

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
            var listing = _context.Listings.FirstOrDefault(l => l.Id == id);
            if (listing == null)
            {
                return NotFound();
            }
            return Ok(listing);
        }
    }
}
