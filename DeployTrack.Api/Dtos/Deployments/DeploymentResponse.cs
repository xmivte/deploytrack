using System.Text.Json.Serialization;
using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Deployments;

public class DeploymentResponse
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int EnvironmentId { get; set; }
    public string Version { get; set; } = string.Empty;
    public string CommitSha { get; set; } = string.Empty;
    public DeploymentStatus Status { get; set; }
    public string? ReleaseNotes { get; set; }
    public DateTime DeployedAt { get; set; }
    public int? CreatedByUserId { get; set; }

    // Shown in the frontend, so a client does not need the admin-only user list to know
    // who registered the deployment.
    public string? CreatedByEmail { get; set; }

    [JsonPropertyName("_links")]
    public List<LinkDto> Links { get; set; } = new();
}
