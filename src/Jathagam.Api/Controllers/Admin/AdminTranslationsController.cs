using Jathagam.Application.Common;
using Jathagam.Application.UseCases.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Jathagam.Api.Controllers.Admin;

[Route("api/v1/admin/translations")]
public class AdminTranslationsController(AdminTranslationsHandler handler) : AdminBaseController
{
    [HttpGet]
    public Task<IActionResult> GetAll([FromQuery] string? language, CancellationToken ct) =>
        handler.GetAllAsync(language, ct).ToActionResultAsync(this);

    [HttpPut]
    public Task<IActionResult> Upsert([FromBody] UpsertTranslationRequest req, CancellationToken ct) =>
        handler.UpsertAsync(req, AdminUserId, ct).ToActionResultAsync(this);

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        handler.DeleteAsync(id, AdminUserId, ct).ToActionResultAsync(this);
}

// ── Extension helper ─────────────────────────────────────────────────────────

internal static class ApiResponseExtensions
{
    internal static async Task<IActionResult> ToActionResultAsync<T>(
        this Task<ApiResponse<T>> task, ControllerBase ctrl)
    {
        var result = await task;
        return result.Success ? ctrl.Ok(result) : ctrl.BadRequest(result);
    }
}
