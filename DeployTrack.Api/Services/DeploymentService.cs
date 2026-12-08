using DeployTrack.Api.Auth;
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
        DeploymentQuery query, CurrentUser user)
    {
        await FindEnvironmentAsync(projectId, environmentId);

        IQueryable<Deployment> deployments = _db.Deployments
            .Include(d => d.CreatedByUser)
            .Where(d => d.EnvironmentId == environmentId);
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
            .Select(deployment => ToResponse(deployment, projectId, user))
            .ToList();

        return PagedResponse<DeploymentResponse>.Create(items, query.Page, query.PageSize, totalCount,
            $"/api/projects/{projectId}/environments/{environmentId}/deployments", filterQuery);
    }

    public async Task<DeploymentResponse> GetByIdAsync(int projectId, int environmentId, int id, CurrentUser user)
    {
        Deployment deployment = await FindDeploymentAsync(projectId, environmentId, id);
        return ToResponse(deployment, projectId, user);
    }

    public async Task<DeploymentResponse> CreateAsync(int projectId, int environmentId, DeploymentRequest request,
        CurrentUser user)
    {
        ProjectEnvironment environment = await FindEnvironmentAsync(projectId, environmentId);

        var deployment = new Deployment
        {
            EnvironmentId = environmentId,
            Version = request.Version,
            CommitSha = request.CommitSha.ToLower(),
            Status = StartingStatus(environment),
            ReleaseNotes = request.ReleaseNotes,
            DeployedAt = DateTime.UtcNow,
            CreatedByUserId = user.Id
        };

        _db.Deployments.Add(deployment);
        await _db.SaveChangesAsync();

        // Load the author so the response can include their email.
        await _db.Entry(deployment).Reference(d => d.CreatedByUser).LoadAsync();

        return ToResponse(deployment, projectId, user);
    }

    public async Task<DeploymentResponse> UpdateAsync(int projectId, int environmentId, int id,
        DeploymentRequest request, CurrentUser user)
    {
        Deployment deployment = await FindDeploymentAsync(projectId, environmentId, id);
        EnsureCanModify(deployment, user);

        deployment.Version = request.Version;
        deployment.CommitSha = request.CommitSha.ToLower();
        deployment.ReleaseNotes = request.ReleaseNotes;

        // A changed version or commit is a different release, so an earlier approval no
        // longer applies and the deployment goes back to its starting status. A deployment
        // that already ran (only an admin gets this far) keeps its result.
        if (IsNotStarted(deployment.Status))
        {
            deployment.Status = StartingStatus(deployment.Environment);
        }

        await _db.SaveChangesAsync();

        return ToResponse(deployment, projectId, user);
    }

    public async Task DeleteAsync(int projectId, int environmentId, int id, CurrentUser user)
    {
        Deployment deployment = await FindDeploymentAsync(projectId, environmentId, id);
        EnsureCanModify(deployment, user);

        _db.Deployments.Remove(deployment);
        await _db.SaveChangesAsync();
    }

    // The role check for approve, reject and cancel is done by [Authorize] on the controller,
    // so these only check that the deployment is in a state the action makes sense for.
    public Task<DeploymentResponse> ApproveAsync(int projectId, int environmentId, int id, CurrentUser user)
    {
        return ChangeStatusAsync(projectId, environmentId, id, user, DeploymentStatus.Approved,
            DeploymentStatus.PendingApproval);
    }

    public Task<DeploymentResponse> RejectAsync(int projectId, int environmentId, int id, CurrentUser user)
    {
        return ChangeStatusAsync(projectId, environmentId, id, user, DeploymentStatus.Rejected,
            DeploymentStatus.PendingApproval);
    }

    public Task<DeploymentResponse> CancelAsync(int projectId, int environmentId, int id, CurrentUser user)
    {
        return ChangeStatusAsync(projectId, environmentId, id, user, DeploymentStatus.Cancelled,
            DeploymentStatus.PendingApproval, DeploymentStatus.Approved);
    }

    // Reporting the result is up to whoever ran the deployment, so the author or an admin.
    public async Task<DeploymentResponse> CompleteAsync(int projectId, int environmentId, int id,
        CompleteDeploymentRequest request, CurrentUser user)
    {
        Deployment deployment = await FindDeploymentAsync(projectId, environmentId, id);

        if (!IsAuthorOrAdmin(deployment, user))
        {
            throw new ForbiddenException("Only the author of the deployment or an admin can report its result.");
        }

        DeploymentStatus newStatus = DeploymentStatus.Failed;
        if (request.Result == DeploymentResult.Succeeded)
        {
            newStatus = DeploymentStatus.Succeeded;
        }

        MoveToStatus(deployment, newStatus, DeploymentStatus.Approved, DeploymentStatus.InProgress);
        await _db.SaveChangesAsync();

        return ToResponse(deployment, projectId, user);
    }

    private async Task<DeploymentResponse> ChangeStatusAsync(int projectId, int environmentId, int id,
        CurrentUser user, DeploymentStatus newStatus, params DeploymentStatus[] allowedFrom)
    {
        Deployment deployment = await FindDeploymentAsync(projectId, environmentId, id);

        MoveToStatus(deployment, newStatus, allowedFrom);
        await _db.SaveChangesAsync();

        return ToResponse(deployment, projectId, user);
    }

    // The status may only move forward along the allowed paths. Anything else, such as
    // approving a deployment that already failed, is a clash with its current state: 409.
    private static void MoveToStatus(Deployment deployment, DeploymentStatus newStatus,
        params DeploymentStatus[] allowedFrom)
    {
        if (!allowedFrom.Contains(deployment.Status))
        {
            throw new ConflictException(
                $"A deployment with status {deployment.Status} cannot be changed to {newStatus}.");
        }

        deployment.Status = newStatus;
    }

    // Admins may change any deployment. Everyone else may change only their own, and only
    // while it has not started. The two cases give different codes: someone else's
    // deployment is 403, your own one that already ran is 409.
    private static void EnsureCanModify(Deployment deployment, CurrentUser user)
    {
        if (user.IsAdmin)
        {
            return;
        }

        if (deployment.CreatedByUserId != user.Id)
        {
            throw new ForbiddenException("You can only change deployments you registered.");
        }

        if (!IsNotStarted(deployment.Status))
        {
            throw new ConflictException(
                $"A deployment with status {deployment.Status} can no longer be changed.");
        }
    }

    private static bool IsAuthorOrAdmin(Deployment deployment, CurrentUser user)
    {
        return user.IsAdmin || deployment.CreatedByUserId == user.Id;
    }

    private static bool IsNotStarted(DeploymentStatus status)
    {
        return status == DeploymentStatus.PendingApproval || status == DeploymentStatus.Approved;
    }

    // A protected environment starts the deployment as waiting for approval, and any
    // other environment approves it straight away.
    private static DeploymentStatus StartingStatus(ProjectEnvironment environment)
    {
        if (environment.RequiresApproval)
        {
            return DeploymentStatus.PendingApproval;
        }

        return DeploymentStatus.Approved;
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

        // The environment is loaded too, because an update needs its RequiresApproval flag,
        // and the author for the email in the response.
        Deployment? deployment = await _db.Deployments
            .Include(d => d.Environment)
            .Include(d => d.CreatedByUser)
            .FirstOrDefaultAsync(d => d.Id == id && d.EnvironmentId == environmentId);

        if (deployment == null)
        {
            throw new NotFoundException($"Deployment {id} was not found in environment {environmentId}.");
        }

        return deployment;
    }

    // The links list only what this user can do with this deployment right now, so a
    // client can show or hide its buttons without knowing the rules itself.
    private static DeploymentResponse ToResponse(Deployment deployment, int projectId, CurrentUser user)
    {
        string project = $"/api/projects/{projectId}";
        string environment = $"{project}/environments/{deployment.EnvironmentId}";
        string self = $"{environment}/deployments/{deployment.Id}";

        var links = new List<LinkDto>
        {
            new("self", self, "GET"),
            new("environment", environment, "GET"),
            new("project", project, "GET")
        };

        bool isOwnAndNotStarted = deployment.CreatedByUserId == user.Id && IsNotStarted(deployment.Status);
        if (user.IsAdmin || isOwnAndNotStarted)
        {
            links.Add(new("update", self, "PUT"));
            links.Add(new("delete", self, "DELETE"));
        }

        if (user.IsManagerOrAdmin && deployment.Status == DeploymentStatus.PendingApproval)
        {
            links.Add(new("approve", $"{self}/approve", "POST"));
            links.Add(new("reject", $"{self}/reject", "POST"));
        }

        if (user.IsManagerOrAdmin && IsNotStarted(deployment.Status))
        {
            links.Add(new("cancel", $"{self}/cancel", "POST"));
        }

        bool canFinish = deployment.Status == DeploymentStatus.Approved
            || deployment.Status == DeploymentStatus.InProgress;
        if (canFinish && IsAuthorOrAdmin(deployment, user))
        {
            links.Add(new("complete", $"{self}/complete", "POST"));
        }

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
            CreatedByEmail = deployment.CreatedByUser?.Email,
            Links = links
        };
    }
}
