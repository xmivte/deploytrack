using System.ComponentModel.DataAnnotations;

namespace DeployTrack.Api.Dtos.Deployments;

public class CompleteDeploymentRequest
{
    // Nullable so that a missing value is caught by [Required] instead of becoming Succeeded.
    [Required]
    public DeploymentResult? Result { get; set; }
}
