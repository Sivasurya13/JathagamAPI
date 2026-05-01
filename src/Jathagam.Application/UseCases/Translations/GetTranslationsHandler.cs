using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Translations;
using Jathagam.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Translations;

public class GetTranslationsHandler(IApplicationDbContext db)
{
    public async Task<ApiResponse<Dictionary<string, string>>> HandleAsync(string language, CancellationToken ct)
    {
        var lang = language.ToLower() == "en" ? "en" : "ta";

        var labels = await db.TranslationLabels
            .Where(t => t.Language == lang)
            .ToDictionaryAsync(t => t.Key, t => t.Value, ct);

        return ApiResponse<Dictionary<string, string>>.Ok(labels);
    }
}
