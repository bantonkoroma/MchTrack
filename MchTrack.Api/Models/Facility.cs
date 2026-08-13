namespace MchTrack.Api.Models;

public class Facility
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int VillageId { get; set; }
    public Village Village { get; set; } = null!;
}