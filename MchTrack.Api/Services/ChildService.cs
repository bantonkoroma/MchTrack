using MchTrack.Api.Data;
using MchTrack.Api.Dtos;
using MchTrack.Api.Helpers;
using MchTrack.Api.Models;
using MchTrack.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MchTrack.Api.Services;

public class ChildService : IChildService
{
    private readonly MchTrackDbContext _db;

    public ChildService(MchTrackDbContext db) => _db = db;

    public async Task<ChildDto> RegisterAsync(RegisterChildRequest request, string? currentUserId)
    {
        var pregnancy = await _db.Pregnancies.FirstOrDefaultAsync(p => p.Id == request.PregnancyId)
    ?? throw new KeyNotFoundException("Pregnancy not found.");

        if (pregnancy.IsClosed)
            throw new InvalidOperationException("This pregnancy has already been closed. Start a new pregnancy to register another child.");

        using var transaction = await _db.Database.BeginTransactionAsync();

        // Action 1: register the child.
        var child = new Child
        {
            PregnancyId = pregnancy.Id,
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            CreatedBy = currentUserId
        };
        _db.Children.Add(child);

        // Action 2: close the pregnancy — delivery has happened.
        // Action 2: close the pregnancy — delivery has happened.
        pregnancy.IsClosed = request.CloseDelivery;
        pregnancy.DeliveryMode = request.DeliveryMode;
        pregnancy.DeliveryComplications = request.DeliveryComplications;
        pregnancy.PlaceOfDelivery = request.PlaceOfDelivery;

        // Action 3: generate the full immunization schedule from the national
        // vaccine list. due_date = date_of_birth + due_age_days, per the schedule.
        var vaccineSchedules = await _db.VaccineSchedules
            .OrderBy(v => v.DisplayOrder)
            .ToListAsync();

        await _db.SaveChangesAsync(); // need child.Id before creating immunization rows

        foreach (var vaccine in vaccineSchedules)
        {
            _db.ImmunizationRecords.Add(new ImmunizationRecord
            {
                ChildId = child.Id,
                VaccineScheduleId = vaccine.Id,
                DueDate = child.DateOfBirth.AddDays(vaccine.DueAgeDays),
                CreatedBy = currentUserId
            });
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return new ChildDto
        {
            Id = child.Id,
            FullName = child.FullName,
            DateOfBirth = child.DateOfBirth,
            Gender = child.Gender,
            ImmunizationDosesScheduled = vaccineSchedules.Count
        };
    }

    public async Task<GrowthRecordDto> RecordGrowthAsync(int childId, RecordGrowthRequest request, string? currentUserId)
    {
        var child = await _db.Children.FirstOrDefaultAsync(c => c.Id == childId)
            ?? throw new KeyNotFoundException($"Child {childId} not found.");

        var status = GrowthAssessor.AssessNutritionStatus(request.MuacCm);

        var record = new GrowthRecord
        {
            ChildId = child.Id,
            VisitDate = request.VisitDate,
            WeightKg = request.WeightKg,
            HeightCm = request.HeightCm,
            MuacCm = request.MuacCm,
            NutritionStatus = status,
            CreatedBy = currentUserId
        };
        _db.GrowthRecords.Add(record);
        await _db.SaveChangesAsync();

        return new GrowthRecordDto
        {
            Id = record.Id,
            VisitDate = record.VisitDate,
            WeightKg = record.WeightKg,
            NutritionStatus = record.NutritionStatus
        };
    }

    public async Task<bool> RecordImmunizationAsync(int immunizationRecordId, RecordImmunizationRequest request, string? currentUserId)
    {
        var record = await _db.ImmunizationRecords.FirstOrDefaultAsync(r => r.Id == immunizationRecordId);
        if (record is null) return false;

        record.DateGiven = request.DateGiven;
        record.Status = "Given";

        await _db.SaveChangesAsync();
        return true;
    }
}