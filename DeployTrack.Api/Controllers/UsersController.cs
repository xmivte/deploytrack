using DeployTrack.Api.Auth;
using DeployTrack.Api.Dtos.Auth;
using DeployTrack.Api.Dtos.Users;
using DeployTrack.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeployTrack.Api.Controllers;

// Only admins can see the user list and hand out roles.
[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/users")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
public class UsersController : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    private readonly UserService _userService;

    public UsersController(UserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    [EndpointSummary("List users")]
    [ProducesResponseType<List<UserResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UserResponse>>> GetAll()
    {
        List<UserResponse> users = await _userService.GetAllAsync();
        return Ok(users);
    }

    [HttpPut("{id:int}/role")]
    [EndpointSummary("Change the role of a user")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<UserResponse>> ChangeRole(int id, ChangeRoleRequest request)
    {
        UserResponse user = await _userService.ChangeRoleAsync(id, request.Role!.Value, User.GetCurrentUser());
        return Ok(user);
    }
}
