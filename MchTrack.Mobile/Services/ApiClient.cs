using System.Net.Http.Json;
using System.Text.Json;

namespace MchTrack.Mobile.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    // adb reverse tunnels this straight to your PC's port 5130 over USB —
    // no IP address needed, and it won't break if your hotspot IP changes.
    private const string BaseUrl = "https://mchtrack-api-bjajengeezawdkhq.centralus-01.azurewebsites.net";

    public ApiClient()
    {
        _http = new HttpClient { BaseAddress = new Uri(BaseUrl) };
    }

    public void SetToken(string token)
    {
        _http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<LoginResponse?> LoginAsync(string email, string password)
    {
        var response = await _http.PostAsJsonAsync("/api/Auth/login", new { email, password });

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<LoginResponse>();
    }

    public async Task<string?> GetStoredTokenAsync()
    {
        return await SecureStorage.GetAsync("auth_token");
    }

    public async Task<List<Village>> GetVillagesAsync()
    {
        var result = await _http.GetFromJsonAsync<List<Village>>("/api/villages");
        return result ?? new List<Village>();
    }

    public async Task<(bool Success, MotherDto? Mother, string? Error)> RegisterMotherAsync(RegisterMotherRequest request)
    {
        var response = await _http.PostAsJsonAsync("/api/Mothers", request);

        if (response.IsSuccessStatusCode)
        {
            var mother = await response.Content.ReadFromJsonAsync<MotherDto>();
            return (true, mother, null);
        }

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, null, ExtractErrorMessage(errorBody));
    }

    public async Task<DashboardSummary?> GetDashboardSummaryAsync()
    {
        return await _http.GetFromJsonAsync<DashboardSummary>("/api/dashboard/summary");
    }

    public async Task<List<MotherSearchResult>> SearchMothersAsync(string? query = null)
    {
        var url = string.IsNullOrWhiteSpace(query)
            ? "/api/search/mothers"
            : $"/api/search/mothers?q={Uri.EscapeDataString(query)}";

        var result = await _http.GetFromJsonAsync<List<MotherSearchResult>>(url);
        return result ?? new List<MotherSearchResult>();
    }

    public async Task<MotherProfile?> GetMotherProfileAsync(int motherId)
    {
        return await _http.GetFromJsonAsync<MotherProfile>($"/api/Mothers/{motherId}/profile");
    }

    public async Task<List<Defaulter>> GetDefaultersAsync()
    {
        var result = await _http.GetFromJsonAsync<List<Defaulter>>("/api/reports/defaulters");
        return result ?? new List<Defaulter>();
    }

    public async Task<List<AppNotification>> GetNotificationsAsync()
    {
        var result = await _http.GetFromJsonAsync<List<AppNotification>>("/api/notifications");
        return result ?? new List<AppNotification>();
    }

    public async Task MarkNotificationReadAsync(int id)
    {
        await _http.PutAsync($"/api/notifications/{id}/read", null);
    }

    public async Task<(bool Success, AncVisitResult? Result, string? Error)> RecordAncVisitAsync(int pregnancyId, RecordAncVisitRequest request)
    {
        var response = await _http.PostAsJsonAsync($"/api/pregnancies/{pregnancyId}/anc-visits", request);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<AncVisitResult>();
            return (true, result, null);
        }

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, null, ExtractErrorMessage(errorBody));
    }

    public async Task<(bool Success, ChildRegistrationResult? Result, string? Error)> RegisterChildAsync(RegisterChildRequest request)
    {
        var response = await _http.PostAsJsonAsync("/api/Children", request);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<ChildRegistrationResult>();
            return (true, result, null);
        }

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, null, ExtractErrorMessage(errorBody));
    }

    public async Task<ChildImmunizationDetail?> GetChildImmunizationsAsync(int childId)
    {
        var response = await _http.GetAsync($"/api/Children/{childId}/immunizations");
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<ChildImmunizationDetail>();
    }

    public async Task<bool> AdministerDoseAsync(int immunizationRecordId, DateOnly dateGiven)
    {
        var response = await _http.PutAsJsonAsync($"/api/immunization-records/{immunizationRecordId}/administer",
            new { dateGiven });
        return response.IsSuccessStatusCode;
    }

    public async Task<(bool Success, GrowthRecordResult? Result, string? Error)> RecordGrowthAsync(int childId, RecordGrowthRequest request)
    {
        var response = await _http.PostAsJsonAsync($"/api/Children/{childId}/growth-records", request);

        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<GrowthRecordResult>();
            return (true, result, null);
        }

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, null, ExtractErrorMessage(errorBody));
    }

    public async Task<List<GrowthRecordResult>> GetGrowthRecordsAsync(int childId)
    {
        var response = await _http.GetAsync($"/api/Children/{childId}/growth-records");
        if (!response.IsSuccessStatusCode) return new List<GrowthRecordResult>();
        var result = await response.Content.ReadFromJsonAsync<List<GrowthRecordResult>>();
        return result ?? new List<GrowthRecordResult>();
    }

    public async Task<byte[]?> DownloadDefaultersPdfAsync()
    {
        var response = await _http.GetAsync("/api/reports/defaulters/pdf");
        return response.IsSuccessStatusCode ? await response.Content.ReadAsByteArrayAsync() : null;
    }

    public async Task<byte[]?> DownloadDefaultersExcelAsync()
    {
        var response = await _http.GetAsync("/api/reports/defaulters/excel");
        return response.IsSuccessStatusCode ? await response.Content.ReadAsByteArrayAsync() : null;
    }

    public async Task<(bool Success, List<AuditLogEntry> Entries, string? Error)> GetAuditLogAsync()
    {
        var response = await _http.GetAsync("/api/audit-log");
        if (!response.IsSuccessStatusCode)
            return (false, new List<AuditLogEntry>(), $"{(int)response.StatusCode}");

        var entries = await response.Content.ReadFromJsonAsync<List<AuditLogEntry>>();
        return (true, entries ?? new List<AuditLogEntry>(), null);
    }

    public async Task<List<DueImmunization>> GetImmunizationsDueThisWeekAsync()
    {
        var result = await _http.GetFromJsonAsync<List<DueImmunization>>("/api/immunization-records/due-this-week");
        return result ?? new List<DueImmunization>();
    }

    public async Task<(bool Success, string? Error)> ChangePasswordAsync(string currentPassword, string newPassword)
    {
        var response = await _http.PostAsJsonAsync("/api/Auth/change-password",
            new { currentPassword, newPassword });

        if (response.IsSuccessStatusCode)
            return (true, null);

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, ExtractErrorMessage(errorBody));
    }

    public async Task<(bool Success, int SentTo, string? Error)> SendToMotherAsync(int motherId, string message)
    {
        var response = await _http.PostAsJsonAsync("/api/messaging/send/mother", new { motherId, message });
        return await ParseSendResultAsync(response);
    }

    public async Task<(bool Success, int SentTo, string? Error)> SendToNumberAsync(string phoneNumber, string message)
    {
        var response = await _http.PostAsJsonAsync("/api/messaging/send/number", new { phoneNumber, message });
        return await ParseSendResultAsync(response);
    }

    public async Task<(bool Success, int SentTo, string? Error)> SendToVillageAsync(int villageId, string message)
    {
        var response = await _http.PostAsJsonAsync("/api/messaging/send/village", new { villageId, message });
        return await ParseSendResultAsync(response);
    }

    private static async Task<(bool Success, int SentTo, string? Error)> ParseSendResultAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            var doc = await response.Content.ReadFromJsonAsync<SendResult>();
            return (true, doc?.SentTo ?? 0, null);
        }

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, 0, ExtractErrorMessage(errorBody));
    }

    public class SendResult
    {
        public int SentTo { get; set; }
    }

    public async Task<List<ManagedUser>> GetUsersAsync()
    {
        var result = await _http.GetFromJsonAsync<List<ManagedUser>>("/api/users");
        return result ?? new List<ManagedUser>();
    }

    public async Task<List<string>> GetRolesAsync()
    {
        var result = await _http.GetFromJsonAsync<List<string>>("/api/users/roles");
        return result ?? new List<string>();
    }

    public async Task<bool> UpdateUserStatusAsync(string userId, bool isActive)
    {
        var response = await _http.PutAsJsonAsync($"/api/users/{userId}/status", new { isActive });
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UpdateUserRoleAsync(string userId, string role)
    {
        var response = await _http.PutAsJsonAsync($"/api/users/{userId}/role", new { role });
        return response.IsSuccessStatusCode;
    }

    public async Task<(bool Success, string? Error)> CreateUserAsync(string email, string fullName, string password, string role, int? villageId)
    {
        var response = await _http.PostAsJsonAsync("/api/Auth/create-user",
            new { email, fullName, password, role, villageId });

        if (response.IsSuccessStatusCode)
            return (true, null);

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, ExtractErrorMessage(errorBody));
    }

    public async Task<bool> UpdateUserInfoAsync(string userId, string fullName, string email, int? villageId)
    {
        var response = await _http.PutAsJsonAsync($"/api/users/{userId}",
            new { fullName, email, villageId });
        return response.IsSuccessStatusCode;
    }

    public async Task<List<AppointmentSummary>> GetAppointmentsByDateAsync(DateOnly date)
    {
        var result = await _http.GetFromJsonAsync<List<AppointmentSummary>>($"/api/appointments/by-date?date={date:yyyy-MM-dd}");
        return result ?? new List<AppointmentSummary>();
    }

    public async Task<ReportsSummary?> GetReportsSummaryAsync()
    {
        return await _http.GetFromJsonAsync<ReportsSummary>("/api/reports/summary");
    }

    public async Task<List<AppointmentSummary>> GetTodayScheduleAsync()
    {
        var result = await _http.GetFromJsonAsync<List<AppointmentSummary>>("/api/dashboard/today-schedule");
        return result ?? new List<AppointmentSummary>();
    }

    private static string ExtractErrorMessage(string rawBody)
    {
        try
        {
            var doc = System.Text.Json.JsonDocument.Parse(rawBody);
            if (doc.RootElement.TryGetProperty("message", out var messageProp))
                return messageProp.GetString() ?? "Something went wrong.";
        }
        catch
        {
            // Not JSON, or unexpected shape — fall back to a generic message below.
        }

        return "Something went wrong. Please try again.";
    }

    public async Task<(bool Success, string? Error)> UpdateMotherAsync(int motherId, string fullName, string phoneNumber, DateOnly? dateOfBirth, int villageId)
    {
        var response = await _http.PutAsJsonAsync($"/api/Mothers/{motherId}",
            new { fullName, phoneNumber, dateOfBirth, villageId });

        if (response.IsSuccessStatusCode)
            return (true, null);

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, ExtractErrorMessage(errorBody));
    }

    public async Task<(bool Success, string? ResetToken, string Message)> ForgotPasswordAsync(string email)
    {
        var response = await _http.PostAsJsonAsync("/api/Auth/forgot-password", new { email });
        var doc = await response.Content.ReadFromJsonAsync<ForgotPasswordResponse>();

        return (response.IsSuccessStatusCode, doc?.ResetToken, doc?.Message ?? "Something went wrong.");
    }

    public async Task<(bool Success, string? Error)> ResetPasswordAsync(string email, string token, string newPassword)
    {
        var response = await _http.PostAsJsonAsync("/api/Auth/reset-password", new { email, token, newPassword });

        if (response.IsSuccessStatusCode)
            return (true, null);

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, ExtractErrorMessage(errorBody));
    }

    public async Task<List<Province>> GetProvincesAsync()
    {
        var result = await _http.GetFromJsonAsync<List<Province>>("/api/geography/provinces");
        return result ?? new List<Province>();
    }

    public async Task<List<District>> GetDistrictsAsync(int? provinceId = null)
    {
        var url = provinceId is null ? "/api/geography/districts" : $"/api/geography/districts?provinceId={provinceId}";
        var result = await _http.GetFromJsonAsync<List<District>>(url);
        return result ?? new List<District>();
    }

    public async Task<List<Chiefdom>> GetChiefdomsAsync(int? districtId = null)
    {
        var url = districtId is null ? "/api/geography/chiefdoms" : $"/api/geography/chiefdoms?districtId={districtId}";
        var result = await _http.GetFromJsonAsync<List<Chiefdom>>(url);
        return result ?? new List<Chiefdom>();
    }

    public async Task<List<VillageWithChiefdom>> GetVillagesByChiefdomAsync(int? chiefdomId = null)
    {
        var url = chiefdomId is null ? "/api/geography/villages" : $"/api/geography/villages?chiefdomId={chiefdomId}";
        var result = await _http.GetFromJsonAsync<List<VillageWithChiefdom>>(url);
        return result ?? new List<VillageWithChiefdom>();
    }

    public async Task<(bool Success, string? Error)> CreateVillageAsync(string name, int chiefdomId)
    {
        var response = await _http.PostAsJsonAsync("/api/geography/villages", new { name, chiefdomId });
        if (response.IsSuccessStatusCode) return (true, null);
        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, ExtractErrorMessage(errorBody));
    }

    public async Task<(bool Success, string? Error)> CreateChiefdomAsync(string name, int districtId)
    {
        var response = await _http.PostAsJsonAsync("/api/geography/chiefdoms", new { name, districtId });
        if (response.IsSuccessStatusCode) return (true, null);
        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, ExtractErrorMessage(errorBody));
    }

    public async Task<(bool Success, int? PregnancyId, string? Error)> StartNewPregnancyAsync(int motherId, DateOnly lmp)
    {
        var response = await _http.PostAsJsonAsync($"/api/Mothers/{motherId}/pregnancies", new { lastMenstrualPeriod = lmp });

        if (response.IsSuccessStatusCode)
        {
            var doc = await response.Content.ReadFromJsonAsync<PregnancyStartedResult>();
            return (true, doc?.PregnancyId, null);
        }

        var errorBody = await response.Content.ReadAsStringAsync();
        return (false, null, ExtractErrorMessage(errorBody));
    }

    public class PregnancyStartedResult
    {
        public int PregnancyId { get; set; }
        public DateOnly ExpectedDeliveryDate { get; set; }
    }
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public bool MustChangePassword { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class Village
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class RegisterMotherRequest
{
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public int VillageId { get; set; }
    public DateOnly? LastMenstrualPeriod { get; set; }
}

public class MotherDto
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public int? OpenPregnancyId { get; set; }
    public DateOnly? ExpectedDeliveryDate { get; set; }
}

