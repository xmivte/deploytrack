using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Environments;

public class EnvironmentQuery : PaginationQuery
{
    public EnvironmentType? Type { get; set; }
    public bool? RequiresApproval { get; set; }
}
