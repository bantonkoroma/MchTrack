namespace MchTrack.Api.Dtos;

public record UpdateMotherRequest(string FullName, string PhoneNumber, DateOnly? DateOfBirth, int VillageId);