public class DashboardSummary
{
    public int TotalMothers { get; set; }
    public int OpenPregnancies { get; set; }
    public int HighRiskPregnancies { get; set; }
    public int TotalChildren { get; set; }
    public int TotalDefaulters { get; set; }
    public int AppointmentsToday { get; set; }
}

public class MotherSearchResult
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public int? OpenPregnancyId { get; set; }
    public string? RiskLevel { get; set; }
}

public class MotherSearchDisplay
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public int? OpenPregnancyId { get; set; }
    public string? RiskLevel { get; set; }
    public string InitialLetter => FullName.Length > 0 ? FullName[0].ToString().ToUpper() : "?";
}

public class MotherProfile
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public List<PregnancySummary> Pregnancies { get; set; } = new();
    public List<ChildSummary> Children { get; set; } = new();
}

public class PregnancySummary
{
    public int Id { get; set; }
    public DateOnly LastMenstrualPeriod { get; set; }
    public DateOnly ExpectedDeliveryDate { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
    public string? DeliveryMode { get; set; }
    public string? DeliveryComplications { get; set; }
    public string? PlaceOfDelivery { get; set; }
    public List<AncVisitSummary> Visits { get; set; } = new();
}

public class AncVisitSummary
{
    public int Id { get; set; }
    public DateOnly VisitDate { get; set; }
    public int GestationalAgeWeeks { get; set; }
    public string RiskLevelAtVisit { get; set; } = string.Empty;
    public string? BloodPressure { get; set; }
    public decimal? WeightKg { get; set; }
    public decimal? HaemoglobinLevel { get; set; }
}

public class ChildSummary
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int DosesGiven { get; set; }
    public int DosesTotal { get; set; }
}

