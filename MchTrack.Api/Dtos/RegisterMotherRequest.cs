namespace MchTrack.Api.Dtos;

public class RegisterMotherRequest
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public int VillageId { get; set; }

    // Optional: register a pregnancy at the same time as the mother
    public DateOnly? LastMenstrualPeriod { get; set; }
}