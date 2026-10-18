using DeployTrack.Api.Models;

namespace DeployTrack.Api.Dtos.Deployments;

public class DeploymentQuery : PaginationQuery
{
    public DeploymentStatus? Status { get; set; }

    // Both dates are inclusive, so from=2026-10-01&to=2026-10-18 covers the whole of the 18th.
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
}
