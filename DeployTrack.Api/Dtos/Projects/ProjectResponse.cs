using System.Text.Json.Serialization;

namespace DeployTrack.Api.Dtos.Projects;

public class ProjectResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? RepositoryUrl { get; set; }
    public string? LogoUrl { get; set; }
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("_links")]
    public List<LinkDto> Links { get; set; } = new();
}
