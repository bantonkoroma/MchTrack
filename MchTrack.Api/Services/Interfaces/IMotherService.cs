using MchTrack.Api.Dtos;
using static MchTrack.Api.Controllers.MothersController;

namespace MchTrack.Api.Services.Interfaces;

public interface IMotherService
{
    Task<MotherDto> RegisterAsync(RegisterMotherRequest request, string? currentUserId);
    Task<MotherDto?> GetByIdAsync(int id);
    Task<AncVisitDto> RecordAncVisitAsync(int pregnancyId, RecordAncVisitRequest request, string? currentUserId);

    Task<MotherProfileDto?> GetProfileAsync(int motherId);
    Task<MotherDto?> UpdateAsync(int motherId, UpdateMotherRequest request);
    Task<PregnancyStartedDto?> StartNewPregnancyAsync(int motherId, DateOnly lastMenstrualPeriod);
}