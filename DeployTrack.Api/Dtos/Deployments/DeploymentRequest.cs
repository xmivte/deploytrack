using System.ComponentModel.DataAnnotations;

namespace DeployTrack.Api.Dtos.Deployments;

// The status is not part of the request. It is set by the server and changed only through
// the approve, reject, cancel and complete actions, each guarded by a role.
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

    [StringLength(2000)]
    public string? ReleaseNotes { get; set; }
}
