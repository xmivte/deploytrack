namespace DeployTrack.Api.Dtos.Auth;

// Returned by login and refresh. The client sends AccessToken in the
// "Authorization: Bearer ..." header and keeps RefreshToken for /auth/refresh.
public class AuthResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiresAt { get; set; }
    public UserResponse User { get; set; } = new();
}
