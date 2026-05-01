using Jathagam.Application.UseCases.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Jathagam.Api.Controllers.Admin;

[Route("api/v1/admin")]
public class AdminDashboardController(AdminDashboardHandler handler) : AdminBaseController
{
    [HttpGet("dashboard")]
    public Task<IActionResult> GetStats(CancellationToken ct) =>
        handler.GetStatsAsync(ct).ToActionResultAsync(this);

    [HttpGet("audit-logs")]
    public Task<IActionResult> GetAuditLogs(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default) =>
        handler.GetAuditLogsAsync(page, pageSize, ct).ToActionResultAsync(this);
}
