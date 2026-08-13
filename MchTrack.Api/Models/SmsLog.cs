namespace MchTrack.Api.Models;

public class SmsLog
{
    public int Id { get; set; }

    public int MotherId { get; set; }
    public Mother Mother { get; set; } = null!;

    public string PhoneNumber { get; set; } = string.Empty;
    public string MessageBody { get; set; } = string.Empty;
    public string MessageType { get; set; } = string.Empty; // e.g. "Reminder3Day", "DefaulterFollowUp"
    public string Status { get; set; } = "Pending";          // Pending, Sent, Failed, Delivered
    public string? ProviderMessageId { get; set; }           // Twilio's SID, once wired up

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentAt { get; set; }
}