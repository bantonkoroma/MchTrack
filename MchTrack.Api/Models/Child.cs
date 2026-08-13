namespace MchTrack.Api.Models;

public class Child
{
    public int Id { get; set; }

    public int PregnancyId { get; set; }
    public Pregnancy Pregnancy { get; set; } = null!; // links back to the mother via Pregnancy.Mother

    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty; // Male, Female

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    public ICollection<ImmunizationRecord> ImmunizationRecords { get; set; } = new List<ImmunizationRecord>();
    public ICollection<GrowthRecord> GrowthRecords { get; set; } = new List<GrowthRecord>();
}