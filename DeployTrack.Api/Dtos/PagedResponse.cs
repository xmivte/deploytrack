using System.Text.Json.Serialization;

namespace DeployTrack.Api.Dtos;

public class PagedResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }

    [JsonPropertyName("_links")]
    public List<LinkDto> Links { get; set; } = new();

    // path is the collection address, for example "/api/projects".
    // filterQuery holds the active filters, for example "search=pay&", so that
    // the next and previous links keep the same filters.
    public static PagedResponse<T> Create(List<T> items, int page, int pageSize, int totalCount,
        string path, string filterQuery)
    {
        int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        int lastPage = Math.Max(totalPages, 1);

        var response = new PagedResponse<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };

        response.Links.Add(new LinkDto("self", PageHref(path, filterQuery, page, pageSize), "GET"));
        response.Links.Add(new LinkDto("first", PageHref(path, filterQuery, 1, pageSize), "GET"));

        if (page > 1)
        {
            response.Links.Add(new LinkDto("previous", PageHref(path, filterQuery, page - 1, pageSize), "GET"));
        }

        if (page < lastPage)
        {
            response.Links.Add(new LinkDto("next", PageHref(path, filterQuery, page + 1, pageSize), "GET"));
        }

        response.Links.Add(new LinkDto("last", PageHref(path, filterQuery, lastPage, pageSize), "GET"));
        response.Links.Add(new LinkDto("create", path, "POST"));

        return response;
    }

    private static string PageHref(string path, string filterQuery, int page, int pageSize)
    {
        return $"{path}?{filterQuery}page={page}&pageSize={pageSize}";
    }
}
