using System.ComponentModel.DataAnnotations;

namespace DeployTrack.Api.Dtos;

// Base class for list query parameters. Each list adds its own filters on top.
public class PaginationQuery
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 50)]
    public int PageSize { get; set; } = 10;
}
