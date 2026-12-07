using DeployTrack.Api.Auth;
using DeployTrack.Api.Dtos;
using DeployTrack.Api.Dtos.Deployments;
using DeployTrack.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DeployTrack.Api.Controllers;

// The route spans all three objects: project, environment and deployment. Every endpoint
// needs a logged in user. Role checks are on the actions; ownership checks are in the
// service, because they need the deployment from the database.
[ApiController]
[Authorize]
[Route("api/projects/{projectId:int}/environments/{environmentId:int}/deployments")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, ProblemJson)]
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
            await _deploymentService.GetAllAsync(projectId, environmentId, query, User.GetCurrentUser());
        return Ok(page);
    }

    [HttpGet("{id:int}")]
    [EndpointSummary("Get a deployment")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> GetById(int projectId, int environmentId, int id)
    {
        DeploymentResponse deployment =
            await _deploymentService.GetByIdAsync(projectId, environmentId, id, User.GetCurrentUser());
        return Ok(deployment);
    }

    [HttpPost]
    [EndpointSummary("Register a deployment; the status is set from the environment")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> Create(int projectId, int environmentId,
        DeploymentRequest request)
    {
        DeploymentResponse created =
            await _deploymentService.CreateAsync(projectId, environmentId, request, User.GetCurrentUser());
        return CreatedAtAction(nameof(GetById), new { projectId, environmentId, id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [EndpointSummary("Replace a deployment (author before it runs, or admin)")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> Update(int projectId, int environmentId, int id,
        DeploymentRequest request)
    {
        DeploymentResponse updated =
            await _deploymentService.UpdateAsync(projectId, environmentId, id, request, User.GetCurrentUser());
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [EndpointSummary("Delete a deployment (author before it runs, or admin)")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<IActionResult> Delete(int projectId, int environmentId, int id)
    {
        await _deploymentService.DeleteAsync(projectId, environmentId, id, User.GetCurrentUser());
        return NoContent();
    }

    [HttpPost("{id:int}/approve")]
    [Authorize(Roles = Roles.ManagerOrAdmin)]
    [EndpointSummary("Approve a deployment that waits for approval")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> Approve(int projectId, int environmentId, int id)
    {
        DeploymentResponse deployment =
            await _deploymentService.ApproveAsync(projectId, environmentId, id, User.GetCurrentUser());
        return Ok(deployment);
    }

    [HttpPost("{id:int}/reject")]
    [Authorize(Roles = Roles.ManagerOrAdmin)]
    [EndpointSummary("Reject a deployment that waits for approval")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> Reject(int projectId, int environmentId, int id)
    {
        DeploymentResponse deployment =
            await _deploymentService.RejectAsync(projectId, environmentId, id, User.GetCurrentUser());
        return Ok(deployment);
    }

    [HttpPost("{id:int}/cancel")]
    [Authorize(Roles = Roles.ManagerOrAdmin)]
    [EndpointSummary("Cancel a deployment that has not started")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> Cancel(int projectId, int environmentId, int id)
    {
        DeploymentResponse deployment =
            await _deploymentService.CancelAsync(projectId, environmentId, id, User.GetCurrentUser());
        return Ok(deployment);
    }

    [HttpPost("{id:int}/complete")]
    [EndpointSummary("Report the result of an approved deployment (author or admin)")]
    [ProducesResponseType<DeploymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, ProblemJson)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity, ProblemJson)]
    public async Task<ActionResult<DeploymentResponse>> Complete(int projectId, int environmentId, int id,
        CompleteDeploymentRequest request)
    {
        DeploymentResponse deployment = await _deploymentService.CompleteAsync(projectId, environmentId, id,
            request, User.GetCurrentUser());
        return Ok(deployment);
    }
}
