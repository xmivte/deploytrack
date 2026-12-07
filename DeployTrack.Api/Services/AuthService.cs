using DeployTrack.Api.Data;
using DeployTrack.Api.Dtos.Auth;
using DeployTrack.Api.Errors;
using DeployTrack.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DeployTrack.Api.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request)
    {
        string email = request.Email.Trim().ToLower();

        bool taken = await _db.Users.AnyAsync(u => u.Email == email);
        if (taken)
        {
            throw new ConflictException($"A user with email '{email}' already exists.");
        }

        // Everyone starts as a developer. Only an admin can give a higher role.
        var user = new User
        {
            Email = email,
            Role = UserRole.Developer,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return ToResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        string email = request.Email.Trim().ToLower();
        User? user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        // The same message for an unknown email and a wrong password, so an attacker
        // cannot use the login form to find out which emails are registered.
        if (user == null)
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        PasswordVerificationResult result =
            _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return await IssueTokensAsync(user);
    }

    // Rotation: every refresh revokes the old refresh token and returns a new one,
    // so each refresh token can be used only once.
    public async Task<AuthResponse> RefreshAsync(RefreshTokenRequest request)
    {
        string hash = TokenService.Hash(request.RefreshToken);

        RefreshToken? stored = await _db.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (stored == null || stored.ExpiresAt <= DateTime.UtcNow)
        {
            throw new UnauthorizedException("The refresh token is invalid or has expired.");
        }

        if (stored.RevokedAt != null)
        {
            // An already used token came back. Either the client has a bug or someone
            // stole it, so to be safe every refresh token of this user is revoked and
            // the user has to log in again.
            await RevokeAllRefreshTokensAsync(stored.UserId);
            throw new UnauthorizedException("The refresh token was already used. Please log in again.");
        }

        stored.RevokedAt = DateTime.UtcNow;
        return await IssueTokensAsync(stored.User);
    }

    public async Task LogoutAsync(int userId, string accessTokenId, DateTime accessTokenExpiresAt,
        RefreshTokenRequest request)
    {
        string hash = TokenService.Hash(request.RefreshToken);

        RefreshToken? stored = await _db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.UserId == userId);

        if (stored != null && stored.RevokedAt == null)
        {
            stored.RevokedAt = DateTime.UtcNow;
        }

        // The access token would stay valid until it expires, so its id is put on the
        // revoked list. Program.cs rejects every request that carries a listed id.
        _db.RevokedAccessTokens.Add(new RevokedAccessToken
        {
            Jti = accessTokenId,
            ExpiresAt = accessTokenExpiresAt
        });

        // Expired entries are no longer needed, because those tokens fail anyway.
        await _db.RevokedAccessTokens
            .Where(r => r.ExpiresAt < DateTime.UtcNow)
            .ExecuteDeleteAsync();

        await _db.SaveChangesAsync();
    }

    public async Task<UserResponse> GetCurrentUserAsync(int userId)
    {
        User? user = await _db.Users.FindAsync(userId);
        if (user == null)
        {
            throw new NotFoundException($"User {userId} was not found.");
        }

        return ToResponse(user);
    }

    private async Task<AuthResponse> IssueTokensAsync(User user)
    {
        (string accessToken, DateTime accessExpiresAt) = _tokenService.CreateAccessToken(user);

        string refreshToken = _tokenService.CreateRefreshToken();
        DateTime refreshExpiresAt = DateTime.UtcNow.AddDays(_tokenService.RefreshTokenDays);

        _db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = TokenService.Hash(refreshToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = refreshExpiresAt
        });
        await _db.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = accessToken,
            AccessTokenExpiresAt = accessExpiresAt,
            RefreshToken = refreshToken,
            RefreshTokenExpiresAt = refreshExpiresAt,
            User = ToResponse(user)
        };
    }

    private async Task RevokeAllRefreshTokensAsync(int userId)
    {
        List<RefreshToken> active = await _db.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();

        foreach (RefreshToken token in active)
        {
            token.RevokedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
    }

    private static UserResponse ToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt
        };
    }
}
