using DeployTrack.Api.Auth;
using DeployTrack.Api.Dtos;
using DeployTrack.Api.Dtos.Environments;
using DeployTrack.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeployTrack.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/projects/{projectId:int}/environments")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
public class EnvironmentsController : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    private readonly EnvironmentService _environmentService;

    public EnvironmentsController(EnvironmentService environmentService)
    {
        _environmentService = environmentService;
    }

    [HttpGet]
    [EndpointSummary("List environments of a project")]
    [ProducesResponseType<PagedResponse<EnvironmentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<ActionResult<PagedResponse<EnvironmentResponse>>> GetAll(int projectId,
        [FromQuery] EnvironmentQuery query)
    {
        PagedResponse<EnvironmentResponse> page = await _environmentService.GetAllAsync(projectId, query);
        return Ok(page);
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get an environment")]
    [ProducesResponseType<EnvironmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<ActionResult<EnvironmentResponse>> GetById(int projectId, int id)
    {
        EnvironmentResponse environment = await _environmentService.GetByIdAsync(projectId, id);
        return Ok(environment);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [EndpointSummary("Create an environment")]
    [ProducesResponseType<EnvironmentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<EnvironmentResponse>> Create(int projectId, EnvironmentRequest request)
    {
        EnvironmentResponse created = await _environmentService.CreateAsync(projectId, request);
        return CreatedAtAction(nameof(GetById), new { projectId, id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [EndpointSummary("Replace an environment")]
    [ProducesResponseType<EnvironmentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<EnvironmentResponse>> Update(int projectId, int id, EnvironmentRequest request)
    {
        EnvironmentResponse updated = await _environmentService.UpdateAsync(projectId, id, request);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [EndpointSummary("Delete an environment")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<IActionResult> Delete(int projectId, int id)
    {
        await _environmentService.DeleteAsync(projectId, id);
        return NoContent();
    }
}
