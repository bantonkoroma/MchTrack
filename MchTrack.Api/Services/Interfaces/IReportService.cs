namespace MchTrack.Api.Services.Interfaces;

public interface IReportService
{
    Task<byte[]> GenerateDefaultersPdfAsync();
    Task<byte[]> GenerateDefaultersExcelAsync();
}