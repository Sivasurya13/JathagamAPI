using FluentValidation;
using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Auth;
using Jathagam.Application.UseCases.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Jathagam.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(
    RegisterHandler registerHandler,
    LoginHandler loginHandler,
    RefreshTokenHandler refreshTokenHandler,
    IValidator<RegisterRequestDto> registerValidator,
    IValidator<LoginRequestDto> loginValidator) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequestDto request,
        CancellationToken ct)
    {
        var validation = await registerValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.Fail("VALIDATION_ERROR", "Validation failed.", errors));
        }

        var result = await registerHandler.HandleAsync(request, ct);

        if (!result.Success)
            return Conflict(result);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken ct)
    {
        var validation = await loginValidator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<object>.Fail("VALIDATION_ERROR", "Validation failed.", errors));
        }

        var result = await loginHandler.HandleAsync(request, ct);

        if (!result.Success)
            return Unauthorized(result);

        return Ok(result);
    }

    [HttpPost("refresh")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshRequestDto request,
        CancellationToken ct)
    {
        var result = await refreshTokenHandler.HandleAsync(request, ct);

        if (!result.Success)
            return Unauthorized(result);

        return Ok(result);
    }
}
