namespace DeployTrack.Api.Models;

public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? RepositoryUrl { get; set; }
    public string? LogoUrl { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<ProjectEnvironment> Environments { get; set; } = new();
}
