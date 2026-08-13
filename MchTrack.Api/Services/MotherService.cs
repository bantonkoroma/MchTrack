using MchTrack.Api.Data;
using MchTrack.Api.Dtos;
using MchTrack.Api.Helpers;
using MchTrack.Api.Models;
using MchTrack.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static MchTrack.Api.Controllers.MothersController;

namespace MchTrack.Api.Services;

public class MotherService : IMotherService
{
    private readonly MchTrackDbContext _db;
    private readonly IRiskEngine _riskEngine;

    public MotherService(MchTrackDbContext db, IRiskEngine riskEngine)
    {
        _db = db;
        _riskEngine = riskEngine;
    }

    public async Task<MotherDto> RegisterAsync(RegisterMotherRequest request, string? currentUserId)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();

        var mother = new Mother
        {
            PatientCode = await PatientCodeGenerator.GenerateAsync(_db),
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            DateOfBirth = request.DateOfBirth,
            VillageId = request.VillageId,
            CreatedBy = currentUserId
        };
        _db.Mothers.Add(mother);
        await _db.SaveChangesAsync(); // need mother.Id before creating the pregnancy

        Pregnancy? pregnancy = null;
        if (request.LastMenstrualPeriod is { } lmp)
        {
            pregnancy = new Pregnancy
            {
                MotherId = mother.Id,
                LastMenstrualPeriod = lmp,
                ExpectedDeliveryDate = PregnancyDateCalculator.CalculateExpectedDeliveryDate(lmp),
                CreatedBy = currentUserId
            };
            _db.Pregnancies.Add(pregnancy);
            await _db.SaveChangesAsync();
        }

        await transaction.CommitAsync();

        var village = await _db.Villages.FindAsync(mother.VillageId);

