using ClosedXML.Excel;
using MchTrack.Api.Data;
using MchTrack.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MchTrack.Api.Services;

public class ReportService : IReportService
{
    private readonly MchTrackDbContext _db;

    public ReportService(MchTrackDbContext db) => _db = db;

    public async Task<byte[]> GenerateDefaultersPdfAsync()
    {
        var defaulters = await _db.Defaulters
            .OrderByDescending(d => d.DaysOverdue)
            .ToListAsync();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Text("MCH-Track — Defaulter List")
                    .FontSize(16).SemiBold();

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(2); // name
                        columns.RelativeColumn(2); // village
                        columns.RelativeColumn(2); // phone
                        columns.RelativeColumn(1); // scheduled date
                        columns.RelativeColumn(1); // days overdue
                    });

                    table.Header(header =>
                    {
                        header.Cell().Text("Mother").SemiBold();
                        header.Cell().Text("Village").SemiBold();
                        header.Cell().Text("Phone").SemiBold();
                        header.Cell().Text("Missed Date").SemiBold();
                        header.Cell().Text("Days Overdue").SemiBold();
                    });

                    foreach (var d in defaulters)
                    {
                        table.Cell().Text(d.FullName);
                        table.Cell().Text(d.VillageName);
                        table.Cell().Text(d.PhoneNumber);
                        table.Cell().Text(d.ScheduledDate.ToString("d MMM yyyy"));
                        table.Cell().Text(d.DaysOverdue.ToString());
                    }
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Generated ").FontSize(8);
                    text.Span(DateTime.UtcNow.ToString("d MMM yyyy HH:mm 'UTC'")).FontSize(8);
                });
            });
        });

        return document.GeneratePdf();
    }

    public async Task<byte[]> GenerateDefaultersExcelAsync()
    {
        var defaulters = await _db.Defaulters
            .OrderByDescending(d => d.DaysOverdue)
            .ToListAsync();

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Defaulters");

        sheet.Cell(1, 1).Value = "Patient Code";
        sheet.Cell(1, 2).Value = "Mother";
        sheet.Cell(1, 3).Value = "Village";
        sheet.Cell(1, 4).Value = "Phone";
        sheet.Cell(1, 5).Value = "Missed Date";
        sheet.Cell(1, 6).Value = "Days Overdue";
        sheet.Range(1, 1, 1, 6).Style.Font.Bold = true;

        var row = 2;
        foreach (var d in defaulters)
        {
            sheet.Cell(row, 1).Value = d.PatientCode;
            sheet.Cell(row, 2).Value = d.FullName;
            sheet.Cell(row, 3).Value = d.VillageName;
            sheet.Cell(row, 4).Value = d.PhoneNumber;
            sheet.Cell(row, 5).Value = d.ScheduledDate.ToString("d MMM yyyy");
            sheet.Cell(row, 6).Value = d.DaysOverdue;
            row++;
        }

        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}