using DeployTrack.Api.Auth;
using DeployTrack.Api.Dtos.Auth;
using DeployTrack.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeployTrack.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [EndpointSummary("Register a new user with the Developer role")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<UserResponse>> Register(RegisterRequest request)
    {
        UserResponse user = await _authService.RegisterAsync(request);
        return CreatedAtAction(nameof(Me), null, user);
    }

    [HttpPost("login")]
    [EndpointSummary("Log in and receive an access token and a refresh token")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        AuthResponse tokens = await _authService.LoginAsync(request);
        return Ok(tokens);
    }

    [HttpPost("refresh")]
    [EndpointSummary("Exchange a refresh token for a new pair of tokens")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshTokenRequest request)
    {
        AuthResponse tokens = await _authService.RefreshAsync(request);
        return Ok(tokens);
    }

    [Authorize]
    [HttpPost("logout")]
    [EndpointSummary("Revoke the refresh token and the current access token")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<IActionResult> Logout(RefreshTokenRequest request)
    {
        // These values come from the access token that was sent with this request.
        int userId = User.GetCurrentUser().Id;
        string tokenId = User.FindFirst("jti")!.Value;
        long expiresAtUnix = long.Parse(User.FindFirst("exp")!.Value);
        DateTime expiresAt = DateTimeOffset.FromUnixTimeSeconds(expiresAtUnix).UtcDateTime;

        await _authService.LogoutAsync(userId, tokenId, expiresAt, request);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [EndpointSummary("Get the logged in user")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
    public async Task<ActionResult<UserResponse>> Me()
    {
        int userId = User.GetCurrentUser().Id;
        UserResponse user = await _authService.GetCurrentUserAsync(userId);
        return Ok(user);
    }
}
