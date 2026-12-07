namespace DeployTrack.Api.Models;

// A long-lived token that can be exchanged for a new access token. It is stored so the
// server can revoke it on logout, which is not possible with a JWT alone.
public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }

    // A SHA-256 hash of the token. If the database leaks, the stored values cannot be used.
    public string TokenHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }

    public User User { get; set; } = null!;
}
