using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers
{
    public class AttractionsController : Controller
    {
        private readonly TouristGuideDbContext _context;

        public AttractionsController(TouristGuideDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? cityId)
        {
            var attractions = _context.Attractions
                .Include(attraction => attraction.City)
                .AsQueryable();

            if (cityId.HasValue)
            {
                attractions = attractions.Where(attraction => attraction.CityId == cityId);
            }

            return View(await attractions.OrderBy(attraction => attraction.Name).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var attraction = await _context.Attractions
                .Include(attraction => attraction.City)
                .FirstOrDefaultAsync(attraction => attraction.AttractionId == id);

            return attraction == null ? NotFound() : View(attraction);
        }
    }
}
