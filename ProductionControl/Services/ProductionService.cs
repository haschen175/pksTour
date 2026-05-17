using Microsoft.EntityFrameworkCore;
using ProductionControl.Data;
using ProductionControl.Models;

namespace ProductionControl.Services;

public record OperationResult(bool Success, string Message);

public class ProductionService
{
    private readonly ProductionDbContext _context;

    public ProductionService(ProductionDbContext context)
    {
        _context = context;
    }

    public int CalculateProductionMinutes(Product product, int quantity, ProductionLine? line = null)
    {
        var efficiency = line?.EfficiencyFactor > 0 ? line.EfficiencyFactor : 1.0f;
        return (int)Math.Ceiling(quantity * product.ProductionTimePerUnit / efficiency);
    }

    public async Task<OperationResult> HasMaterialsAsync(int productId, int quantity)
    {
        var product = await _context.Products
            .Include(item => item.ProductMaterials)
            .ThenInclude(item => item.Material)
            .FirstOrDefaultAsync(item => item.Id == productId);

        if (product == null)
        {
            return new OperationResult(false, "Продукт не найден.");
        }

        var shortage = product.ProductMaterials
            .Where(item => item.Material.Quantity < item.QuantityNeeded * quantity)
            .Select(item => $"{item.Material.Name}: нужно {item.QuantityNeeded * quantity:N2}, есть {item.Material.Quantity:N2} {item.Material.UnitOfMeasure}")
            .ToList();

        return shortage.Count == 0
            ? new OperationResult(true, "Материалов достаточно.")
            : new OperationResult(false, "Недостаточно материалов: " + string.Join("; ", shortage));
    }

    public async Task<WorkOrder> CreateOrderAsync(int productId, int quantity, int? lineId, DateTime? startDate = null)
    {
        var product = await _context.Products.FindAsync(productId) ?? throw new InvalidOperationException("Продукт не найден.");
        var line = lineId.HasValue ? await _context.ProductionLines.FindAsync(lineId.Value) : null;
        var start = startDate ?? DateTime.Now;
        var minutes = CalculateProductionMinutes(product, quantity, line);

        var order = new WorkOrder
        {
            ProductId = productId,
            ProductionLineId = lineId,
            Quantity = quantity,
            StartDate = start,
            EstimatedEndDate = start.AddMinutes(minutes),
            Status = OrderStatuses.Pending
        };

        _context.WorkOrders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<OperationResult> StartOrderAsync(int orderId)
    {
        var order = await _context.WorkOrders
            .Include(item => item.Product)
            .ThenInclude(item => item.ProductMaterials)
            .ThenInclude(item => item.Material)
            .Include(item => item.ProductionLine)
            .FirstOrDefaultAsync(item => item.Id == orderId);

        if (order == null)
        {
            return new OperationResult(false, "Заказ не найден.");
        }

        if (order.ProductionLine == null)
        {
            return new OperationResult(false, "Для заказа не выбрана производственная линия.");
        }

        if (order.ProductionLine.Status != LineStatuses.Active)
        {
            return new OperationResult(false, "Выбранная линия остановлена.");
        }

        var materialCheck = await HasMaterialsAsync(order.ProductId, order.Quantity);
        if (!materialCheck.Success)
        {
            return materialCheck;
        }

        foreach (var item in order.Product.ProductMaterials)
        {
            item.Material.Quantity -= item.QuantityNeeded * order.Quantity;
        }

        order.Status = OrderStatuses.InProgress;
        order.ProgressPercent = Math.Max(order.ProgressPercent, 1);
        order.ProductionLine.CurrentWorkOrderId = order.Id;
        await _context.SaveChangesAsync();
        return new OperationResult(true, "Заказ запущен в производство.");
    }

    public async Task UpdateProgressAsync(int orderId, int percent)
    {
        var order = await _context.WorkOrders.Include(item => item.ProductionLine).FirstOrDefaultAsync(item => item.Id == orderId);
        if (order == null)
        {
            return;
        }

        order.ProgressPercent = Math.Clamp(percent, 0, 100);
        if (order.ProgressPercent >= 100)
        {
            order.Status = OrderStatuses.Completed;
            if (order.ProductionLine != null && order.ProductionLine.CurrentWorkOrderId == order.Id)
            {
                order.ProductionLine.CurrentWorkOrderId = null;
            }
        }
        else if (order.ProgressPercent > 0 && order.Status == OrderStatuses.Pending)
        {
            order.Status = OrderStatuses.InProgress;
        }

        await _context.SaveChangesAsync();
    }
}
