using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductionControl.Data;
using ProductionControl.Models;
using ProductionControl.Services;
using ProductionControl.ViewModels;

namespace ProductionControl.Controllers;

public class HomeController : Controller
{
    private readonly ProductionDbContext _context;
    private readonly ProductionService _service;

    public HomeController(ProductionDbContext context, ProductionService service)
    {
        _context = context;
        _service = service;
    }

    public async Task<IActionResult> Index(string? category, string? search, string? message)
    {
        var products = _context.Products.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category))
        {
            products = products.Where(product => product.Category == category);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            products = products.Where(product => product.Name.Contains(search));
        }

        var model = new DashboardViewModel
        {
            Materials = await _context.Materials.OrderBy(material => material.Name).ToListAsync(),
            Products = await products.Include(product => product.ProductMaterials).ThenInclude(item => item.Material).OrderBy(product => product.Name).ToListAsync(),
            Lines = await _context.ProductionLines.Include(line => line.CurrentWorkOrder).ThenInclude(order => order!.Product).OrderBy(line => line.Name).ToListAsync(),
            Orders = await _context.WorkOrders.Include(order => order.Product).Include(order => order.ProductionLine).OrderBy(order => order.StartDate).ToListAsync(),
            Categories = await _context.Products.Select(product => product.Category).Distinct().OrderBy(item => item).ToListAsync(),
            Category = category,
            Search = search,
            Message = message
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMaterial(string name, decimal quantity, string unitOfMeasure, decimal minimalStock)
    {
        _context.Materials.Add(new Material { Name = name, Quantity = quantity, UnitOfMeasure = unitOfMeasure, MinimalStock = minimalStock });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { message = "Материал добавлен." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReplenishMaterial(int id, decimal amount)
    {
        var material = await _context.Materials.FindAsync(id);
        if (material != null)
        {
            material.Quantity += amount;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index), new { message = "Склад пополнен." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProduct(string name, string category, int productionTimePerUnit, int minimalStock, string? description, string? specifications, int? materialId, decimal quantityNeeded)
    {
        var product = new Product
        {
            Name = name,
            Category = category,
            ProductionTimePerUnit = productionTimePerUnit,
            MinimalStock = minimalStock,
            Description = description ?? string.Empty,
            Specifications = string.IsNullOrWhiteSpace(specifications) ? "{}" : specifications
        };

        if (materialId.HasValue && quantityNeeded > 0)
        {
            product.ProductMaterials.Add(new ProductMaterial { MaterialId = materialId.Value, QuantityNeeded = quantityNeeded });
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { message = "Продукт создан." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrder(int productId, int quantity, int? lineId, DateTime? startDate)
    {
        var check = await _service.HasMaterialsAsync(productId, quantity);
        if (!check.Success)
        {
            return RedirectToAction(nameof(Index), new { message = check.Message });
        }

        await _service.CreateOrderAsync(productId, quantity, lineId, startDate);
        return RedirectToAction(nameof(Index), new { message = "Заказ создан с авторасчетом срока." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartOrder(int id)
    {
        var result = await _service.StartOrderAsync(id);
        return RedirectToAction(nameof(Index), new { message = result.Message });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelOrder(int id)
    {
        var order = await _context.WorkOrders.Include(item => item.ProductionLine).FirstOrDefaultAsync(item => item.Id == id);
        if (order != null)
        {
            order.Status = OrderStatuses.Cancelled;
            if (order.ProductionLine?.CurrentWorkOrderId == order.Id)
            {
                order.ProductionLine.CurrentWorkOrderId = null;
            }
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index), new { message = "Заказ отменен." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateLine(int id, string status, float efficiencyFactor)
    {
        var line = await _context.ProductionLines.FindAsync(id);
        if (line != null)
        {
            line.Status = status;
            line.EfficiencyFactor = Math.Clamp(efficiencyFactor, 0.5f, 2.0f);
            if (status == LineStatuses.Stopped) line.CurrentWorkOrderId = null;
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index), new { message = "Линия обновлена." });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MoveOrderDate(int id, DateTime startDate)
    {
        var order = await _context.WorkOrders.Include(item => item.Product).Include(item => item.ProductionLine).FirstOrDefaultAsync(item => item.Id == id);
        if (order != null)
        {
            order.StartDate = startDate;
            order.EstimatedEndDate = startDate.AddMinutes(_service.CalculateProductionMinutes(order.Product, order.Quantity, order.ProductionLine));
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index), new { message = "Срок заказа перенесен." });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
