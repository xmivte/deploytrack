using System.ComponentModel.DataAnnotations;

namespace DeployTrack.Api.Dtos.Auth;

// Body of both /auth/refresh and /auth/logout.
public class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
