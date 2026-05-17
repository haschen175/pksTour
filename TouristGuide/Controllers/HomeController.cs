using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TouristGuide.Models;
using TouristGuide.Data;

namespace TouristGuide.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly TouristGuideDbContext _context;

    public HomeController(ILogger<HomeController> logger, TouristGuideDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        // Перенаправляем на страницу городов
        return RedirectToAction("Index", "Cities");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
