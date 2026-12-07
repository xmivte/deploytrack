using DeployTrack.Api.Auth;
using DeployTrack.Api.Data;
using DeployTrack.Api.Dtos.Auth;
using DeployTrack.Api.Errors;
using DeployTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DeployTrack.Api.Services;

// User management for admins. Registration and login stay in AuthService.
public class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<UserResponse>> GetAllAsync()
    {
        List<User> users = await _db.Users.OrderBy(u => u.Id).ToListAsync();
        return users.Select(ToResponse).ToList();
    }

    public async Task<UserResponse> ChangeRoleAsync(int id, UserRole role, CurrentUser currentUser)
    {
        // Stops an admin from removing their own admin rights by mistake, which could
        // leave the system with no admin at all.
        if (id == currentUser.Id)
        {
            throw new ConflictException("You cannot change your own role.");
        }

        User? user = await _db.Users.FindAsync(id);
        if (user == null)
        {
            throw new NotFoundException($"User {id} was not found.");
        }

        // The new role is written into the user's next access token. A token issued
        // before the change keeps the old role until it expires, at most 15 minutes.
        user.Role = role;
        await _db.SaveChangesAsync();

        return ToResponse(user);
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
