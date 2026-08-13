namespace MchTrack.Api.Dtos;

public class RegisterChildRequest
{
    public int PregnancyId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? DeliveryMode { get; set; }
    public string? DeliveryComplications { get; set; }
    public string? PlaceOfDelivery { get; set; }
    public bool CloseDelivery { get; set; } = true;
}