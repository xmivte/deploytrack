using System.Security.Claims;
using DeployTrack.Api.Models;

namespace DeployTrack.Api.Auth;

public static class ClaimsPrincipalExtensions
{
    // Reads the user id and role from the claims of a validated access token. Only call it
    // behind [Authorize], where the token is guaranteed to be there.
    public static CurrentUser GetCurrentUser(this ClaimsPrincipal principal)
    {
        int id = int.Parse(principal.FindFirst("sub")!.Value);
        UserRole role = Enum.Parse<UserRole>(principal.FindFirst("role")!.Value);
        return new CurrentUser(id, role);
    }
}
