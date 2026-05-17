using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionControl.Data;
using ProductionControl.Models;
using ProductionControl.Services;

namespace ProductionControl.Controllers.Api;

[ApiController]
[Route("api/orders")]
public class OrdersApiController : ControllerBase
{
    private readonly ProductionDbContext _context;
    private readonly ProductionService _service;

    public OrdersApiController(ProductionDbContext context, ProductionService service)
    {
        _context = context;
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? status, [FromQuery] string? date)
    {
        var orders = _context.WorkOrders.Include(order => order.Product).Include(order => order.ProductionLine).AsQueryable();

        if (status == "active")
        {
            orders = orders.Where(order => order.Status == OrderStatuses.Pending || order.Status == OrderStatuses.InProgress);
        }
        else if (!string.IsNullOrWhiteSpace(status))
        {
            orders = orders.Where(order => order.Status == status);
        }

        if (date == "today")
        {
            orders = orders.Where(order => order.StartDate.Date == DateTime.Today);
        }

        var result = await orders.OrderBy(order => order.StartDate).Select(order => new
        {
            order.Id,
            Product = order.Product.Name,
            Line = order.ProductionLine == null ? null : order.ProductionLine.Name,
            order.Quantity,
            order.StartDate,
            order.EstimatedEndDate,
            order.Status,
            order.ProgressPercent
        }).ToListAsync();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(OrderCreateRequest request)
    {
        var check = await _service.HasMaterialsAsync(request.ProductId, request.Quantity);
        if (!check.Success) return BadRequest(check.Message);

        var order = await _service.CreateOrderAsync(request.ProductId, request.Quantity, request.LineId);
        return Created($"/api/orders/{order.Id}/details", new { order.Id, order.ProductId, order.Quantity, order.ProductionLineId, order.EstimatedEndDate, order.Status });
    }

    [HttpPut("{id:int}/progress")]
    public async Task<IActionResult> Progress(int id, ProgressRequest request)
    {
        await _service.UpdateProgressAsync(id, request.Percent);
        return Ok();
    }

    [HttpGet("{id:int}/details")]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _context.WorkOrders
            .Include(item => item.Product)
            .ThenInclude(item => item.ProductMaterials)
            .ThenInclude(item => item.Material)
            .Include(item => item.ProductionLine)
            .FirstOrDefaultAsync(item => item.Id == id);

        if (order == null) return NotFound();

        return Ok(new
        {
            order.Id,
            Product = new
            {
                order.Product.Id,
                order.Product.Name,
                order.Product.Category,
                order.Product.ProductionTimePerUnit,
                Materials = order.Product.ProductMaterials.Select(item => new
                {
                    item.MaterialId,
                    item.Material.Name,
                    item.Material.UnitOfMeasure,
                    item.QuantityNeeded,
                    Required = item.QuantityNeeded * order.Quantity,
                    Available = item.Material.Quantity
                })
            },
            Line = order.ProductionLine == null ? null : new { order.ProductionLine.Id, order.ProductionLine.Name, order.ProductionLine.Status, order.ProductionLine.EfficiencyFactor },
            order.Quantity,
            order.StartDate,
            order.EstimatedEndDate,
            order.Status,
            order.ProgressPercent
        });
    }
}

public record OrderCreateRequest(int ProductId, int Quantity, int? LineId);
public record ProgressRequest(int Percent);
