using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jathagam.Infrastructure.Pdf;

/// <summary>
/// Generates a structured Jathagam PDF using QuestPDF.
/// Tamil text rendering requires the Noto Sans Tamil font to be installed
/// on the host OS, or provided via the NotoSansTamilFontPath configuration key.
/// </summary>
public class JathagamPdfService : IPdfService
{
    // Tamil display names
    private static readonly Dictionary<string, string> GrahaTamil = new()
    {
        ["Sun"] = "சூரியன்", ["Moon"] = "சந்திரன்", ["Mars"] = "செவ்வாய்",
        ["Mercury"] = "புதன்", ["Jupiter"] = "குரு",  ["Venus"] = "சுக்கிரன்",
        ["Saturn"] = "சனி",  ["Rahu"] = "ராகு",      ["Ketu"] = "கேது",
    };

    private static readonly Dictionary<string, string> RasiTamil = new()
    {
        ["Mesha"]="மேஷம்",["Rishabha"]="ரிஷபம்",["Mithuna"]="மிதுனம்",
        ["Kataka"]="கடகம்",["Simha"]="சிம்மம்",["Kanya"]="கன்னி",
        ["Tula"]="துலாம்",["Vrishchika"]="விருச்சிகம்",["Dhanus"]="தனுசு",
        ["Makara"]="மகரம்",["Kumbha"]="கும்பம்",["Meena"]="மீனம்",
    };

