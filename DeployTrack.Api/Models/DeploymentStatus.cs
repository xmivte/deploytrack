namespace DeployTrack.Api.Models;

public enum DeploymentStatus
{
    PendingApproval,
    Approved,
    Rejected,
    InProgress,
    Succeeded,
    Failed,
    Cancelled
}
