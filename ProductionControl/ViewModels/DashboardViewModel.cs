using ProductionControl.Models;

namespace ProductionControl.ViewModels;

public class DashboardViewModel
{
    public List<Material> Materials { get; set; } = [];
    public List<Product> Products { get; set; } = [];
    public List<ProductionLine> Lines { get; set; } = [];
    public List<WorkOrder> Orders { get; set; } = [];
    public List<string> Categories { get; set; } = [];
    public string? Category { get; set; }
    public string? Search { get; set; }
    public string? Message { get; set; }
}
