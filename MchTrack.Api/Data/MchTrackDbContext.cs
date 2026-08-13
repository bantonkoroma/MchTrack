using MchTrack.Api.Models;
using MchTrack.Api.Models.Views;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace MchTrack.Api.Data;

public class MchTrackDbContext : IdentityDbContext<ApplicationUser>
{
    private readonly IHttpContextAccessor? _httpContextAccessor;

    public MchTrackDbContext(DbContextOptions<MchTrackDbContext> options,
        IHttpContextAccessor? httpContextAccessor = null) : base(options)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public DbSet<Province> Provinces => Set<Province>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Chiefdom> Chiefdoms => Set<Chiefdom>();
    public DbSet<Village> Villages => Set<Village>();
    public DbSet<Facility> Facilities => Set<Facility>();

    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

    public DbSet<Mother> Mothers => Set<Mother>();
    public DbSet<Pregnancy> Pregnancies => Set<Pregnancy>();
    public DbSet<AncVisit> AncVisits => Set<AncVisit>();

    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<Child> Children => Set<Child>();
    public DbSet<VaccineSchedule> VaccineSchedules => Set<VaccineSchedule>();
    public DbSet<ImmunizationRecord> ImmunizationRecords => Set<ImmunizationRecord>();
    public DbSet<GrowthRecord> GrowthRecords => Set<GrowthRecord>();

    public DbSet<SmsLog> SmsLogs => Set<SmsLog>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<DueReminderView> DueReminders => Set<DueReminderView>();
    public DbSet<DefaulterView> Defaulters => Set<DefaulterView>();
    public DbSet<DashboardSummaryView> DashboardSummary => Set<DashboardSummaryView>();


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });

        builder.Entity<Mother>().HasIndex(m => m.PatientCode).IsUnique();
        builder.Entity<Mother>().HasQueryFilter(m => m.IsActive);
        builder.Entity<Pregnancy>().HasQueryFilter(p => p.Mother.IsActive);
        builder.Entity<AncVisit>().HasQueryFilter(a => a.Pregnancy.Mother.IsActive);
        builder.Entity<Appointment>().HasQueryFilter(ap => ap.Pregnancy.Mother.IsActive);
        builder.Entity<Notification>().HasQueryFilter(n => n.Mother.IsActive);
        builder.Entity<Child>().HasQueryFilter(c => c.Pregnancy.Mother.IsActive);
        builder.Entity<ImmunizationRecord>().HasQueryFilter(i => i.Child.Pregnancy.Mother.IsActive);
        builder.Entity<GrowthRecord>().HasQueryFilter(g => g.Child.Pregnancy.Mother.IsActive);
        builder.Entity<SmsLog>().HasQueryFilter(s => s.Mother.IsActive);

        builder.Entity<AncVisit>().Property(a => a.WeightKg).HasPrecision(5, 2);
        builder.Entity<AncVisit>().Property(a => a.HaemoglobinLevel).HasPrecision(4, 2);
        builder.Entity<GrowthRecord>().Property(g => g.WeightKg).HasPrecision(5, 2);
        builder.Entity<GrowthRecord>().Property(g => g.HeightCm).HasPrecision(5, 2);
        builder.Entity<GrowthRecord>().Property(g => g.MuacCm).HasPrecision(4, 2);

        builder.Entity<DueReminderView>().HasNoKey().ToView("v_due_reminders");
        builder.Entity<DefaulterView>().HasNoKey().ToView("v_defaulters");
        builder.Entity<DashboardSummaryView>().HasNoKey().ToView("v_dashboard_summary");
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var auditEntries = new List<AuditLog>();
        var userId = _httpContextAccessor?.HttpContext?.User?
            .FindFirstValue(ClaimTypes.NameIdentifier);

        foreach (var entry in ChangeTracker.Entries()
                     .Where(e => e.Entity is not AuditLog &&
                                 (e.State == EntityState.Added ||
                                  e.State == EntityState.Modified ||
                                  e.State == EntityState.Deleted)))
        {
            var action = entry.State switch
            {
                EntityState.Added => "Insert",
                EntityState.Modified => "Update",
                EntityState.Deleted => "Delete",
                _ => "Unknown"
            };

            Dictionary<string, object?>? before = null;
            Dictionary<string, object?>? after = null;

            if (entry.State is EntityState.Modified or EntityState.Deleted)
                before = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue);

            if (entry.State is EntityState.Added or EntityState.Modified)
                after = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue);

            var keyValue = entry.Properties
                .FirstOrDefault(p => p.Metadata.IsPrimaryKey())?.CurrentValue?.ToString() ?? "unknown";

            auditEntries.Add(new AuditLog
            {
                UserId = userId,
                TableName = entry.Entity.GetType().Name,
                RecordId = keyValue,
                Action = action,
                BeforeValues = before is null ? null : JsonSerializer.Serialize(before),
                AfterValues = after is null ? null : JsonSerializer.Serialize(after)
            });
        }

        var result = await base.SaveChangesAsync(cancellationToken);

        if (auditEntries.Count > 0)
        {
            AuditLogs.AddRange(auditEntries);
            await base.SaveChangesAsync(cancellationToken);
        }

        return result;
    }
}