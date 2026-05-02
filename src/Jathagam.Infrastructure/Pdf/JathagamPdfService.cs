using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Jathagam.Infrastructure.Pdf;

/// <summary>
/// Generates a structured Jathagam PDF using QuestPDF (A4, multi-section, print-ready).
/// Tamil uses Arial-compatible glyphs where available; full Tamil shaping may require a bundled font.
/// </summary>
public class JathagamPdfService : IPdfService
{
    private static readonly Dictionary<string, string> GrahaTamil = new()
    {
        ["Sun"] = "சூரியன்", ["Moon"] = "சந்திரன்", ["Mars"] = "செவ்வாய்",
        ["Mercury"] = "புதன்", ["Jupiter"] = "குரு", ["Venus"] = "சுக்கிரன்",
        ["Saturn"] = "சனி", ["Rahu"] = "ராகு", ["Ketu"] = "கேது",
    };

    private static readonly Dictionary<string, string> RasiTamil = new()
    {
        ["Mesha"] = "மேஷம்", ["Rishabha"] = "ரிஷபம்", ["Mithuna"] = "மிதுனம்",
        ["Kataka"] = "கடகம்", ["Simha"] = "சிம்மம்", ["Kanya"] = "கன்னி",
        ["Tula"] = "துலாம்", ["Vrishchika"] = "விருச்சிகம்", ["Dhanus"] = "தனுசு",
        ["Makara"] = "மகரம்", ["Kumbha"] = "கும்பம்", ["Meena"] = "மீனம்",
    };

    private static readonly Dictionary<string, string> NakshatraTamil = new()
    {
        ["Ashwini"] = "அஸ்வினி", ["Bharani"] = "பரணி", ["Krittika"] = "கார்த்திகை",
        ["Rohini"] = "ரோகிணி", ["Mrigashira"] = "மிருகசீரிஷம்", ["Ardra"] = "ஆர்த்ரா",
        ["Punarvasu"] = "புனர்வசு", ["Pushya"] = "பூசம்", ["Ashlesha"] = "ஆயில்யம்",
        ["Magha"] = "மகம்", ["PurvaPhalguni"] = "பூரம்", ["UttaraPhalguni"] = "உத்திரம்",
        ["Hasta"] = "ஹஸ்தம்", ["Chitra"] = "சித்திரை", ["Swati"] = "சுவாதி",
        ["Vishakha"] = "விசாகம்", ["Anuradha"] = "அனுஷம்", ["Jyeshtha"] = "கேட்டை",
        ["Mula"] = "மூலம்", ["PurvaAshadha"] = "பூராடம்", ["UttaraAshadha"] = "உத்திராடம்",
        ["Shravana"] = "திருவோணம்", ["Dhanishtha"] = "அவிட்டம்", ["Shatabhisha"] = "சதயம்",
        ["PurvaBhadrapada"] = "பூரட்டாதி", ["UttaraBhadrapada"] = "உத்திரட்டாதி", ["Revati"] = "ரேவதி",
    };

    private static readonly Color HeaderOrange = Colors.Orange.Darken3;
    private static readonly Color BandBg = Colors.Orange.Lighten4;
    private static readonly Color BorderLight = Colors.Grey.Lighten2;

    public Task<byte[]> GenerateJathagamPdfAsync(JathagamReportDto report, CancellationToken ct = default)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.MarginHorizontal(36);
                page.MarginVertical(32);
                page.DefaultTextStyle(x => x.FontSize(9).FontFamily(Fonts.Arial));

