namespace MchTrack.Api.Models;

public class Village
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int ChiefdomId { get; set; }
    public Chiefdom Chiefdom { get; set; } = null!;

    public ICollection<Facility> Facilities { get; set; } = new List<Facility>();
}