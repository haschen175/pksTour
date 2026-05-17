using System.ComponentModel.DataAnnotations;

namespace ProductionControl.Models;

public class ProductionLine
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [StringLength(20)]
    public string Status { get; set; } = LineStatuses.Active;

    public float EfficiencyFactor { get; set; } = 1.0f;

    public int? CurrentWorkOrderId { get; set; }
    public WorkOrder? CurrentWorkOrder { get; set; }

    public ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
}

public static class LineStatuses
{
    public const string Active = "Active";
    public const string Stopped = "Stopped";
}
