using DeployTrack.Api.Data;
using DeployTrack.Api.Dtos;
using DeployTrack.Api.Dtos.Deployments;
using DeployTrack.Api.Errors;
using DeployTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeployTrack.Api.Services;

public class DeploymentService
{
    private readonly AppDbContext _db;

    public DeploymentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResponse<DeploymentResponse>> GetAllAsync(int projectId, int environmentId,
        DeploymentQuery query)
    {
        await FindEnvironmentAsync(projectId, environmentId);

        IQueryable<Deployment> deployments = _db.Deployments.Where(d => d.EnvironmentId == environmentId);
        string filterQuery = "";

        if (query.Status != null)
        {
            deployments = deployments.Where(d => d.Status == query.Status);
            filterQuery += $"status={query.Status}&";
        }

        if (query.From != null)
        {
            DateTime fromStart = query.From.Value.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            deployments = deployments.Where(d => d.DeployedAt >= fromStart);
            filterQuery += $"from={query.From.Value:yyyy-MM-dd}&";
        }

        if (query.To != null)
        {
            // Everything before the start of the next day, so the "to" day itself is included.
            DateTime nextDayStart = query.To.Value.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            deployments = deployments.Where(d => d.DeployedAt < nextDayStart);
            filterQuery += $"to={query.To.Value:yyyy-MM-dd}&";
        }

        int totalCount = await deployments.CountAsync();

        // Newest first, because the latest deployments are the ones people look for.
        List<Deployment> pageItems = await deployments
            .OrderByDescending(d => d.DeployedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        List<DeploymentResponse> items = pageItems
            .Select(deployment => ToResponse(deployment, projectId))
            .ToList();

        return PagedResponse<DeploymentResponse>.Create(items, query.Page, query.PageSize, totalCount,
            $"/api/projects/{projectId}/environments/{environmentId}/deployments", filterQuery);
    }

    public async Task<DeploymentResponse> GetByIdAsync(int projectId, int environmentId, int id)
    {
        Deployment deployment = await FindDeploymentAsync(projectId, environmentId, id);
        return ToResponse(deployment, projectId);
    }

    public async Task<DeploymentResponse> CreateAsync(int projectId, int environmentId, DeploymentRequest request)
    {
        ProjectEnvironment environment = await FindEnvironmentAsync(projectId, environmentId);

        // Without an explicit status, a protected environment starts the deployment as
        // waiting for approval, and any other environment approves it straight away.
        DeploymentStatus status;
        if (request.Status != null)
        {
            status = request.Status.Value;
        }
        else if (environment.RequiresApproval)
        {
            status = DeploymentStatus.PendingApproval;
        }
        else
        {
            status = DeploymentStatus.Approved;
        }

        var deployment = new Deployment
        {
            EnvironmentId = environmentId,
            Version = request.Version,
            CommitSha = request.CommitSha.ToLower(),
            Status = status,
            ReleaseNotes = request.ReleaseNotes,
            DeployedAt = DateTime.UtcNow
        };

        _db.Deployments.Add(deployment);
        await _db.SaveChangesAsync();

        return ToResponse(deployment, projectId);
    }

    public async Task<DeploymentResponse> UpdateAsync(int projectId, int environmentId, int id,
        DeploymentRequest request)
    {
        Deployment deployment = await FindDeploymentAsync(projectId, environmentId, id);

        deployment.Version = request.Version;
        deployment.CommitSha = request.CommitSha.ToLower();
        deployment.ReleaseNotes = request.ReleaseNotes;

        if (request.Status != null)
        {
            deployment.Status = request.Status.Value;
        }

        await _db.SaveChangesAsync();

        return ToResponse(deployment, projectId);
    }

    public async Task DeleteAsync(int projectId, int environmentId, int id)
    {
        Deployment deployment = await FindDeploymentAsync(projectId, environmentId, id);

        _db.Deployments.Remove(deployment);
        await _db.SaveChangesAsync();
    }

    // Checks the whole chain: the project must exist and the environment must belong to it.
    private async Task<ProjectEnvironment> FindEnvironmentAsync(int projectId, int environmentId)
    {
        bool projectExists = await _db.Projects.AnyAsync(p => p.Id == projectId);
        if (!projectExists)
        {
            throw new NotFoundException($"Project {projectId} was not found.");
        }

        ProjectEnvironment? environment = await _db.Environments
            .FirstOrDefaultAsync(e => e.Id == environmentId && e.ProjectId == projectId);

        if (environment == null)
        {
            throw new NotFoundException($"Environment {environmentId} was not found in project {projectId}.");
        }

        return environment;
    }

    private async Task<Deployment> FindDeploymentAsync(int projectId, int environmentId, int id)
    {
        await FindEnvironmentAsync(projectId, environmentId);

        Deployment? deployment = await _db.Deployments
            .FirstOrDefaultAsync(d => d.Id == id && d.EnvironmentId == environmentId);

        if (deployment == null)
        {
            throw new NotFoundException($"Deployment {id} was not found in environment {environmentId}.");
        }

        return deployment;
    }

    private static DeploymentResponse ToResponse(Deployment deployment, int projectId)
    {
        string project = $"/api/projects/{projectId}";
        string environment = $"{project}/environments/{deployment.EnvironmentId}";
        string self = $"{environment}/deployments/{deployment.Id}";

        return new DeploymentResponse
        {
            Id = deployment.Id,
            ProjectId = projectId,
            EnvironmentId = deployment.EnvironmentId,
            Version = deployment.Version,
            CommitSha = deployment.CommitSha,
            Status = deployment.Status,
            ReleaseNotes = deployment.ReleaseNotes,
            DeployedAt = deployment.DeployedAt,
            CreatedByUserId = deployment.CreatedByUserId,
            Links = new List<LinkDto>
            {
                new("self", self, "GET"),
                new("environment", environment, "GET"),
                new("project", project, "GET"),
                new("update", self, "PUT"),
                new("delete", self, "DELETE")
            }
        };
    }
}
