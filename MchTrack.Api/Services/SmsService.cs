using MchTrack.Api.Data;
using MchTrack.Api.Helpers;
using MchTrack.Api.Models;
using MchTrack.Api.Services.Interfaces;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace MchTrack.Api.Services;

public class SmsService : ISmsService
{
    private readonly MchTrackDbContext _db;
    private readonly IConfiguration _config;
    private static bool _twilioInitialized;

    public SmsService(MchTrackDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;

        if (!_twilioInitialized)
        {
            TwilioClient.Init(_config["Twilio:AccountSid"], _config["Twilio:AuthToken"]);
            _twilioInitialized = true;
        }
    }

    public async Task SendAsync(int motherId, string phoneNumber, string message, string messageType)
    {
        if (SmsContentFilter.ContainsBlockedContent(message))
            throw new InvalidOperationException(
                $"Blocked SMS content for mother {motherId}: message contains a disallowed clinical term.");

        var log = new SmsLog
        {
            MotherId = motherId,
            PhoneNumber = phoneNumber,
            MessageBody = message,
            MessageType = messageType,
            Status = "Pending"
        };
        _db.SmsLogs.Add(log);
        await _db.SaveChangesAsync();

        try
        {
            var fromNumber = _config["Twilio:FromPhoneNumber"]!;
            var result = await MessageResource.CreateAsync(
                body: message,
                from: new PhoneNumber(fromNumber),
                to: new PhoneNumber(phoneNumber)
            );

            log.Status = "Sent";
            log.ProviderMessageId = result.Sid;
            log.SentAt = DateTime.UtcNow;
        }
        catch (Exception ex)
        {
            // Expected for now, with placeholder credentials — logs the
            // failure instead of crashing the reminder run. Once real
            // Twilio credentials are in appsettings.json, this branch
            // stops firing and Status will read "Sent" instead.
            log.Status = "Failed";
            log.MessageBody += $" [Error: {ex.Message}]";
        }

        await _db.SaveChangesAsync();
    }
}