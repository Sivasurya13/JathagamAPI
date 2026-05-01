using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jathagam.Api.Controllers.Admin;

[ApiController]
[Authorize(Policy = "AdminOnly")]
[Route("api/v1/admin")]
public abstract class AdminBaseController : ControllerBase
{
    protected Guid? AdminUserId
    {
        get
        {
            var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("sub");
            return sub is not null && Guid.TryParse(sub, out var id) ? id : null;
        }
    }

    protected string? AdminIpAddress =>
        Request.Headers.TryGetValue("X-Forwarded-For", out var ip)
            ? ip.FirstOrDefault()
            : HttpContext.Connection.RemoteIpAddress?.ToString();
}
