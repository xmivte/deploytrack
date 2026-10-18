using System.Text.Json.Serialization;
using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Environments;

public class EnvironmentResponse
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public EnvironmentType Type { get; set; }
    public string? Url { get; set; }
    public string? Region { get; set; }
    public string? Color { get; set; }
    public bool RequiresApproval { get; set; }

    [JsonPropertyName("_links")]
    public List<LinkDto> Links { get; set; } = new();
}
