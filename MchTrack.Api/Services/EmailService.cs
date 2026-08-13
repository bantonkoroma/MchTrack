using MchTrack.Api.Services.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MchTrack.Api.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly HttpClient _http;

    public EmailService(IConfiguration config, IHttpClientFactory httpClientFactory)
    {
        _config = config;
        _http = httpClientFactory.CreateClient();
        _http.BaseAddress = new Uri("https://api.resend.com/");
    }

    public async Task SendAsync(string toEmail, string subject, string body)
    {
        var apiKey = _config["Email:ApiKey"];
        var fromAddress = _config["Email:FromAddress"] ?? "onboarding@resend.dev";

        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        var payload = new
        {
            from = $"MCH-Track <{fromAddress}>",
            to = new[] { toEmail },
            subject,
            text = body
        };

        var response = await _http.PostAsync("emails",
            new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json"));

        response.EnsureSuccessStatusCode();
    }
}