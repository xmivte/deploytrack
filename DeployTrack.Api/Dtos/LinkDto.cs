namespace DeployTrack.Api.Dtos;

public class LinkDto
{
    public string Rel { get; }
    public string Href { get; }
    public string Method { get; }

    public LinkDto(string rel, string href, string method)
    {
        Rel = rel;
        Href = href;
        Method = method;
    }
}
