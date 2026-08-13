namespace MchTrack.Api.Dtos;

public class GrowthRecordDto
{
    public int Id { get; set; }
    public DateOnly VisitDate { get; set; }
    public decimal WeightKg { get; set; }
    public string NutritionStatus { get; set; } = string.Empty;
}