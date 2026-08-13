namespace MchTrack.Api.Dtos;

public class ChildDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int ImmunizationDosesScheduled { get; set; }
}