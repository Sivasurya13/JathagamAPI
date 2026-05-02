using System.Security.Claims;
using FluentValidation;
using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.UseCases.Jathagam;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Jathagam.Api.Controllers;

[ApiController]
[Route("api/v1/jathagam")]
public class JathagamController(
    CalculateJathagamHandler calculateHandler,
    SaveJathagamHandler saveHandler,
    GetJathagamHandler getHandler,
    GeneratePdfHandler pdfHandler,
    IValidator<BirthInputDto> birthInputValidator) : ControllerBase
{
    [HttpPost("calculate")]
    [EnableRateLimiting("calculate")]
    [ProducesResponseType(typeof(ApiResponse<JathagamReportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status501NotImplemented)]
    public async Task<IActionResult> Calculate(
        [FromBody] BirthInputDto request,
        CancellationToken ct)
    {
        var validation = await birthInputValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.Fail("VALIDATION_ERROR", "Validation failed.", errors));
        }

        var result = await calculateHandler.HandleAsync(request, ct);
        return result.Success ? Ok(result) : StatusCode(502, result);
    }

    [HttpPost("save")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<SavedJathagamResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Save(
        [FromBody] SaveJathagamRequest request,
        CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var saveRequest = request with { UserId = userId };

        var result = await saveHandler.HandleAsync(saveRequest, ct);

        if (!result.Success)
            return NotFound(result);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<JathagamReportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var result = await getHandler.HandleByIdAsync(id, userId, ct);
        if (result.Success)
            return Ok(result);
        if (result.Error?.Code == "FORBIDDEN")
            return StatusCode(StatusCodes.Status403Forbidden, result);
        return NotFound(result);
    }

    [HttpGet("share/{token}")]
    [ProducesResponseType(typeof(ApiResponse<JathagamReportDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByShareToken(string token, CancellationToken ct)
    {
        var result = await getHandler.HandleByShareTokenAsync(token, ct);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet("{id:guid}/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPdf(
        Guid id,
        [FromQuery] string lang = "ta",
        CancellationToken ct = default)
    {
        var userId = GetCurrentUserId();
        var result = await pdfHandler.HandleAsync(id, userId, lang, ct);
        if (!result.Success || result.Data is null)
        {
            if (result.Error?.Code == "FORBIDDEN")
                return StatusCode(StatusCodes.Status403Forbidden, result);
            return NotFound(result);
        }

        return File(result.Data, "application/pdf", $"jathagam-{id:N}.pdf");
    }

    private Guid? GetCurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");
        return sub is not null && Guid.TryParse(sub, out var id) ? id : null;
    }
}
