namespace DeployTrack.Api.Models;

// A person who can log in. Not a domain object, so it stays outside the
// Project -> Environment -> Deployment chain.
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;

    // Never the password itself, only its hash produced by PasswordHasher.
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; }
    public DateTime CreatedAt { get; set; }
}
