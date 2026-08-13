namespace MchTrack.Api.Models;

public class Mother
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty; // e.g. MCH-2026-00001
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty; // normalized format
    public DateOnly? DateOfBirth { get; set; }

    public int VillageId { get; set; }
    public Village Village { get; set; } = null!;

    public bool IsActive { get; set; } = true; // nothing is ever hard-deleted

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }

    public ICollection<Pregnancy> Pregnancies { get; set; } = new List<Pregnancy>();
}