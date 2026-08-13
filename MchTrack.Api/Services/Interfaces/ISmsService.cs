namespace MchTrack.Api.Services.Interfaces;

public interface ISmsService
{
    Task SendAsync(int motherId, string phoneNumber, string message, string messageType);
}