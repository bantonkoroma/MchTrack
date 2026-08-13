namespace MchTrack.Api.Dtos;

public class RecordGrowthRequest
{
    public DateOnly VisitDate { get; set; }
    public decimal WeightKg { get; set; }
    public decimal? HeightCm { get; set; }
    public decimal? MuacCm { get; set; }
}