using System.ComponentModel.DataAnnotations;
using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Users;

public class ChangeRoleRequest
{
    [Required]
    public UserRole? Role { get; set; }
}
