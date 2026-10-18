using System.ComponentModel.DataAnnotations;

namespace DeployTrack.Api.Dtos.Projects;

// Used by both POST and PUT. PUT replaces the whole project, so it needs every field too.
public class ProjectRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Url]
    [StringLength(300)]
    public string? RepositoryUrl { get; set; }

    [Url]
    [StringLength(300)]
    public string? LogoUrl { get; set; }
}
