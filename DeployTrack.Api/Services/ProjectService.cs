using DeployTrack.Api.Data;
using DeployTrack.Api.Dtos;
using DeployTrack.Api.Dtos.Projects;
using DeployTrack.Api.Errors;
using DeployTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeployTrack.Api.Services;

public class ProjectService
{
    private readonly AppDbContext _db;

    public ProjectService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PagedResponse<ProjectResponse>> GetAllAsync(ProjectQuery query)
    {
        IQueryable<Project> projects = _db.Projects;
        string filterQuery = "";

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string search = query.Search.ToLower();
            projects = projects.Where(p => p.Name.ToLower().Contains(search));
            filterQuery = $"search={Uri.EscapeDataString(query.Search)}&";
        }

        int totalCount = await projects.CountAsync();

        List<Project> pageItems = await projects
            .OrderBy(p => p.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        List<ProjectResponse> items = pageItems.Select(ToResponse).ToList();

        return PagedResponse<ProjectResponse>.Create(items, query.Page, query.PageSize, totalCount,
            "/api/projects", filterQuery);
    }

    public async Task<ProjectResponse> GetByIdAsync(int id)
    {
        Project project = await FindProjectAsync(id);
        return ToResponse(project);
    }

    public async Task<ProjectOverviewResponse> GetOverviewAsync(int id)
    {
        Project project = await FindProjectAsync(id);

        List<ProjectEnvironment> environments = await _db.Environments
            .Where(e => e.ProjectId == id)
            .OrderBy(e => e.Id)
            .ToListAsync();

        string self = $"/api/projects/{id}";
        var overview = new ProjectOverviewResponse
        {
            ProjectId = project.Id,
            ProjectName = project.Name,
            Links = new List<LinkDto>
            {
                new("self", $"{self}/overview", "GET"),
                new("project", self, "GET"),
                new("environments", $"{self}/environments", "GET")
            }
        };

        // One query per environment. A project only has a handful of environments,
        // so this stays fast and is easier to read than a single combined query.
        foreach (ProjectEnvironment environment in environments)
        {
            Deployment? current = await _db.Deployments
                .Where(d => d.EnvironmentId == environment.Id && d.Status == DeploymentStatus.Succeeded)
                .OrderByDescending(d => d.DeployedAt)
                .FirstOrDefaultAsync();

            string environmentPath = $"{self}/environments/{environment.Id}";

            overview.Environments.Add(new EnvironmentOverview
            {
                EnvironmentId = environment.Id,
                Name = environment.Name,
                Type = environment.Type,
                RequiresApproval = environment.RequiresApproval,
                CurrentVersion = current?.Version,
                CurrentCommitSha = current?.CommitSha,
                DeployedAt = current?.DeployedAt,
                Links = new List<LinkDto>
                {
                    new("environment", environmentPath, "GET"),
                    new("deployments", $"{environmentPath}/deployments", "GET")
                }
            });
        }

        return overview;
    }

    public async Task<ProjectResponse> CreateAsync(ProjectRequest request)
    {
        string name = request.Name.Trim();
        await EnsureNameIsFreeAsync(name, null);

        var project = new Project
        {
            Name = name,
            Description = request.Description,
            RepositoryUrl = request.RepositoryUrl,
            LogoUrl = request.LogoUrl,
            CreatedAt = DateTime.UtcNow
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        return ToResponse(project);
    }

    public async Task<ProjectResponse> UpdateAsync(int id, ProjectRequest request)
    {
        Project project = await FindProjectAsync(id);

        string name = request.Name.Trim();
        await EnsureNameIsFreeAsync(name, id);

        project.Name = name;
        project.Description = request.Description;
        project.RepositoryUrl = request.RepositoryUrl;
        project.LogoUrl = request.LogoUrl;

        await _db.SaveChangesAsync();

        return ToResponse(project);
    }

    public async Task DeleteAsync(int id)
    {
        Project project = await FindProjectAsync(id);

        bool hasEnvironments = await _db.Environments.AnyAsync(e => e.ProjectId == id);
        if (hasEnvironments)
        {
            throw new ConflictException($"Project {id} still has environments. Delete them first.");
        }

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
    }

    private async Task<Project> FindProjectAsync(int id)
    {
        Project? project = await _db.Projects.FindAsync(id);
        if (project == null)
        {
            throw new NotFoundException($"Project {id} was not found.");
        }

        return project;
    }

    // excludeId is the project being updated, so it does not clash with its own name.
    private async Task EnsureNameIsFreeAsync(string name, int? excludeId)
    {
        bool taken = await _db.Projects.AnyAsync(p => p.Name == name && p.Id != excludeId);
        if (taken)
        {
            throw new ConflictException($"A project named '{name}' already exists.");
        }
    }

    private static ProjectResponse ToResponse(Project project)
    {
        string self = $"/api/projects/{project.Id}";

        return new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            RepositoryUrl = project.RepositoryUrl,
            LogoUrl = project.LogoUrl,
            CreatedAt = project.CreatedAt,
            Links = new List<LinkDto>
            {
                new("self", self, "GET"),
                new("environments", $"{self}/environments", "GET"),
                new("overview", $"{self}/overview", "GET"),
                new("update", self, "PUT"),
                new("delete", self, "DELETE")
            }
        };
    }
}