                page.Header().Element(ComposeHeader(report));
                page.Content().Element(ComposeContent(report));
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Jathagam — ").FontSize(8).FontColor(Colors.Grey.Medium);
                    text.CurrentPageNumber().FontSize(8);
                    text.Span(" / ").FontSize(8);
                    text.TotalPages().FontSize(8);
                });
            });
        });

        return Task.FromResult(document.GeneratePdf());
    }

    private static Action<IContainer> ComposeHeader(JathagamReportDto report) => container =>
    {
        var jn = report.Chart.JanmaNakshatra;
        var lagnaNav = RasiTamil.GetValueOrDefault(report.Chart.Lagna.NavamsaRasi.ToString(), report.Chart.Lagna.NavamsaRasi.ToString());

        container.Background(BandBg).BorderBottom(2).BorderColor(Colors.Orange.Medium)
            .Padding(12).Column(col =>
            {
                col.Item().Row(row =>
                {
                    row.RelativeItem().Column(inner =>
                    {
                        inner.Item().Text(report.BirthDetails.Name)
                            .FontSize(20).Bold().FontColor(HeaderOrange);
                        inner.Item().Text(
                                $"{report.BirthDetails.DateOfBirth:d MMMM yyyy}  ·  " +
                                $"{(report.BirthDetails.IsUnknownTime ? "Time unknown" : report.BirthDetails.TimeOfBirth.ToString(@"hh\:mm"))}  ·  " +
                                $"{report.BirthDetails.BirthplaceName}")
                            .FontSize(9).FontColor(Colors.Grey.Darken2);
                        inner.Item().Text(
                                $"Lagna: {RasiTamil.GetValueOrDefault(report.Chart.Lagna.Rasi.ToString(), report.Chart.Lagna.Rasi.ToString())} " +
                                $"({report.Chart.Lagna.Rasi})  ·  Lagna lord: {report.Chart.Lagna.Lord}  ·  " +
                                $"Navamsa lagna: {lagnaNav}")
                            .FontSize(8).FontColor(Colors.Grey.Darken2);
                        inner.Item().Text(
                                $"Ayanamsa: {report.Chart.Ayanamsa} {report.Chart.AyanamsaValue:F4}°  ·  Julian day: {report.Chart.JulianDay:F4}")
                            .FontSize(8).FontColor(Colors.Grey.Medium);
                    });
                    row.ConstantItem(72).AlignRight().AlignTop()
                        .Text("ஜாதகம்").FontSize(18).Bold().FontColor(Colors.Orange.Medium);
                });

                col.Item().PaddingTop(8).Background(Colors.White).Border(1).BorderColor(BorderLight).Padding(8)
                    .Column(box =>
                    {
                        box.Item().Text("Janma Nakshatra / ஜன்ம நட்சத்திரம்").FontSize(8).FontColor(Colors.Grey.Medium);
                        box.Item().Text(
                                $"{jn.NakshatraTamil} ({jn.NakshatraEnglish})  ·  {jn.PadaTamilLabel}  ·  " +
                                $"Lord: {GrahaTamil.GetValueOrDefault(jn.NakshatraLord, jn.NakshatraLord)}  ·  " +
                                $"Moon λ: {jn.MoonLongitude:F4}°")
                            .FontSize(10).Bold().FontColor(HeaderOrange);
                    });
            });
    };

    private static Action<IContainer> ComposeContent(JathagamReportDto report) => container =>
    {
        container.Column(col =>
        {
            col.Spacing(16);

            col.Item().Element(c => ComposeSectionTitle(c, "Rasi chart / இராசி கட்டம்"));
            col.Item().Element(c => ComposeSouthStyleChartGrid(c, report.Chart.ChartData.SouthIndianCells));

            col.Item().Element(c => ComposeSectionTitle(c, "Navamsa (D9) / நவாம்ச கட்டம்"));
            col.Item().Element(c => ComposeSouthStyleChartGrid(c, report.Chart.ChartData.NavamsaSouthIndianCells));

            col.Item().Element(c => ComposeSectionTitle(c, "House positions / பாவ நிலைகள்"));
            col.Item().Element(c => ComposeHousesTable(c, report.Chart));

            col.Item().Element(c => ComposeSectionTitle(c, "Planetary positions / கிரக நிலைகள்"));
            col.Item().Element(c => ComposePlanetsTable(c, report.Chart));

            col.Item().Element(c => ComposeSectionTitle(c, "Panchangam / பஞ்சாங்கம்"));
            col.Item().Element(c => ComposePanchangam(c, report.Chart));

            col.Item().Element(c => ComposeSectionTitle(c, "Dasha–Bhukti / தசை–புக்தி"));
            col.Item().Element(c => ComposeDashaTable(c, report.Chart));

            col.Item().Element(c => ComposeYogaDoshaSummary(c, report.Chart));

            col.Item().Element(c => ComposeSectionTitle(c, "Predictions / கணிப்புகள்"));
            col.Item().Element(c => ComposePredictions(c, report.Predictions));
        });
    };

    private static void ComposeSectionTitle(IContainer container, string title)
    {
        container.BorderLeft(4).BorderColor(Colors.Orange.Medium).PaddingLeft(10)
            .Text(title).FontSize(12).Bold().FontColor(HeaderOrange);
    }

    /// <summary>South Indian 4×4 grid; centre block is wider (ratio 1 : 2 : 1).</summary>
    private static void ComposeSouthStyleChartGrid(IContainer container, IReadOnlyList<ChartCellDto> cells)
    {
        var map = cells.ToDictionary(c => c.Position);
        container.Border(1).BorderColor(BorderLight).Column(grid =>
        {
            grid.Spacing(0);
            grid.Item().Row(r => ChartRowFourCells(r, map, 0, 1, 2, 3));
            grid.Item().Row(r => ChartRowWithCentre(r, map, leftPos: 4, rightPos: 7));
            grid.Item().Row(r => ChartRowWithCentre(r, map, leftPos: 8, rightPos: 11));
            grid.Item().Row(r => ChartRowFourCells(r, map, 12, 13, 14, 15));
        });
    }

    private static void ChartRowFourCells(RowDescriptor row, Dictionary<int, ChartCellDto> map, int a, int b, int c, int d)
    {
        foreach (var pos in new[] { a, b, c, d })
            row.RelativeItem().Element(CellBorder).Element(x => ComposeChartCellBox(x, map.GetValueOrDefault(pos)));
    }

    private static void ChartRowWithCentre(RowDescriptor row, Dictionary<int, ChartCellDto> map, int leftPos, int rightPos)
    {
        row.RelativeItem().Element(CellBorder).Element(x => ComposeChartCellBox(x, map.GetValueOrDefault(leftPos)));
        row.RelativeItem(2).Element(CellBorder).Element(ComposeCentreOm);
        row.RelativeItem().Element(CellBorder).Element(x => ComposeChartCellBox(x, map.GetValueOrDefault(rightPos)));
    }

    private static IContainer CellBorder(IContainer c) =>
        c.Border(1).BorderColor(BorderLight).Background(Colors.White).MinHeight(72);

    private static void ComposeCentreOm(IContainer container)
    {
        container.Background(Colors.Grey.Lighten4).AlignCenter().AlignMiddle()
            .Text("ௐ").FontSize(20).FontColor(Colors.Grey.Medium);
    }

    private static void ComposeChartCellBox(IContainer container, ChartCellDto? cell)
    {
        if (cell is null)
        {
            container.AlignCenter().AlignMiddle().Text("—").FontColor(Colors.Grey.Lighten1);
            return;
        }

        container.Padding(6).Column(col =>
        {
            var rasi = RasiTamil.GetValueOrDefault(cell.Rasi.ToString(), cell.Rasi.ToString());
            var rasiLine = cell.IsLagna ? $"{rasi}  ▲" : rasi;
            col.Item().Text(rasiLine).FontSize(8).Bold()
                .FontColor(cell.IsLagna ? Colors.Orange.Darken3 : Colors.Black);

            foreach (var g in cell.Grahas)
            {
                var gt = GrahaTamil.GetValueOrDefault(g, g);
                col.Item().Text(gt).FontSize(7).FontColor(Colors.Grey.Darken3);
            }
        });
    }

    private static void ComposeHousesTable(IContainer container, ChartCalculationResultDto chart)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(1);
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
            });

            static IContainer H(IContainer c) =>
                c.Background(BandBg).BorderBottom(1).BorderColor(BorderLight).PaddingVertical(4).PaddingHorizontal(6);

            table.Header(h =>
            {
                h.Cell().Element(H).Text("House").FontSize(8).Bold();
                h.Cell().Element(H).Text("Rasi (TA)").FontSize(8).Bold();
                h.Cell().Element(H).Text("Cusp λ").FontSize(8).Bold();
            });

            foreach (var hp in chart.HousePositions.OrderBy(h => h.HouseNumber))
            {
                static IContainer D(IContainer c) =>
                    c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(3).PaddingHorizontal(6);

                var rasiTa = RasiTamil.GetValueOrDefault(hp.Rasi.ToString(), hp.Rasi.ToString());
                table.Cell().Element(D).Text(hp.HouseNumber.ToString()).FontSize(8);
                table.Cell().Element(D).Text(rasiTa).FontSize(8);
                table.Cell().Element(D).Text($"{hp.CuspLongitude:F2}°").FontSize(8);
            }
        });
    }

    private static void ComposePlanetsTable(IContainer container, ChartCalculationResultDto chart)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
                cols.RelativeColumn(1);
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
                cols.RelativeColumn(1);
                cols.RelativeColumn(1);
            });

            static IContainer H(IContainer c) =>
                c.Background(BandBg).BorderBottom(1).BorderColor(BorderLight).PaddingVertical(4).PaddingHorizontal(4);

            string[] headers =
            [
                "Graha", "Rasi", "House", "Nakṣatra", "Patham", "Navamsa",
                "° in rasi", "℞"
            ];

            table.Header(h =>
            {
                foreach (var title in headers)
                    h.Cell().Element(H).Text(title).FontSize(7).Bold();
            });

            foreach (var planet in chart.PlanetaryPositions)
            {
                static IContainer D(IContainer c) =>
                    c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(2).PaddingHorizontal(4);

                var nakTa = string.IsNullOrWhiteSpace(planet.NakshatraTamil)
                    ? NakshatraTamil.GetValueOrDefault(planet.Nakshatra.ToString(), planet.Nakshatra.ToString())
                    : planet.NakshatraTamil;
                var navTa = RasiTamil.GetValueOrDefault(planet.NavamsaRasi.ToString(), planet.NavamsaRasi.ToString());

                table.Cell().Element(D).Text(GrahaTamil.GetValueOrDefault(planet.Graha.ToString(), planet.Graha.ToString())).FontSize(7);
                table.Cell().Element(D).Text(RasiTamil.GetValueOrDefault(planet.Rasi.ToString(), planet.Rasi.ToString())).FontSize(7);
                table.Cell().Element(D).Text(planet.House.ToString()).FontSize(7);
                table.Cell().Element(D).Text(nakTa).FontSize(7);
                table.Cell().Element(D).Text(planet.PadaTamilLabel).FontSize(7);
                table.Cell().Element(D).Text(navTa).FontSize(7);
                table.Cell().Element(D).Text($"{planet.DegreeInRasi:F2}°").FontSize(7);
                table.Cell().Element(D).Text(planet.IsRetrograde ? "℞" : "—")
                    .FontColor(planet.IsRetrograde ? Colors.Red.Medium : Colors.Grey.Medium).FontSize(7);
            }
        });
    }

    private static void ComposePanchangam(IContainer container, ChartCalculationResultDto chart)
    {
        var p = chart.Panchangam;
        var nakTa = NakshatraTamil.GetValueOrDefault(p.Nakshatra.ToString(), p.Nakshatra.ToString());

        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn();
                cols.RelativeColumn();
                cols.RelativeColumn();
            });

            static IContainer Cell(IContainer c) =>
                c.Border(1).BorderColor(BorderLight).Padding(6).Background(Colors.White);

            void Row(string label, string value)
            {
                table.Cell().Element(Cell).Column(c =>
                {
                    c.Item().Text(label).FontSize(7).FontColor(Colors.Grey.Medium);
                    c.Item().Text(value).FontSize(9).Bold();
                });
            }

            Row("Tithi / திதி", $"{p.Tithi}. {p.TithiName}");
            Row("Yoga / யோகம்", $"{p.Yoga}. {p.YogaName}");
            Row("Karana / கரணம்", p.KaranaName);
            Row("Nakṣatra / நக்ஷத்திரம்", nakTa);
            Row("Vara / வாரம்", p.VaraName);
            Row("Sunrise (UTC)", p.SunriseUtc.ToString("HH:mm"));
            Row("Sunset (UTC)", p.SunsetUtc.ToString("HH:mm"));
        });
    }

    private static void ComposeDashaTable(IContainer container, ChartCalculationResultDto chart)
    {
        var now = DateOnly.FromDateTime(DateTime.Today);

        container.Table(table =>
        {
            table.ColumnsDefinition(cols =>
            {
                cols.RelativeColumn(3);
                cols.RelativeColumn(3);
                cols.RelativeColumn(2);
                cols.RelativeColumn(2);
            });

            static IContainer H(IContainer c) =>
                c.Background(BandBg).BorderBottom(1).BorderColor(BorderLight).PaddingVertical(4).PaddingHorizontal(4);

            table.Header(h =>
            {
                foreach (var t in new[] { "Maha Daśa", "Antara", "Start", "End" })
                    h.Cell().Element(H).Text(t).FontSize(8).Bold();
            });

            foreach (var maha in chart.MahaDashas)
            {
                bool isCurrentMaha = maha.StartDate <= now && now <= maha.EndDate;

                foreach (var antara in maha.Antaras)
                {
                    bool isCurrent = antara.StartDate <= now && now <= antara.EndDate;

                    static IContainer D(IContainer c) =>
                        c.BorderBottom(1).BorderColor(Colors.Grey.Lighten3).PaddingVertical(2).PaddingHorizontal(4);

                    var bg = isCurrent ? Colors.Orange.Lighten4 : Colors.White;
                    var mahaText = GrahaTamil.GetValueOrDefault(maha.Graha.ToString(), maha.Graha.ToString());
                    var antaraText = GrahaTamil.GetValueOrDefault(antara.Graha.ToString(), antara.Graha.ToString());

                    table.Cell().Background(bg).Element(D).Text(t =>
                    {
                        var s = t.Span(mahaText).FontSize(7);
                        if (isCurrentMaha) s.Bold();
                    });
                    table.Cell().Background(bg).Element(D).Text(t =>
                    {
                        var s = t.Span(antaraText).FontSize(7);
                        if (isCurrent) s.Bold();
                    });
                    table.Cell().Background(bg).Element(D).Text(antara.StartDate.ToString("MMM yyyy")).FontSize(7);
                    table.Cell().Background(bg).Element(D).Text(antara.EndDate.ToString("MMM yyyy")).FontSize(7);
                }
            }
        });
    }

    private static void ComposeYogaDoshaSummary(IContainer container, ChartCalculationResultDto chart)
    {
        var presentYogas = chart.Yogas.Where(y => y.IsPresent).ToList();
        var presentDoshas = chart.Doshas.Where(d => d.IsPresent).ToList();

        if (presentYogas.Count == 0 && presentDoshas.Count == 0)
            return;

        container.Column(col =>
        {
            col.Item().Element(c => ComposeSectionTitle(c, "Yogas & Doshas / யோகம் & தோஷம்"));

            if (presentYogas.Count > 0)
            {
                col.Item().Background(Colors.Green.Lighten4).Border(1)
                    .BorderColor(Colors.Green.Lighten2).Padding(8)
                    .Text("Yogas: " + string.Join(", ", presentYogas.Select(y => y.Name)))
                    .FontSize(9).FontColor(Colors.Green.Darken3);
            }

            if (presentDoshas.Count > 0)
            {
                col.Item().Background(Colors.Red.Lighten4).Border(1)
                    .BorderColor(Colors.Red.Lighten2).Padding(8)
                    .Text("Doshas: " + string.Join(", ", presentDoshas.Select(d => d.Name)))
                    .FontSize(9).FontColor(Colors.Red.Darken3);
            }
        });
    }

    private static void ComposePredictions(IContainer container, PredictionResultDto p)
    {
        var sections = new (string label, string? text)[]
        {
            ("Personality / ஆளுமை", p.Personality),
            ("Family / குடும்பம்", p.Family),
            ("Marriage / திருமணம்", p.Marriage),
            ("Career / தொழில்", p.Career),
            ("Education / கல்வி", p.Education),
            ("Wealth / செல்வம்", p.Wealth),
            ("Health / ஆரோக்கியம்", p.Health),
            ("Spirituality", p.Spirituality),
        };

        container.Column(col =>
        {
            foreach (var (label, text) in sections.Where(s => !string.IsNullOrWhiteSpace(s.text)))
            {
                col.Item().PaddingBottom(10).BorderLeft(3).BorderColor(Colors.Orange.Medium).PaddingLeft(8)
                    .Column(inner =>
                    {
                        inner.Item().Text(label).FontSize(9).Bold().FontColor(HeaderOrange);
                        inner.Item().Text(text!).FontSize(8).FontColor(Colors.Grey.Darken3).LineHeight(1.35f);
                    });
            }

            if (p.Remedies.Count > 0)
            {
                col.Item().BorderLeft(3).BorderColor(Colors.Blue.Medium).PaddingLeft(8).Column(inner =>
                {
                    inner.Item().Text("Remedies / பரிகாரங்கள்").FontSize(9).Bold().FontColor(Colors.Blue.Darken2);
                    foreach (var r in p.Remedies)
                        inner.Item().Text($"• {r}").FontSize(8).FontColor(Colors.Grey.Darken3).LineHeight(1.35f);
                });
            }
        });
    }
}
