namespace MchTrack.Api.Models;

public class Chiefdom
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int DistrictId { get; set; }
    public District District { get; set; } = null!;

    public ICollection<Village> Villages { get; set; } = new List<Village>();
}