public class Defaulter
{
    public int AppointmentId { get; set; }
    public int MotherId { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public DateOnly ScheduledDate { get; set; }
    public int DaysOverdue { get; set; }
    public bool DefaulterFollowUpSent { get; set; }
}

public class AppNotification
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationDisplay
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }

    public string Icon => Type switch
    {
        "HighRiskPregnancy" => "\u26A0", // ⚠
        "ImmunizationDue" => "\uD83D\uDC89", // 💉
        "AppointmentReminder" => "\uD83D\uDCC5", // 📅
        _ => "\uD83D\uDD14" // 🔔
    };

    public Color IconBackgroundColor => Type switch
    {
        "HighRiskPregnancy" => Color.FromArgb("#DC2626"),
        "ImmunizationDue" => Color.FromArgb("#3B82F6"),
        "AppointmentReminder" => Color.FromArgb("#F2994A"),
        _ => Color.FromArgb("#1B5E20")
    };

    public string RelativeTime
    {
        get
        {
            var span = DateTime.Now - CreatedAt;
            if (span.TotalMinutes < 1) return "Just now";
            if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes}m ago";
            if (span.TotalHours < 24) return $"{(int)span.TotalHours}h ago";
            if (span.TotalDays < 7) return $"{(int)span.TotalDays}d ago";
            return CreatedAt.ToString("d MMM yyyy");
        }
    }
}
public class RecordAncVisitRequest
{
    public DateOnly VisitDate { get; set; }
    public decimal? WeightKg { get; set; }
    public string? BloodPressure { get; set; }
    public decimal? HaemoglobinLevel { get; set; }
    public string? UrineTestResult { get; set; }
    public string? Presentation { get; set; }
    public string? DangerSigns { get; set; }
    public string? TreatmentsGiven { get; set; }
    public DateOnly? NextAppointmentDate { get; set; }
    public TimeOnly? NextAppointmentTime { get; set; }
}

