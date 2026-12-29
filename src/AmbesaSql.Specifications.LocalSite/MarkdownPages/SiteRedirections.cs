using System.Text.Json;
using Microsoft.Extensions.FileProviders;

namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>Where each address of the configuration of the site that only redirects leads.</summary>
internal sealed class SiteRedirections
{
    private readonly Dictionary<string, string> Destinations = [];

    public static SiteRedirections Read(IFileProvider siteFiles)
    {
        SiteRedirections redirections = new();
        using Stream content = siteFiles.GetFileInfo("staticwebapp.config.json").CreateReadStream();
        using JsonDocument configuration = JsonDocument.Parse(content);
        foreach (JsonElement route in configuration.RootElement.GetProperty("routes").EnumerateArray())
        {
            if (route.TryGetProperty("redirect", out JsonElement destination))
            {
                redirections.Destinations[route.GetProperty("route").GetString()!] = destination.GetString()!;
            }
        }

        return redirections;
    }

    public string DestinationOf(string path) => Destinations.GetValueOrDefault(path, path);
}
