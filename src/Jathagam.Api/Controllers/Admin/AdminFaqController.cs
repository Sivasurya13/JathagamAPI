using Jathagam.Application.UseCases.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Jathagam.Api.Controllers.Admin;

[Route("api/v1/admin/faq")]
public class AdminFaqController(AdminFaqHandler handler) : AdminBaseController
{
    [HttpGet]
    public Task<IActionResult> GetAll(CancellationToken ct) =>
        handler.GetAllAsync(ct).ToActionResultAsync(this);

    [HttpPost]
    public Task<IActionResult> Create([FromBody] UpsertFaqRequest req, CancellationToken ct) =>
        handler.CreateAsync(req, AdminUserId, ct).ToActionResultAsync(this);

    [HttpPut("{id:guid}")]
    public Task<IActionResult> Update(Guid id, [FromBody] UpsertFaqRequest req, CancellationToken ct) =>
        handler.UpdateAsync(id, req, AdminUserId, ct).ToActionResultAsync(this);

    [HttpDelete("{id:guid}")]
    public Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        handler.DeleteAsync(id, AdminUserId, ct).ToActionResultAsync(this);
}