    public Task<byte[]> GenerateJathagamPdfAsync(JathagamReportDto report, CancellationToken ct = default)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Arial));

                page.Header().Element(ComposeHeader(report));
                page.Content().Element(ComposeContent(report));
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Jathagam.app — ").FontSize(8).FontColor(Colors.Grey.Lighten1);
                    text.CurrentPageNumber().FontSize(8);
                    text.Span(" / ").FontSize(8);
                    text.TotalPages().FontSize(8);
                });
            });
        });

        var bytes = document.GeneratePdf();
        return Task.FromResult(bytes);
    }

    // ── Header ────────────────────────────────────────────────────────────────

    private static Action<IContainer> ComposeHeader(JathagamReportDto report) => container =>
    {
        container.BorderBottom(1).BorderColor(Colors.Orange.Medium).PaddingBottom(8).Row(row =>
        {
            row.RelativeItem().Column(col =>
            {
                col.Item().Text(report.BirthDetails.Name)
                    .FontSize(18).Bold().FontColor(Colors.Orange.Darken3);
                col.Item().Text(
                    $"{report.BirthDetails.DateOfBirth:d MMM yyyy}  |  " +
                    $"{(report.BirthDetails.IsUnknownTime ? "Time unknown" : report.BirthDetails.TimeOfBirth.ToString(@"hh\:mm"))}  |  " +
                    $"{report.BirthDetails.BirthplaceName}")
                    .FontSize(9).FontColor(Colors.Grey.Darken2);
                col.Item().Text(
                    $"Lagna: {report.Chart.Lagna.Rasi}  |  " +
                    $"Ayanamsa: {report.Chart.Ayanamsa} {report.Chart.AyanamsaValue:F4}°")
                    .FontSize(8).FontColor(Colors.Grey.Medium);
            });

            row.ConstantItem(80).AlignRight().AlignMiddle()
                .Text("ஜாதகம்").FontSize(22).Bold().FontColor(Colors.Orange.Medium);
        });
    };

    // ── Content ───────────────────────────────────────────────────────────────

    private static Action<IContainer> ComposeContent(JathagamReportDto report) => container =>
    {
        container.Column(col =>
        {
            col.Spacing(12);

            // Planetary positions table
            col.Item().Element(c => ComposePlanetsTable(c, report.Chart));

            // Panchangam
            col.Item().Element(c => ComposePanchangam(c, report.Chart));

            // Dasha
            col.Item().Element(c => ComposeDashaTable(c, report.Chart));

            // Yogas
            col.Item().Element(c => ComposeYogaDoshaSummary(c, report.Chart));

            // Predictions
            col.Item().Element(c => ComposePredictions(c, report.Predictions));
        });
    };

    // ── Planets table ─────────────────────────────────────────────────────────

    private static void ComposePlanetsTable(IContainer container, ChartCalculationResultDto chart)
    {
        container.Column(col =>
        {
            col.Item().Text("கிரக நிலைகள் / Planetary Positions")
                .FontSize(11).Bold().FontColor(Colors.Orange.Darken3);
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(2);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(1);
                    cols.RelativeColumn(1);
                });

                static IContainer HeaderCell(IContainer c) =>
                    c.Background(Colors.Orange.Lighten4).BorderBottom(1).BorderColor(Colors.Orange.Lighten2)
                     .PaddingVertical(3).PaddingHorizontal(4);

                table.Header(h =>
                {
                    foreach (var title in new[] { "கிரகம்", "இராசி", "பாவம்", "நக்ஷத்திரம்", "பாதம்", "திசை", "℞" })
                        h.Cell().Element(HeaderCell).Text(title).FontSize(8).Bold();
                });

                foreach (var planet in chart.PlanetaryPositions)
                {
                    static IContainer DataCell(IContainer c) =>
                        c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(2).PaddingHorizontal(4);

                    table.Cell().Element(DataCell).Text(GrahaTamil.GetValueOrDefault(planet.Graha.ToString(), planet.Graha.ToString())).FontSize(8);
                    table.Cell().Element(DataCell).Text(RasiTamil.GetValueOrDefault(planet.Rasi.ToString(), planet.Rasi.ToString())).FontSize(8);
                    table.Cell().Element(DataCell).Text(planet.House.ToString()).FontSize(8);
                    table.Cell().Element(DataCell).Text(planet.Nakshatra.ToString()).FontSize(8);
                    table.Cell().Element(DataCell).Text(planet.Pada.ToString()).FontSize(8);
                    table.Cell().Element(DataCell).Text($"{planet.DegreeInRasi:F1}°").FontSize(8);
                    table.Cell().Element(DataCell).Text(planet.IsRetrograde ? "℞" : "—").FontSize(8)
                        .FontColor(planet.IsRetrograde ? Colors.Red.Medium : Colors.Grey.Medium);
                }
            });
        });
    }

    // ── Panchangam ────────────────────────────────────────────────────────────

    private static void ComposePanchangam(IContainer container, ChartCalculationResultDto chart)
    {
        var p = chart.Panchangam;
        container.Column(col =>
        {
            col.Item().Text("பஞ்சாங்கம் / Panchangam")
                .FontSize(11).Bold().FontColor(Colors.Orange.Darken3);
            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(); cols.RelativeColumn();
                    cols.RelativeColumn(); cols.RelativeColumn();
                });
                static IContainer Cell(IContainer c) =>
                    c.Border(1).BorderColor(Colors.Grey.Lighten3).Padding(4);

                foreach (var (lbl, val) in new[]
                {
                    ("திதி", $"{p.Tithi}. {p.TithiName}"),
                    ("யோகம்", $"{p.Yoga}. {p.YogaName}"),
                    ("கரணம்", p.KaranaName),
                    ("நக்ஷத்திரம்", p.Nakshatra.ToString()),
                    ("வாரம்", p.VaraName),
                    ("சூரிய உதயம்", p.SunriseUtc.ToString("HH:mm") + " UTC"),
                })
                {
                    table.Cell().Element(Cell).Column(c =>
                    {
                        c.Item().Text(lbl).FontSize(7).FontColor(Colors.Grey.Medium);
                        c.Item().Text(val).FontSize(9).Bold();
                    });
                }
            });
        });
    }

    // ── Dasha table ───────────────────────────────────────────────────────────

    private static void ComposeDashaTable(IContainer container, ChartCalculationResultDto chart)
    {
        var now = DateOnly.FromDateTime(DateTime.Today);

        container.Column(col =>
        {
            col.Item().Text("தசை - புக்தி / Dasha - Bhukthi")
                .FontSize(11).Bold().FontColor(Colors.Orange.Darken3);

            col.Item().Table(table =>
            {
                table.ColumnsDefinition(cols =>
                {
                    cols.RelativeColumn(3); cols.RelativeColumn(3);
                    cols.RelativeColumn(2); cols.RelativeColumn(2);
                });

                static IContainer HeaderCell(IContainer c) =>
                    c.Background(Colors.Orange.Lighten4).BorderBottom(1).BorderColor(Colors.Orange.Lighten2)
                     .PaddingVertical(3).PaddingHorizontal(4);

                table.Header(h =>
                {
                    foreach (var t in new[] { "மஹா தசை", "அந்தர தசை", "தொடக்கம்", "முடிவு" })
                        h.Cell().Element(HeaderCell).Text(t).FontSize(8).Bold();
                });

                foreach (var maha in chart.MahaDashas)
                {
                    bool isCurrentMaha = maha.StartDate <= now && now <= maha.EndDate;

                    foreach (var antara in maha.Antaras)
                    {
                        bool isCurrent = antara.StartDate <= now && now <= antara.EndDate;

                        static IContainer DataCell(IContainer c) =>
                            c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(2).PaddingHorizontal(4);

                        var bg = isCurrent ? Colors.Orange.Lighten4 : Colors.White;

                        var mahaText = GrahaTamil.GetValueOrDefault(maha.Graha.ToString(), maha.Graha.ToString());
                        var antaraText = GrahaTamil.GetValueOrDefault(antara.Graha.ToString(), antara.Graha.ToString());

                        table.Cell().Background(bg).Element(DataCell).Text(t =>
                        {
                            var s = t.Span(mahaText).FontSize(8);
                            if (isCurrentMaha) s.Bold();
                        });
                        table.Cell().Background(bg).Element(DataCell).Text(t =>
                        {
                            var s = t.Span(antaraText).FontSize(8);
                            if (isCurrent) s.Bold();
                        });
                        table.Cell().Background(bg).Element(DataCell)
                            .Text(antara.StartDate.ToString("MMM yyyy")).FontSize(8);
                        table.Cell().Background(bg).Element(DataCell)
                            .Text(antara.EndDate.ToString("MMM yyyy")).FontSize(8);
                    }
                }
            });
        });
    }

    // ── Yoga / Dosha summary ─────────────────────────────────────────────────

    private static void ComposeYogaDoshaSummary(IContainer container, ChartCalculationResultDto chart)
    {
        var presentYogas = chart.Yogas.Where(y => y.IsPresent).ToList();
        var presentDoshas = chart.Doshas.Where(d => d.IsPresent).ToList();

        if (presentYogas.Count == 0 && presentDoshas.Count == 0) return;

        container.Column(col =>
        {
            col.Item().Text("யோகம் & தோஷம் / Yogas & Doshas")
                .FontSize(11).Bold().FontColor(Colors.Orange.Darken3);

            if (presentYogas.Count > 0)
            {
                col.Item().Background(Colors.Green.Lighten4).Border(1)
                    .BorderColor(Colors.Green.Lighten2).Padding(6)
                    .Text("யோகங்கள்: " + string.Join(", ", presentYogas.Select(y => y.Name)))
                    .FontSize(9).FontColor(Colors.Green.Darken3);
            }

            if (presentDoshas.Count > 0)
            {
                col.Item().Background(Colors.Red.Lighten4).Border(1)
                    .BorderColor(Colors.Red.Lighten2).Padding(6)
                    .Text("தோஷங்கள்: " + string.Join(", ", presentDoshas.Select(d => d.Name)))
                    .FontSize(9).FontColor(Colors.Red.Darken3);
            }
        });
    }

    // ── Predictions ───────────────────────────────────────────────────────────

    private static void ComposePredictions(IContainer container, PredictionResultDto p)
    {
        var sections = new (string label, string? text)[]
        {
            ("ஆளுமை / Personality", p.Personality),
            ("குடும்பம் / Family",   p.Family),
            ("திருமணம் / Marriage",  p.Marriage),
            ("தொழில் / Career",     p.Career),
            ("கல்வி / Education",    p.Education),
            ("செல்வம் / Wealth",    p.Wealth),
            ("ஆரோக்கியம் / Health", p.Health),
        };

        container.Column(col =>
        {
            col.Item().Text("கணிப்புகள் / Predictions")
                .FontSize(11).Bold().FontColor(Colors.Orange.Darken3);

            foreach (var (label, text) in sections.Where(s => !string.IsNullOrWhiteSpace(s.text)))
            {
                col.Item().BorderLeft(3).BorderColor(Colors.Orange.Medium).PaddingLeft(8).Column(inner =>
                {
                    inner.Item().Text(label).FontSize(9).Bold().FontColor(Colors.Orange.Darken2);
                    inner.Item().Text(text!).FontSize(8).FontColor(Colors.Grey.Darken2).LineHeight(1.4f);
                });
            }

            if (p.Remedies.Count > 0)
            {
                col.Item().BorderLeft(3).BorderColor(Colors.Blue.Medium).PaddingLeft(8).Column(inner =>
                {
                    inner.Item().Text("பரிகாரங்கள் / Remedies").FontSize(9).Bold().FontColor(Colors.Blue.Darken2);
                    foreach (var r in p.Remedies)
                        inner.Item().Text($"• {r}").FontSize(8).FontColor(Colors.Grey.Darken2).LineHeight(1.4f);
                });
            }
        });
    }
}
