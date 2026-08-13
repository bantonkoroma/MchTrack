namespace MchTrack.Api.Models;

public class District
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public int ProvinceId { get; set; }
    public Province Province { get; set; } = null!;

    public ICollection<Chiefdom> Chiefdoms { get; set; } = new List<Chiefdom>();
}