namespace DeployTrack.Api.Models;

public class Deployment
{
    public int Id { get; set; }
    public int EnvironmentId { get; set; }
    public string Version { get; set; } = string.Empty;
    public string CommitSha { get; set; } = string.Empty;
    public DeploymentStatus Status { get; set; }
    public string? ReleaseNotes { get; set; }
    public DateTime DeployedAt { get; set; }

    // Who registered the deployment. Nullable because deployments created before
    // users existed have no author.
    public int? CreatedByUserId { get; set; }

    public ProjectEnvironment Environment { get; set; } = null!;
    public User? CreatedByUser { get; set; }
}
