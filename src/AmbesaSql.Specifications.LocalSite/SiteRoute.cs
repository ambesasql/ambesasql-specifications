namespace AmbesaSql.Specifications.LocalSite;

public sealed class SiteRoute
{
    public string Route { get; init; } = "";

    public string? Redirect { get; init; }

    public int? StatusCode { get; init; }

    public Dictionary<string, string> Headers { get; init; } = [];

    public bool Matches(string path)
    {
        bool isPrefix = Route.EndsWith("/*", StringComparison.Ordinal);
        return isPrefix
            ? path.StartsWith(Route[..^1], StringComparison.OrdinalIgnoreCase)
            : string.Equals(path, Route, StringComparison.OrdinalIgnoreCase);
    }
}
