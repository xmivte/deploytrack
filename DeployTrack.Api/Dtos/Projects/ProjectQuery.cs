namespace DeployTrack.Api.Dtos.Projects;

public class ProjectQuery : PaginationQuery
{
    // Case-insensitive part of the project name.
    public string? Search { get; set; }
}
