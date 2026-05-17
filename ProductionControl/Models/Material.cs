using System.ComponentModel.DataAnnotations;

namespace ProductionControl.Models;

public class Material
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    [StringLength(20)]
    public string UnitOfMeasure { get; set; } = "шт";

    public decimal MinimalStock { get; set; }

    public ICollection<ProductMaterial> ProductMaterials { get; set; } = new List<ProductMaterial>();
}
