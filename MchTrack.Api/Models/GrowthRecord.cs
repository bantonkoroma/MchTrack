namespace MchTrack.Api.Models;

public class GrowthRecord
{
    public int Id { get; set; }

    public int ChildId { get; set; }
    public Child Child { get; set; } = null!;

    public DateOnly VisitDate { get; set; }
    public decimal WeightKg { get; set; }
    public decimal? HeightCm { get; set; }
    public decimal? MuacCm { get; set; }        // mid-upper arm circumference — malnutrition screening
    public string NutritionStatus { get; set; } = "Normal"; // Normal, Moderate, Severe

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
}