using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Auth;

public class UserResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }
}
