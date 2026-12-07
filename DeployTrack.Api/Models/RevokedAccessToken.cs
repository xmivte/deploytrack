namespace DeployTrack.Api.Models;

// Access tokens of users who logged out. A JWT stays valid until it expires, so on logout
// its id (the "jti" claim) is stored here and every request checks this list.
// ExpiresAt tells when the row is no longer needed, because the token would be rejected anyway.
public class RevokedAccessToken
{
    public int Id { get; set; }
    public string Jti { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
