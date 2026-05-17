using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionControl.Data;
using ProductionControl.Models;

namespace ProductionControl.Controllers.Api;

[ApiController]
[Route("api/materials")]
public class MaterialsApiController : ControllerBase
{
    private readonly ProductionDbContext _context;

    public MaterialsApiController(ProductionDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery(Name = "low_stock")] bool lowStock = false)
    {
        var materials = _context.Materials.AsQueryable();
        if (lowStock)
        {
            materials = materials.Where(material => material.Quantity <= material.MinimalStock);
        }

        return Ok(await materials.OrderBy(material => material.Name).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Create(MaterialCreateRequest request)
    {
        var material = new Material
        {
            Name = request.Name,
            Quantity = request.Quantity,
            UnitOfMeasure = request.Unit,
            MinimalStock = request.MinStock
        };

        _context.Materials.Add(material);
        await _context.SaveChangesAsync();
        return Created($"/api/materials/{material.Id}", material);
    }

    [HttpPut("{id:int}/stock")]
    public async Task<IActionResult> UpdateStock(int id, StockUpdateRequest request)
    {
        var material = await _context.Materials.FindAsync(id);
        if (material == null) return NotFound();

        material.Quantity += request.Amount;
        await _context.SaveChangesAsync();
        return Ok(material);
    }
}

public record MaterialCreateRequest(string Name, decimal Quantity, string Unit, decimal MinStock);
public record StockUpdateRequest(decimal Amount);
