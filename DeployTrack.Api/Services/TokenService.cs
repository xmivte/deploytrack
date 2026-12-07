using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DeployTrack.Api.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DeployTrack.Api.Services;

// Creates the two kinds of tokens. It does not touch the database; AuthService decides
// what to store.
public class TokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public int AccessTokenMinutes => _configuration.GetValue<int>("Jwt:AccessTokenMinutes");
    public int RefreshTokenDays => _configuration.GetValue<int>("Jwt:RefreshTokenDays");

    // The signing key is shared by token creation here and token validation in Program.cs.
    public static SymmetricSecurityKey GetSigningKey(IConfiguration configuration)
    {
        string key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Jwt:Key is not configured. Run: dotnet user-secrets set Jwt:Key <a long random string>");

        return new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    }

    public (string Token, DateTime ExpiresAt) CreateAccessToken(User user)
    {
        DateTime expiresAt = DateTime.UtcNow.AddMinutes(AccessTokenMinutes);

        // These claims are what the server later reads from the token: who the user is
        // (sub), their role, and a unique token id (jti) used to revoke it on logout.
        var claims = new List<Claim>
        {
            new("sub", user.Id.ToString()),
            new("email", user.Email),
            new("role", user.Role.ToString()),
            new("jti", Guid.NewGuid().ToString())
        };

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(GetSigningKey(_configuration), SecurityAlgorithms.HmacSha256)
        };

        string token = new JsonWebTokenHandler().CreateToken(descriptor);
        return (token, expiresAt);
    }

    // A refresh token is not a JWT, just 64 random bytes. Only the server can check it,
    // by looking up its hash in the database.
    public string CreateRefreshToken()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    public static string Hash(string refreshToken)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken));
        return Convert.ToHexString(hash);
    }
}
