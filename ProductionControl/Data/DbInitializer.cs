using Microsoft.EntityFrameworkCore;
using ProductionControl.Models;

namespace ProductionControl.Data;

public static class DbInitializer
{
    public static void Initialize(ProductionDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Products.Any())
        {
            return;
        }

        var steel = new Material { Name = "Листовая сталь", Quantity = 420, UnitOfMeasure = "кг", MinimalStock = 120 };
        var plastic = new Material { Name = "Пластик ABS", Quantity = 90, UnitOfMeasure = "кг", MinimalStock = 100 };
        var chips = new Material { Name = "Контроллеры", Quantity = 260, UnitOfMeasure = "шт", MinimalStock = 80 };
        var paint = new Material { Name = "Порошковая краска", Quantity = 55, UnitOfMeasure = "кг", MinimalStock = 45 };
        var fasteners = new Material { Name = "Крепеж", Quantity = 1600, UnitOfMeasure = "шт", MinimalStock = 500 };

        var products = new[]
        {
            new Product
            {
                Name = "Панель управления",
                Description = "Электронный модуль для промышленного оборудования.",
                Specifications = "{\"voltage\":\"24V\",\"protection\":\"IP54\"}",
                Category = "Электроника",
                MinimalStock = 20,
                ProductionTimePerUnit = 45,
                ProductMaterials =
                {
                    new ProductMaterial { Material = chips, QuantityNeeded = 2 },
                    new ProductMaterial { Material = plastic, QuantityNeeded = 0.8m },
                    new ProductMaterial { Material = fasteners, QuantityNeeded = 8 }
                }
            },
            new Product
            {
                Name = "Металлический корпус",
                Description = "Корпус для шкафов автоматики и приборов.",
                Specifications = "{\"material\":\"steel\",\"finish\":\"powder paint\"}",
                Category = "Металлоизделия",
                MinimalStock = 15,
                ProductionTimePerUnit = 35,
                ProductMaterials =
                {
                    new ProductMaterial { Material = steel, QuantityNeeded = 6 },
                    new ProductMaterial { Material = paint, QuantityNeeded = 0.4m },
                    new ProductMaterial { Material = fasteners, QuantityNeeded = 12 }
                }
            },
            new Product
            {
                Name = "Сенсорный терминал",
                Description = "Готовое изделие для операторских постов.",
                Specifications = "{\"screen\":\"10 inch\",\"interface\":\"Ethernet\"}",
                Category = "Готовая продукция",
                MinimalStock = 10,
                ProductionTimePerUnit = 75,
                ProductMaterials =
                {
                    new ProductMaterial { Material = chips, QuantityNeeded = 4 },
                    new ProductMaterial { Material = plastic, QuantityNeeded = 1.5m },
                    new ProductMaterial { Material = steel, QuantityNeeded = 2 },
                    new ProductMaterial { Material = fasteners, QuantityNeeded = 16 }
                }
            }
        };

        var lines = new[]
        {
            new ProductionLine { Name = "Линия сборки №1", Status = LineStatuses.Active, EfficiencyFactor = 1.0f },
            new ProductionLine { Name = "Линия металлообработки", Status = LineStatuses.Active, EfficiencyFactor = 1.25f },
            new ProductionLine { Name = "Линия тестирования", Status = LineStatuses.Stopped, EfficiencyFactor = 0.8f }
        };

        context.Products.AddRange(products);
        context.ProductionLines.AddRange(lines);
        context.SaveChanges();

        var orders = new[]
        {
            new WorkOrder
            {
                ProductId = products[0].Id,
                ProductionLineId = lines[0].Id,
                Quantity = 30,
                StartDate = DateTime.Today.AddHours(9),
                EstimatedEndDate = DateTime.Today.AddHours(9).AddMinutes(30 * products[0].ProductionTimePerUnit / lines[0].EfficiencyFactor),
                Status = OrderStatuses.InProgress,
                ProgressPercent = 35
            },
            new WorkOrder
            {
                ProductId = products[1].Id,
                ProductionLineId = lines[1].Id,
                Quantity = 40,
                StartDate = DateTime.Today.AddDays(1).AddHours(8),
                EstimatedEndDate = DateTime.Today.AddDays(1).AddHours(8).AddMinutes(40 * products[1].ProductionTimePerUnit / lines[1].EfficiencyFactor),
                Status = OrderStatuses.Pending
            }
        };

        context.WorkOrders.AddRange(orders);
        context.SaveChanges();

        lines[0].CurrentWorkOrderId = orders[0].Id;
        context.SaveChanges();
    }
}