public class AncVisitResult
{
    public int VisitId { get; set; }
    public int GestationalAgeWeeks { get; set; }
    public string RiskLevel { get; set; } = string.Empty;
    public List<string> RiskReasons { get; set; } = new();
    public bool HighRiskAlertRaised { get; set; }
    public int? AppointmentId { get; set; }
}

public class RegisterChildRequest
{
    public int PregnancyId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string? DeliveryMode { get; set; }
    public string? DeliveryComplications { get; set; }
    public string? PlaceOfDelivery { get; set; }
    public bool CloseDelivery { get; set; } = true;
}

public class ChildRegistrationResult
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int ImmunizationDosesScheduled { get; set; }
}

public class ChildImmunizationDetail
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public List<ImmunizationDose> Doses { get; set; } = new();
}

public class ImmunizationDose
{
    public int Id { get; set; }
    public string VaccineName { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public DateOnly? DateGiven { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class RecordGrowthRequest
{
    public DateOnly VisitDate { get; set; }
    public decimal WeightKg { get; set; }
    public decimal? HeightCm { get; set; }
    public decimal? MuacCm { get; set; }
}

public class GrowthRecordResult
{
    public int Id { get; set; }
    public DateOnly VisitDate { get; set; }
    public decimal WeightKg { get; set; }
    public decimal? HeightCm { get; set; }
    public decimal? MuacCm { get; set; }
    public string NutritionStatus { get; set; } = string.Empty;
}

public class AuditLogEntry
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string TableName { get; set; } = string.Empty;
    public string RecordId { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public List<string> ChangedFields { get; set; } = new();
}

public class DueImmunization
{
    public int Id { get; set; }
    public int ChildId { get; set; }
    public string ChildName { get; set; } = string.Empty;
    public string VaccineName { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
}

public class ManagedUser
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? VillageId { get; set; }
    public List<string> Roles { get; set; } = new();
}

public class ManagedUserDisplay
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<string> Roles { get; set; } = new();
    public string RolesDisplay => Roles.Count > 0 ? string.Join(", ", Roles) : "No role assigned";
}

public class AppointmentSummary
{
    public int Id { get; set; }
    public int MotherId { get; set; }
    public string MotherName { get; set; } = string.Empty;
    public DateOnly ScheduledDate { get; set; }
    public TimeOnly? ScheduledTime { get; set; }
    public string Status { get; set; } = string.Empty;
}
public class ReportsSummary
{
    public int NewMothers { get; set; }
    public int NewMothersChangePercent { get; set; }
    public int AncVisits { get; set; }
    public int AncVisitsChangePercent { get; set; }
    public int Immunizations { get; set; }
    public int ImmunizationsChangePercent { get; set; }
    public int HighRisk { get; set; }
    public int HighRiskChangePercent { get; set; }
    public List<WeeklyAttendancePoint> WeeklyAttendance { get; set; } = new();
}

public class WeeklyAttendancePoint
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class ForgotPasswordResponse
{
    public string Message { get; set; } = string.Empty;
    public string? ResetToken { get; set; }
}

public class Province
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class District
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ProvinceId { get; set; }
}

public class Chiefdom
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DistrictId { get; set; }
}

public class VillageWithChiefdom
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ChiefdomId { get; set; }
}