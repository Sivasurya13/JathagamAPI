using Jathagam.Application.UseCases.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Jathagam.Api.Controllers.Admin;

[Route("api/v1/admin/seo-pages")]
public class AdminSeoController(AdminSeoHandler handler) : AdminBaseController
{
    [HttpGet]
    public Task<IActionResult> GetAll(CancellationToken ct) =>
        handler.GetAllAsync(ct).ToActionResultAsync(this);

    [HttpPut]
    public Task<IActionResult> Upsert([FromBody] UpsertSeoPageRequest req, CancellationToken ct) =>
        handler.UpsertAsync(req, AdminUserId, ct).ToActionResultAsync(this);

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        handler.DeleteAsync(id, AdminUserId, ct).ToActionResultAsync(this);
}
