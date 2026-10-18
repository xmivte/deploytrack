using DeployTrack.Api.Dtos;
using DeployTrack.Api.Dtos.Deployments;
using DeployTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeployTrack.Api.Controllers;

// The route spans all three objects: project, environment and deployment.
[ApiController]
[Route("api/projects/{projectId:int}/environments/{environmentId:int}/deployments")]
public class DeploymentsController : ControllerBase
{
    private const string ProblemJson = "application/problem+json";

    private readonly DeploymentService _deploymentService;

    public DeploymentsController(DeploymentService deploymentService)
    {
        _deploymentService = deploymentService;
    }

    [HttpGet]
    [EndpointSummary("List deployments of an environment")]
    [ProducesResponseType<PagedResponse<DeploymentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<ActionResult<PagedResponse<DeploymentResponse>>> GetAll(int projectId, int environmentId,
        [FromQuery] DeploymentQuery query)
    {
        PagedResponse<DeploymentResponse> page =
            await _deploymentService.GetAllAsync(projectId, environmentId, query);
        return Ok(page);
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a deployment")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> GetById(int projectId, int environmentId, int id)
    {
        DeploymentResponse deployment = await _deploymentService.GetByIdAsync(projectId, environmentId, id);
        return Ok(deployment);
    }

    [HttpPost]
    [EndpointSummary("Register a deployment")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> Create(int projectId, int environmentId,
        DeploymentRequest request)
    {
        DeploymentResponse created = await _deploymentService.CreateAsync(projectId, environmentId, request);
        return CreatedAtAction(nameof(GetById), new { projectId, environmentId, id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Replace a deployment")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> Update(int projectId, int environmentId, int id,
        DeploymentRequest request)
    {
        DeploymentResponse updated = await _deploymentService.UpdateAsync(projectId, environmentId, id, request);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete a deployment")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<IActionResult> Delete(int projectId, int environmentId, int id)
    {
        await _deploymentService.DeleteAsync(projectId, environmentId, id);
        return NoContent();
    }
}
