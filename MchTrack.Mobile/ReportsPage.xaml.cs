using MchTrack.Mobile.Services;
using Microsoft.Maui.Graphics;

namespace MchTrack.Mobile;

public partial class ReportsPage : ContentPage
{
    private readonly ApiClient _apiClient;

    public ReportsPage(ApiClient apiClient)
    {
        InitializeComponent();
        _apiClient = apiClient;
        Loaded += OnPageLoaded;
    }

    private async void OnPageLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnPageLoaded;

        try
        {
            var summary = await _apiClient.GetReportsSummaryAsync();
            if (summary is null) return;

            NewMothersValueLabel.Text = summary.NewMothers.ToString();
            NewMothersChangeLabel.Text = FormatChange(summary.NewMothersChangePercent);
            NewMothersChangeLabel.TextColor = ChangeColor(summary.NewMothersChangePercent);

            AncVisitsValueLabel.Text = summary.AncVisits.ToString();
            AncVisitsChangeLabel.Text = FormatChange(summary.AncVisitsChangePercent);
            AncVisitsChangeLabel.TextColor = ChangeColor(summary.AncVisitsChangePercent);

            ImmunizationsValueLabel.Text = summary.Immunizations.ToString();
            ImmunizationsChangeLabel.Text = FormatChange(summary.ImmunizationsChangePercent);
            ImmunizationsChangeLabel.TextColor = ChangeColor(summary.ImmunizationsChangePercent);

            HighRiskValueLabel.Text = summary.HighRisk.ToString();
            HighRiskChangeLabel.Text = FormatChange(summary.HighRiskChangePercent);
            // For High Risk, a decrease is good (green), an increase is bad (red) — inverted from the others.
            HighRiskChangeLabel.TextColor = ChangeColor(-summary.HighRiskChangePercent);

            ChartView.Drawable = new AttendanceChartDrawable(summary.WeeklyAttendance);
            ChartView.Invalidate();

            ChartLabelsRow.Children.Clear();
            for (int i = 0; i < summary.WeeklyAttendance.Count; i++)
            {
                var label = new Label
                {
                    Text = summary.WeeklyAttendance[i].Label,
                    FontSize = 10,
                    TextColor = (Color)Application.Current!.Resources["TextMuted"],
                    HorizontalOptions = LayoutOptions.Center
                };
                ChartLabelsRow.Children.Add(label);
                Grid.SetColumn(label, i);
            }
        }
        catch (Exception ex)
        {
            StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
            StatusLabel.Text = $"Could not load reports: {ex.Message}";
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            ContentScrollView.IsVisible = true;
        }
    }

    private static string FormatChange(int percent) => percent >= 0 ? $"+{percent}%" : $"{percent}%";

    private static Color ChangeColor(int percent) =>
        percent >= 0 ? Color.FromArgb("#27AE60") : Color.FromArgb("#DC2626");

    private async void OnExportPdfClicked(object sender, EventArgs e)
    {
        await ExportAsync(_apiClient.DownloadDefaultersPdfAsync, $"defaulters_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");
    }

    private async void OnExportExcelClicked(object sender, EventArgs e)
    {
        await ExportAsync(_apiClient.DownloadDefaultersExcelAsync, $"defaulters_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
    }

    private async Task ExportAsync(Func<Task<byte[]?>> fetch, string fileName)
    {
        StatusLabel.Text = "Generating report...";
        PdfButton.IsEnabled = false;
        ExcelButton.IsEnabled = false;

        try
        {
            var bytes = await fetch();
            if (bytes is null)
            {
                StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
                StatusLabel.Text = "Could not generate the report.";
                return;
            }

            var path = Path.Combine(FileSystem.CacheDirectory, fileName);
            await File.WriteAllBytesAsync(path, bytes);

            StatusLabel.TextColor = (Color)Application.Current!.Resources["TextMuted"];
            StatusLabel.Text = $"Saved: {fileName}";

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Defaulter Report",
                File = new ShareFile(path)
            });
        }
        catch (Exception ex)
        {
            StatusLabel.TextColor = (Color)Application.Current!.Resources["DangerRed"];
            StatusLabel.Text = $"Export failed: {ex.Message}";
        }
        finally
        {
            PdfButton.IsEnabled = true;
            ExcelButton.IsEnabled = true;
        }
    }
}

public class AttendanceChartDrawable : IDrawable
{
    private readonly List<WeeklyAttendancePoint> _points;

    public AttendanceChartDrawable(List<WeeklyAttendancePoint> points) => _points = points;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (_points.Count == 0) return;

        var max = Math.Max(_points.Max(p => p.Count), 1);
        var padding = 10f;
        var width = dirtyRect.Width - (padding * 2);
        var height = dirtyRect.Height - (padding * 2);
        var stepX = _points.Count > 1 ? width / (_points.Count - 1) : 0;

        var points = new PointF[_points.Count];
        for (int i = 0; i < _points.Count; i++)
        {
            var x = padding + (stepX * i);
            var y = padding + height - (height * (_points[i].Count / (float)max));
            points[i] = new PointF(x, y);
        }

        // Filled area under the line
        var fillPath = new PathF();
        fillPath.MoveTo(points[0].X, dirtyRect.Height - padding);
        foreach (var p in points) fillPath.LineTo(p.X, p.Y);
        fillPath.LineTo(points[^1].X, dirtyRect.Height - padding);
        fillPath.Close();

        canvas.FillColor = Color.FromArgb("#1B5E2033"); // translucent primary green
        canvas.FillPath(fillPath);

        // Line
        canvas.StrokeColor = Color.FromArgb("#1B5E20");
        canvas.StrokeSize = 3;
        var linePath = new PathF();
        linePath.MoveTo(points[0].X, points[0].Y);
        for (int i = 1; i < points.Length; i++) linePath.LineTo(points[i].X, points[i].Y);
        canvas.DrawPath(linePath);

        // Dots
        canvas.FillColor = Color.FromArgb("#1B5E20");
        foreach (var p in points)
            canvas.FillCircle(p.X, p.Y, 4);
    }
}