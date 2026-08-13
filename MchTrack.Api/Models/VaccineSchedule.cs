namespace MchTrack.Api.Models;

public class VaccineSchedule
{
    public int Id { get; set; }
    public string VaccineName { get; set; } = string.Empty; // e.g. "BCG", "Penta 1", "Measles"
    public int DueAgeDays { get; set; }                      // days after birth this dose is due
    public int DisplayOrder { get; set; }
}