namespace MchTrack.Api.Models;

public class AuditLog
{
    public int Id { get; set; }

    public string? UserId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;      // Insert, Update, Delete
    public string? BeforeValues { get; set; }                 // JSON snapshot
    public string? AfterValues { get; set; }                  // JSON snapshot

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}