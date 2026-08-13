namespace MchTrack.Api.Models;

public class Notification
{
    public int Id { get; set; }

    public int MotherId { get; set; }
    public Mother Mother { get; set; } = null!;

    public string Type { get; set; } = string.Empty;   // e.g. "HighRiskPregnancy"
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}