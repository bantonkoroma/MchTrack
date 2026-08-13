using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MchTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddReportingViews : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
        CREATE VIEW v_due_reminders AS
        SELECT
            a.Id AS AppointmentId,
            m.Id AS MotherId,
            m.FullName,
            m.PhoneNumber,
            a.ScheduledDate,
            a.Reminder3DaySent,
            a.Reminder1DaySent,
            a.ReminderSameDaySent,
            DATEDIFF(DAY, CAST(GETUTCDATE() AS DATE), a.ScheduledDate) AS DaysUntilAppointment
        FROM Appointments a
        JOIN Pregnancies p ON p.Id = a.PregnancyId
        JOIN Mothers m ON m.Id = p.MotherId
        WHERE a.Status = 'Scheduled'
          AND m.IsActive = 1
          AND (a.Reminder3DaySent = 0 OR a.Reminder1DaySent = 0 OR a.ReminderSameDaySent = 0);
    ");

            migrationBuilder.Sql(@"
        CREATE VIEW v_defaulters AS
        SELECT
            a.Id AS AppointmentId,
            m.Id AS MotherId,
            m.PatientCode,
            m.FullName,
            m.PhoneNumber,
            v.Name AS VillageName,
            a.ScheduledDate,
            DATEDIFF(DAY, a.ScheduledDate, CAST(GETUTCDATE() AS DATE)) AS DaysOverdue,
            a.DefaulterFollowUpSent
        FROM Appointments a
        JOIN Pregnancies p ON p.Id = a.PregnancyId
        JOIN Mothers m ON m.Id = p.MotherId
        JOIN Villages v ON v.Id = m.VillageId
        WHERE a.Status = 'Missed'
          AND m.IsActive = 1;
    ");

            migrationBuilder.Sql(@"
        CREATE VIEW v_dashboard_summary AS
        SELECT
            (SELECT COUNT(*) FROM Mothers WHERE IsActive = 1) AS TotalMothers,
            (SELECT COUNT(*) FROM Pregnancies p JOIN Mothers m ON m.Id = p.MotherId
                WHERE p.IsClosed = 0 AND m.IsActive = 1) AS OpenPregnancies,
            (SELECT COUNT(*) FROM Pregnancies p JOIN Mothers m ON m.Id = p.MotherId
                WHERE p.IsClosed = 0 AND m.IsActive = 1 AND p.RiskLevel = 'High') AS HighRiskPregnancies,
            (SELECT COUNT(*) FROM Children c JOIN Pregnancies p ON p.Id = c.PregnancyId
                JOIN Mothers m ON m.Id = p.MotherId WHERE m.IsActive = 1) AS TotalChildren,
            (SELECT COUNT(*) FROM Appointments a JOIN Pregnancies p ON p.Id = a.PregnancyId
                JOIN Mothers m ON m.Id = p.MotherId
                WHERE a.Status = 'Missed' AND m.IsActive = 1) AS TotalDefaulters,
            (SELECT COUNT(*) FROM Appointments a JOIN Pregnancies p ON p.Id = a.PregnancyId
                JOIN Mothers m ON m.Id = p.MotherId
                WHERE a.Status = 'Scheduled' AND a.ScheduledDate = CAST(GETUTCDATE() AS DATE)
                AND m.IsActive = 1) AS AppointmentsToday;
    ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS v_due_reminders;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS v_defaulters;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS v_dashboard_summary;");
        }
    }
}
