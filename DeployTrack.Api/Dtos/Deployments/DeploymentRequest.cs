using System.ComponentModel.DataAnnotations;
using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Deployments;

public class DeploymentRequest
{
    // Accepts 1.2.3 and v1.2.3, optionally followed by a suffix such as -beta or -rc.1.
    [Required]
    [StringLength(50)]
    [RegularExpression(@"^v?\d+\.\d+\.\d+(-[0-9A-Za-z.]+)?$",
        ErrorMessage = "Version must look like 1.2.3 or v1.2.3, optionally with a suffix like -beta.")]
    public string Version { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^[0-9a-fA-F]{7,40}$", ErrorMessage = "Commit SHA must be 7 to 40 hexadecimal characters.")]
    public string CommitSha { get; set; } = string.Empty;

    // Optional. On create the service picks a default from the environment, and on update
    // a missing status keeps the current one.
    public DeploymentStatus? Status { get; set; }

    [StringLength(2000)]
    public string? ReleaseNotes { get; set; }
}
