using DeployTrack.Api.Auth;
using DeployTrack.Api.Dtos;
using DeployTrack.Api.Dtos.Projects;
using DeployTrack.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeployTrack.Api.Controllers;

// The controller only deals with HTTP: it reads the request, calls the service and picks
// the status code. Missing projects and name clashes are thrown as exceptions by the
// service and turned into 404 and 409 by ApiExceptionHandler. Everyone logged in can read;
// only an admin can create, change or delete projects.
[ApiController]
[Authorize]
[Route("api/projects")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
public class ProjectsController : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    private readonly ProjectService _projectService;

    public ProjectsController(ProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    [EndpointSummary("List projects")]
    [ProducesResponseType<PagedResponse<ProjectResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    public async Task<ActionResult<PagedResponse<ProjectResponse>>> GetAll([FromQuery] ProjectQuery query)
    {
        PagedResponse<ProjectResponse> page = await _projectService.GetAllAsync(query);
        return Ok(page);
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a project")]
    [ProducesResponseType<ProjectResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<ActionResult<ProjectResponse>> GetById(int id)
    {
        ProjectResponse project = await _projectService.GetByIdAsync(id);
        return Ok(project);
    }

    [HttpGet("{id:int}/overview")]
    [EndpointSummary("Project overview with the version running in each environment")]
    [ProducesResponseType<ProjectOverviewResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<ActionResult<ProjectOverviewResponse>> GetOverview(int id)
    {
        ProjectOverviewResponse overview = await _projectService.GetOverviewAsync(id);
        return Ok(overview);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [EndpointSummary("Create a project")]
    [ProducesResponseType<ProjectResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<ProjectResponse>> Create(ProjectRequest request)
    {
        ProjectResponse created = await _projectService.CreateAsync(request);

        // 201 with a Location header that points to GetById for the new project.
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [EndpointSummary("Replace a project")]
    [ProducesResponseType<ProjectResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<ProjectResponse>> Update(int id, ProjectRequest request)
    {
        ProjectResponse updated = await _projectService.UpdateAsync(id, request);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [EndpointSummary("Delete a project")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<IActionResult> Delete(int id)
    {
        await _projectService.DeleteAsync(id);
        return NoContent();
    }
}
