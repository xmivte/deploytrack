namespace DeployTrack.Api.Models;

// Named ProjectEnvironment instead of Environment to avoid clashing with System.Environment.
public class ProjectEnvironment
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public EnvironmentType Type { get; set; }
    public string? Url { get; set; }
    public string? Region { get; set; }
    public string? Color { get; set; }
    public bool RequiresApproval { get; set; }

    public Project Project { get; set; } = null!;
    public List<Deployment> Deployments { get; set; } = new();
}
