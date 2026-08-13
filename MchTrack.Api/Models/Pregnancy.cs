namespace MchTrack.Api.Models;

public class Pregnancy
{
    public int Id { get; set; }

    public int MotherId { get; set; }
    public Mother Mother { get; set; } = null!;

    public DateOnly LastMenstrualPeriod { get; set; }
    public DateOnly ExpectedDeliveryDate { get; set; } // calculated, never typed by a user

    public string RiskLevel { get; set; } = "Low"; // Low / Moderate / High — updated after each visit
    public bool IsClosed { get; set; } // true once delivery is recorded

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    public ICollection<AncVisit> AncVisits { get; set; } = new List<AncVisit>();

    public ICollection<Child> Children { get; set; } = new List<Child>();

    public string? DeliveryMode { get; set; }        // Vaginal, Cesarean, Assisted
    public string? DeliveryComplications { get; set; }
    public string? PlaceOfDelivery { get; set; }      // Facility, Home, En Route
}