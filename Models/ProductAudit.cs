namespace ProductPortal.Models;

public class ProductAudit
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Action { get; set; } = ""; // Created/Updated/Deleted
    public string PerformedBy { get; set; } = "";
    public DateTime PerformedAtUtc { get; set; }
    public string SnapshotJson { get; set; } = ""; // product state after action
}
