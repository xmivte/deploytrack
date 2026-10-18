using DeployTrack.Api.Data;
using DeployTrack.Api.Dtos;
using DeployTrack.Api.Dtos.Environments;
using DeployTrack.Api.Errors;
using DeployTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeployTrack.Api.Services;

public class EnvironmentService
{
    private readonly AppDbContext _db;

    public EnvironmentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResponse<EnvironmentResponse>> GetAllAsync(int projectId, EnvironmentQuery query)
    {
        await EnsureProjectExistsAsync(projectId);

        IQueryable<ProjectEnvironment> environments = _db.Environments.Where(e => e.ProjectId == projectId);
        string filterQuery = "";

        if (query.Type != null)
        {
            environments = environments.Where(e => e.Type == query.Type);
            filterQuery += $"type={query.Type}&";
        }

        if (query.RequiresApproval != null)
        {
            environments = environments.Where(e => e.RequiresApproval == query.RequiresApproval);
            filterQuery += $"requiresApproval={query.RequiresApproval.Value.ToString().ToLower()}&";
        }

        int totalCount = await environments.CountAsync();

        List<ProjectEnvironment> pageItems = await environments
            .OrderBy(e => e.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        List<EnvironmentResponse> items = pageItems.Select(ToResponse).ToList();

        return PagedResponse<EnvironmentResponse>.Create(items, query.Page, query.PageSize, totalCount,
            $"/api/projects/{projectId}/environments", filterQuery);
    }

    public async Task<EnvironmentResponse> GetByIdAsync(int projectId, int id)
    {
        ProjectEnvironment environment = await FindEnvironmentAsync(projectId, id);
        return ToResponse(environment);
    }

    public async Task<EnvironmentResponse> CreateAsync(int projectId, EnvironmentRequest request)
    {
        await EnsureProjectExistsAsync(projectId);

        string name = request.Name.Trim();
        await EnsureNameIsFreeAsync(projectId, name, null);

        var environment = new ProjectEnvironment
        {
            ProjectId = projectId,
            Name = name,
            Type = request.Type!.Value,
            Url = request.Url,
            Region = request.Region,
            Color = request.Color,
            RequiresApproval = request.RequiresApproval
        };

        _db.Environments.Add(environment);
        await _db.SaveChangesAsync();

        return ToResponse(environment);
    }

    public async Task<EnvironmentResponse> UpdateAsync(int projectId, int id, EnvironmentRequest request)
    {
        ProjectEnvironment environment = await FindEnvironmentAsync(projectId, id);

        string name = request.Name.Trim();
        await EnsureNameIsFreeAsync(projectId, name, id);

        environment.Name = name;
        environment.Type = request.Type!.Value;
        environment.Url = request.Url;
        environment.Region = request.Region;
        environment.Color = request.Color;
        environment.RequiresApproval = request.RequiresApproval;

        await _db.SaveChangesAsync();

        return ToResponse(environment);
    }

    public async Task DeleteAsync(int projectId, int id)
    {
        ProjectEnvironment environment = await FindEnvironmentAsync(projectId, id);

        bool hasDeployments = await _db.Deployments.AnyAsync(d => d.EnvironmentId == id);
        if (hasDeployments)
        {
            throw new ConflictException($"Environment {id} still has deployments. Delete them first.");
        }

        _db.Environments.Remove(environment);
        await _db.SaveChangesAsync();
    }

    private async Task EnsureProjectExistsAsync(int projectId)
    {
        bool exists = await _db.Projects.AnyAsync(p => p.Id == projectId);
        if (!exists)
        {
            throw new NotFoundException($"Project {projectId} was not found.");
        }
    }

    // Looks the environment up by both ids, so /projects/1/environments/5 returns 404
    // when environment 5 exists but belongs to another project.
    private async Task<ProjectEnvironment> FindEnvironmentAsync(int projectId, int id)
    {
        await EnsureProjectExistsAsync(projectId);

        ProjectEnvironment? environment = await _db.Environments
            .FirstOrDefaultAsync(e => e.Id == id && e.ProjectId == projectId);

        if (environment == null)
        {
            throw new NotFoundException($"Environment {id} was not found in project {projectId}.");
        }

        return environment;
    }

    private async Task EnsureNameIsFreeAsync(int projectId, string name, int? excludeId)
    {
        bool taken = await _db.Environments
            .AnyAsync(e => e.ProjectId == projectId && e.Name == name && e.Id != excludeId);

        if (taken)
        {
            throw new ConflictException($"Project {projectId} already has an environment named '{name}'.");
        }
    }

    private static EnvironmentResponse ToResponse(ProjectEnvironment environment)
    {
        string project = $"/api/projects/{environment.ProjectId}";
        string self = $"{project}/environments/{environment.Id}";

        return new EnvironmentResponse
        {
            Id = environment.Id,
            ProjectId = environment.ProjectId,
            Name = environment.Name,
            Type = environment.Type,
            Url = environment.Url,
            Region = environment.Region,
            Color = environment.Color,
            RequiresApproval = environment.RequiresApproval,
            Links = new List<LinkDto>
            {
                new("self", self, "GET"),
                new("project", project, "GET"),
                new("deployments", $"{self}/deployments", "GET"),
                new("update", self, "PUT"),
                new("delete", self, "DELETE")
            }
        };
    }
}
