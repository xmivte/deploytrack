using System.Text.Json.Serialization;
using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Projects;

// Built from three entities at once: the project, its environments and their deployments.
public class ProjectOverviewResponse
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public List<EnvironmentOverview> Environments { get; set; } = new();

    [JsonPropertyName("_links")]
    public List<LinkDto> Links { get; set; } = new();
}

public class EnvironmentOverview
{
    public int EnvironmentId { get; set; }
    public string Name { get; set; } = string.Empty;
    public EnvironmentType Type { get; set; }
    public bool RequiresApproval { get; set; }

    // Taken from the newest succeeded deployment. Null when nothing has succeeded yet.
    public string? CurrentVersion { get; set; }
    public string? CurrentCommitSha { get; set; }
    public DateTime? DeployedAt { get; set; }

    [JsonPropertyName("_links")]
    public List<LinkDto> Links { get; set; } = new();
}
