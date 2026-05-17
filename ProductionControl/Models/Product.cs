using System.ComponentModel.DataAnnotations;

namespace ProductionControl.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public string Specifications { get; set; } = "{}";

    [StringLength(80)]
    public string Category { get; set; } = string.Empty;

    public int MinimalStock { get; set; }

    public int ProductionTimePerUnit { get; set; }

    public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}