        return new MotherDto
        {
            Id = mother.Id,
            PatientCode = mother.PatientCode,
            FullName = mother.FullName,
            PhoneNumber = mother.PhoneNumber,
            VillageName = village?.Name ?? string.Empty,
            OpenPregnancyId = pregnancy?.Id,
            ExpectedDeliveryDate = pregnancy?.ExpectedDeliveryDate
        };
    }

    public async Task<MotherDto?> GetByIdAsync(int id)
    {
        var mother = await _db.Mothers
            .Include(m => m.Village)
            .Include(m => m.Pregnancies.Where(p => !p.IsClosed))
            .FirstOrDefaultAsync(m => m.Id == id);

        if (mother is null) return null;

        var openPregnancy = mother.Pregnancies.FirstOrDefault();

        return new MotherDto
        {
            Id = mother.Id,
            PatientCode = mother.PatientCode,
            FullName = mother.FullName,
            PhoneNumber = mother.PhoneNumber,
            VillageName = mother.Village.Name,
            OpenPregnancyId = openPregnancy?.Id,
            ExpectedDeliveryDate = openPregnancy?.ExpectedDeliveryDate
        };
    }

    public async Task<AncVisitDto> RecordAncVisitAsync(int pregnancyId, RecordAncVisitRequest request, string? currentUserId)
    {
        var pregnancy = await _db.Pregnancies
            .Include(p => p.Mother)
            .FirstOrDefaultAsync(p => p.Id == pregnancyId)
            ?? throw new KeyNotFoundException($"Pregnancy {pregnancyId} not found.");

        if (pregnancy.IsClosed)
            throw new InvalidOperationException("Cannot record a visit on a closed pregnancy.");

        using var transaction = await _db.Database.BeginTransactionAsync();

        // Action 1: save the visit, with gestational age calculated — never typed.
        var gestationalAge = PregnancyDateCalculator.CalculateGestationalAgeWeeks(
            pregnancy.LastMenstrualPeriod, request.VisitDate);

        var motherAge = pregnancy.Mother.DateOfBirth is { } dob
            ? request.VisitDate.Year - dob.Year - (request.VisitDate < dob.AddYears(request.VisitDate.Year - dob.Year) ? 1 : 0)
            : (int?)null;

        // Action 2: re-assess risk against the defined clinical rules.
        var riskResult = _riskEngine.Evaluate(new RiskAssessmentInput
        {
            MotherAgeYears = motherAge,
            BloodPressure = request.BloodPressure,
            HaemoglobinLevel = request.HaemoglobinLevel,
            DangerSigns = request.DangerSigns,
            Presentation = request.Presentation
        });

        var visit = new AncVisit
        {
            PregnancyId = pregnancy.Id,
            VisitDate = request.VisitDate,
            GestationalAgeWeeks = gestationalAge,
            WeightKg = request.WeightKg,
            BloodPressure = request.BloodPressure,
            HaemoglobinLevel = request.HaemoglobinLevel,
            UrineTestResult = request.UrineTestResult,
            Presentation = request.Presentation,
            DangerSigns = request.DangerSigns,
            TreatmentsGiven = request.TreatmentsGiven,
            RiskLevelAtVisit = riskResult.RiskLevel,
            NextAppointmentDate = request.NextAppointmentDate,
            CreatedBy = currentUserId
        };
        _db.AncVisits.Add(visit);

        pregnancy.RiskLevel = riskResult.RiskLevel;

        // Action 3: raise an alert if high risk, so the clinical lead sees it
        // without having to look for it.
        var alertRaised = riskResult.RiskLevel == "High";
        if (alertRaised)
        {
            _db.Notifications.Add(new Notification
            {
                MotherId = pregnancy.MotherId,
                Type = "HighRiskPregnancy",
                Message = $"{pregnancy.Mother.FullName} ({pregnancy.Mother.PatientCode}) classified " +
                          $"High risk at {gestationalAge} weeks: {string.Join(" ", riskResult.Reasons)}"
            });
        }

        // Action 4: create the appointment. The reminder-scheduling logic
        // itself comes in a later session — for now, creating the appointment
        // with its flags unset is what a future reminder engine will act on.
        Appointment? appointment = null;
        if (request.NextAppointmentDate is { } nextDate)
        {
            appointment = new Appointment
            {
                PregnancyId = pregnancy.Id,
                ScheduledDate = nextDate,
                ScheduledTime = request.NextAppointmentTime
            };
            _db.Appointments.Add(appointment);
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new AncVisitDto
        {
            VisitId = visit.Id,
            GestationalAgeWeeks = gestationalAge,
            RiskLevel = riskResult.RiskLevel,
            RiskReasons = riskResult.Reasons,
            HighRiskAlertRaised = alertRaised,
            AppointmentId = appointment?.Id
        };
    }

    public async Task<MotherProfileDto?> GetProfileAsync(int motherId)
    {
        var mother = await _db.Mothers
            .Include(m => m.Village)
            .Include(m => m.Pregnancies).ThenInclude(p => p.AncVisits)
            .Include(m => m.Pregnancies).ThenInclude(p => p.Children).ThenInclude(c => c.ImmunizationRecords)
            .FirstOrDefaultAsync(m => m.Id == motherId);

        if (mother is null) return null;

        return new MotherProfileDto
        {
            Id = mother.Id,
            PatientCode = mother.PatientCode,
            FullName = mother.FullName,
            PhoneNumber = mother.PhoneNumber,
            DateOfBirth = mother.DateOfBirth,
            VillageName = mother.Village.Name,
            Pregnancies = mother.Pregnancies
    .OrderByDescending(p => p.LastMenstrualPeriod)
    .Select(p => new PregnancySummaryDto
    {
        Id = p.Id,
        LastMenstrualPeriod = p.LastMenstrualPeriod,
        ExpectedDeliveryDate = p.ExpectedDeliveryDate,
        RiskLevel = p.RiskLevel,
        IsClosed = p.IsClosed,
        DeliveryMode = p.DeliveryMode,
        DeliveryComplications = p.DeliveryComplications,
        PlaceOfDelivery = p.PlaceOfDelivery,
        Visits = p.AncVisits
            .OrderByDescending(v => v.VisitDate)
            .Select(v => new AncVisitSummaryDto
            {
                Id = v.Id,
                VisitDate = v.VisitDate,
                GestationalAgeWeeks = v.GestationalAgeWeeks,
                RiskLevelAtVisit = v.RiskLevelAtVisit,
                BloodPressure = v.BloodPressure,
                WeightKg = v.WeightKg,
                HaemoglobinLevel = v.HaemoglobinLevel
            }).ToList()
    }).ToList(),
            Children = mother.Pregnancies
                .SelectMany(p => p.Children)
                .Select(c => new ChildSummaryDto
                {
                    Id = c.Id,
                    FullName = c.FullName,
                    DateOfBirth = c.DateOfBirth,
                    Gender = c.Gender,
                    DosesGiven = c.ImmunizationRecords.Count(r => r.Status == "Given"),
                    DosesTotal = c.ImmunizationRecords.Count
                }).ToList()
        };
    }

    public async Task<MotherDto?> UpdateAsync(int motherId, UpdateMotherRequest request)
    {
        var mother = await _db.Mothers.FirstOrDefaultAsync(m => m.Id == motherId);
        if (mother is null) return null;

        mother.FullName = request.FullName;
        mother.PhoneNumber = request.PhoneNumber;
        mother.DateOfBirth = request.DateOfBirth;
        mother.VillageId = request.VillageId;

        await _db.SaveChangesAsync();

        var village = await _db.Villages.FindAsync(mother.VillageId);

        return new MotherDto
        {
            Id = mother.Id,
            PatientCode = mother.PatientCode,
            FullName = mother.FullName,
            PhoneNumber = mother.PhoneNumber,
            VillageName = village?.Name ?? string.Empty,
            OpenPregnancyId = null,
            ExpectedDeliveryDate = null
        };
    }

    public async Task<PregnancyStartedDto?> StartNewPregnancyAsync(int motherId, DateOnly lastMenstrualPeriod)
    {
        var mother = await _db.Mothers
            .Include(m => m.Pregnancies)
            .FirstOrDefaultAsync(m => m.Id == motherId);

        if (mother is null) return null;

        // A mother should never have two open pregnancies at once.
        var hasOpenPregnancy = mother.Pregnancies.Any(p => !p.IsClosed);
        if (hasOpenPregnancy)
            throw new InvalidOperationException("This mother already has an active pregnancy on record.");

        var pregnancy = new Pregnancy
        {
            MotherId = mother.Id,
            LastMenstrualPeriod = lastMenstrualPeriod,
            ExpectedDeliveryDate = PregnancyDateCalculator.CalculateExpectedDeliveryDate(lastMenstrualPeriod)
        };
        _db.Pregnancies.Add(pregnancy);
        await _db.SaveChangesAsync();

        return new PregnancyStartedDto
        {
            PregnancyId = pregnancy.Id,
            ExpectedDeliveryDate = pregnancy.ExpectedDeliveryDate
        };
    }
}