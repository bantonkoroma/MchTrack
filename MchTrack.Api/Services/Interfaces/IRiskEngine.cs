using MchTrack.Api.Dtos;

namespace MchTrack.Api.Services.Interfaces;

public interface IRiskEngine
{
    RiskAssessmentResult Evaluate(RiskAssessmentInput input);
}