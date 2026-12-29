using Microsoft.AspNetCore.StaticFiles;

namespace AmbesaSql.Specifications.LocalSite;

public sealed class SiteFiles
{
    private readonly string Root;
    private readonly FileExtensionContentTypeProvider ContentTypes = new();

    public SiteFiles(string siteFolder, SiteConfiguration configuration)
    {
        Root = Path.GetFullPath(siteFolder) + Path.DirectorySeparatorChar;
        foreach (KeyValuePair<string, string> mimeType in configuration.MimeTypes)
        {
            ContentTypes.Mappings[mimeType.Key] = mimeType.Value;
        }
    }

    public string NotFoundPage => Path.Combine(Root, "404.html");

    public string? Find(string path)
    {
        string relativePath = path.TrimStart('/');
        string[] candidates =
        [
            relativePath,
            relativePath.TrimEnd('/') + ".html",
            Path.Combine(relativePath, "index.html"),
        ];

        return candidates
            .Select(candidate => Path.GetFullPath(Path.Combine(Root, candidate)))
            .FirstOrDefault(file => file.StartsWith(Root, StringComparison.OrdinalIgnoreCase) && File.Exists(file));
    }

    public string ContentTypeOf(string file)
    {
        bool isKnown = ContentTypes.TryGetContentType(file, out string? contentType);
        string result = isKnown ? contentType! : "application/octet-stream";
        return result.StartsWith("text/", StringComparison.Ordinal) ? result + "; charset=utf-8" : result;
    }
}
