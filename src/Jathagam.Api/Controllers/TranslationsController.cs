using Jathagam.Application.Common;
using Jathagam.Application.UseCases.Translations;
using Microsoft.AspNetCore.Mvc;

namespace Jathagam.Api.Controllers;

[ApiController]
[Route("api/v1/translations")]
public class TranslationsController(GetTranslationsHandler handler) : ControllerBase
{
    [HttpGet]
    [ResponseCache(Duration = 300)]
    [ProducesResponseType(typeof(ApiResponse<Dictionary<string, string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(
        [FromQuery] string lang = "ta",
        CancellationToken ct = default)
    {
        var result = await handler.HandleAsync(lang, ct);
        return Ok(result);
    }
}
