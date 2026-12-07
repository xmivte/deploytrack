using DeployTrack.Api.Models;

namespace DeployTrack.Api.Auth;

// Role names for [Authorize(Roles = ...)]. They are built from the enum so a renamed role
// breaks the build instead of silently locking everyone out. A comma means "any of these".
public static class Roles
{
    public const string Admin = nameof(UserRole.Admin);
    public const string ManagerOrAdmin = nameof(UserRole.ReleaseManager) + "," + nameof(UserRole.Admin);
}
