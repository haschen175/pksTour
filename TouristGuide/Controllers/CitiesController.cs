using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Data;

namespace TouristGuide.Controllers
{
    public class CitiesController : Controller
    {
        private readonly TouristGuideDbContext _context;

        public CitiesController(TouristGuideDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? searchString)
        {
            ViewData["currentFilter"] = searchString;

            var cities = _context.Cities.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                cities = cities.Where(city => city.Name.Contains(searchString));
            }

            return View(await cities.OrderBy(city => city.Name).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var city = await _context.Cities
                .Include(city => city.Attractions.OrderBy(attraction => attraction.Name))
                .FirstOrDefaultAsync(city => city.CityId == id);

            return city == null ? NotFound() : View(city);
        }
    }
}
