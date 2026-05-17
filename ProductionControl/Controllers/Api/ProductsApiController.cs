using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionControl.Data;
using ProductionControl.Models;

namespace ProductionControl.Controllers.Api;

[ApiController]
[Route("api/products")]
public class ProductsApiController : ControllerBase
{
    private readonly ProductionDbContext _context;

    public ProductsApiController(ProductionDbContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? category)
    {
        var products = _context.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(product => product.Category == category);
        }

        return Ok(await products.OrderBy(product => product.Name).ToListAsync());
    }

    [HttpGet("{id:int}/materials")]
    public async Task<IActionResult> Materials(int id)
    {
        var product = await _context.Products
            .Include(item => item.ProductMaterials)
            .ThenInclude(item => item.Material)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (product == null) return NotFound();

        return Ok(product.ProductMaterials.Select(item => new
        {
            item.MaterialId,
            item.Material.Name,
            item.Material.UnitOfMeasure,
            item.QuantityNeeded
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductCreateRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            ProductionTimePerUnit = request.ProdTime,
            Category = request.Category,
            Description = request.Description ?? string.Empty,
            Specifications = request.Specifications ?? "{}",
            MinimalStock = request.MinimalStock
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return Created($"/api/products/{product.Id}", product);
    }
}

public record ProductCreateRequest(string Name, int ProdTime, string Category, string? Description, string? Specifications, int MinimalStock);
