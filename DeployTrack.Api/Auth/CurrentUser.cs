using DeployTrack.Api.Models;

namespace DeployTrack.Api.Auth;

// The logged in user as the services need it: who they are and what role they have.
public record CurrentUser(int Id, UserRole Role)
{
    public bool IsAdmin => Role == UserRole.Admin;
    public bool IsManagerOrAdmin => Role == UserRole.ReleaseManager || Role == UserRole.Admin;
}
