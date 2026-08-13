using MchTrack.Api.Dtos;

namespace MchTrack.Api.Services.Interfaces;

public interface IChildService
{
    Task<ChildDto> RegisterAsync(RegisterChildRequest request, string? currentUserId);
    Task<GrowthRecordDto> RecordGrowthAsync(int childId, RecordGrowthRequest request, string? currentUserId);
    Task<bool> RecordImmunizationAsync(int immunizationRecordId, RecordImmunizationRequest request, string? currentUserId);
}