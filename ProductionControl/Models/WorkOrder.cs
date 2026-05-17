using System.ComponentModel.DataAnnotations;

namespace ProductionControl.Models;

public class WorkOrder
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int? ProductionLineId { get; set; }
    public ProductionLine? ProductionLine { get; set; }

    public int Quantity { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EstimatedEndDate { get; set; }

    [StringLength(20)]
    public string Status { get; set; } = OrderStatuses.Pending;

    public int ProgressPercent { get; set; }
}

public static class OrderStatuses
{
    public const string Pending = "Pending";
    public const string InProgress = "InProgress";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
}
