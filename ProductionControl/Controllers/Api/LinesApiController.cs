using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionControl.Data;
using ProductionControl.Models;

namespace ProductionControl.Controllers.Api;

[ApiController]
[Route("api/lines")]
public class LinesApiController : ControllerBase
{
    private readonly ProductionDbContext _context;

    public LinesApiController(ProductionDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] bool available = false)
    {
        var lines = _context.ProductionLines.Include(line => line.CurrentWorkOrder).AsQueryable();
        if (available)
        {
            lines = lines.Where(line => line.Status == LineStatuses.Active && line.CurrentWorkOrderId == null);
        }

        return Ok(await lines.OrderBy(line => line.Name).ToListAsync());
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> Status(int id, LineStatusRequest request)
    {
        var line = await _context.ProductionLines.FindAsync(id);
        if (line == null) return NotFound();
        if (request.Status is not (LineStatuses.Active or LineStatuses.Stopped)) return BadRequest("Недопустимый статус линии.");

        line.Status = request.Status;
        if (line.Status == LineStatuses.Stopped) line.CurrentWorkOrderId = null;
        await _context.SaveChangesAsync();
        return Ok(line);
    }

    [HttpGet("{id:int}/schedule")]
    public async Task<IActionResult> Schedule(int id)
    {
        var exists = await _context.ProductionLines.AnyAsync(line => line.Id == id);
        if (!exists) return NotFound();

        var orders = await _context.WorkOrders
            .Include(order => order.Product)
            .Where(order => order.ProductionLineId == id)
            .OrderBy(order => order.StartDate)
            .Select(order => new { order.Id, Product = order.Product.Name, order.Quantity, order.StartDate, order.EstimatedEndDate, order.Status })
            .ToListAsync();

        return Ok(orders);
    }
}

public record LineStatusRequest(string Status);
