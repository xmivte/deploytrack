using System.ComponentModel.DataAnnotations;
using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Environments;

public class EnvironmentRequest
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    // Nullable so that a missing type is reported as a validation error,
    // instead of silently becoming the first enum value (Development).
    [Required]
    public EnvironmentType? Type { get; set; }

    [Url]
    [StringLength(300)]
    public string? Url { get; set; }

    [StringLength(50)]
    public string? Region { get; set; }

    [RegularExpression("^#[0-9A-Fa-f]{6}$", ErrorMessage = "Color must be a hex value like #1A2B3C.")]
    public string? Color { get; set; }

    public bool RequiresApproval { get; set; }
}
