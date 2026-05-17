using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionControl.Data;
using ProductionControl.Services;

namespace ProductionControl.Controllers.Api;

[ApiController]
[Route("api/calculate")]
public class CalculateApiController : ControllerBase
{
    private readonly ProductionDbContext _context;
    private readonly ProductionService _service;

    public CalculateApiController(ProductionDbContext context, ProductionService service)
    {
        _context = context;
        _service = service;
    }

    [HttpPost("production")]
    public async Task<IActionResult> Production(CalculateProductionRequest request)
    {
        var product = await _context.Products.FindAsync(request.ProductId);
        if (product == null) return NotFound("Продукт не найден.");

        var minutes = _service.CalculateProductionMinutes(product, request.Quantity);
        return Ok(new { minutes, hours = Math.Round(minutes / 60m, 2) });
    }
}

public record CalculateProductionRequest(int ProductId, int Quantity);
