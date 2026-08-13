namespace MchTrack.Api.Dtos;

public class PregnancyStartedDto
{
    public int PregnancyId { get; set; }
    public DateOnly ExpectedDeliveryDate { get; set; }
}