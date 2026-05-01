using Jathagam.Application.UseCases.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Jathagam.Api.Controllers.Admin;

[Route("api/v1/admin/remedies")]
public class AdminRemediesController(AdminRemediesHandler handler) : AdminBaseController
{
    [HttpGet]
    public Task<IActionResult> GetAll([FromQuery] string? doshaName, CancellationToken ct) =>
        handler.GetAllAsync(doshaName, ct).ToActionResultAsync(this);

    [HttpPost]
    public Task<IActionResult> Create([FromBody] UpsertRemedyRequest req, CancellationToken ct) =>
        handler.CreateAsync(req, AdminUserId, ct).ToActionResultAsync(this);

    [HttpPut("{id:guid}")]
    public Task<IActionResult> Update(Guid id, [FromBody] UpsertRemedyRequest req, CancellationToken ct) =>
        handler.UpdateAsync(id, req, AdminUserId, ct).ToActionResultAsync(this);

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        handler.DeleteAsync(id, AdminUserId, ct).ToActionResultAsync(this);
}
