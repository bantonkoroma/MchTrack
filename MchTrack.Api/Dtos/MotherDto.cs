namespace MchTrack.Api.Dtos;

public class MotherDto
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public int? OpenPregnancyId { get; set; }
    public DateOnly? ExpectedDeliveryDate { get; set; }
}