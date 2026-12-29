using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Extensions.FileProviders;

namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>The Markdown files of this site, made from the pages of its site map. They are written when it is published, and never kept in the repository.</summary>
public sealed partial class SiteMarkdown(IFileProvider siteFiles)
{
    private const string PUBLIC_ADDRESS = "https://specifications.ambesasql.com";
    private const string SITE_MAP = "sitemap.xml";
    private const string LOCATION = "loc";

    private readonly SiteRedirections Redirections = SiteRedirections.Read(siteFiles);

    public static void WriteIn(string siteFolder)
    {
        using PhysicalFileProvider files = new(Path.GetFullPath(siteFolder));
        foreach (KeyValuePair<string, string> file in new SiteMarkdown(files).Compose())
        {
            string destination = Path.Combine(files.Root, file.Key.TrimStart('/'));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.WriteAllText(destination, file.Value);
        }
    }

    public IReadOnlyDictionary<string, string> Compose() =>
        MarkdownFile.ComposeAll(PUBLIC_ADDRESS, PagePaths().ToDictionary(path => path, path => PageOf(path)));

    private IEnumerable<string> PagePaths() => XDocument.Parse(Read(SITE_MAP)).Descendants()
        .Where(element => element.Name.LocalName == LOCATION)
        .Select(element => new Uri(element.Value.Trim()).AbsolutePath)
        .Where(path => !path.StartsWith(MarkdownFile.FOLDER, StringComparison.Ordinal));

    /// <summary>The page, with each link to another site leading there and not to the redirection of this one.</summary>
    private string PageOf(string path) => Link().Replace(Read(path.EndsWith('/') ? path + "index.html" : path + ".html"),
        link => $"href=\"{Redirections.DestinationOf(link.Groups["path"].Value)}{link.Groups["anchor"].Value}\"");

    private string Read(string file)
    {
        using StreamReader reader = new(siteFiles.GetFileInfo(file).CreateReadStream());
        return reader.ReadToEnd();
    }

    [GeneratedRegex("href=\"(?<path>/[^\"#]*)(?<anchor>#[^\"]*)?\"")]
    private static partial Regex Link();
}
