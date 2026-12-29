namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>
/// Every page of the site in one language, in one Markdown file, for whoever reads them without a browser: the search of ambesasql.com and the MCP server.
/// A page and a section start with their title and, on the next line, their address between angle brackets. Both readers depend on that.
/// </summary>
public static class MarkdownFile
{
    public const string FOLDER = "/ai/";
    public const string ENGLISH = "en";
    public const string SPANISH = "es";

    private static readonly string[] Languages = [ENGLISH, SPANISH];

    public static IReadOnlyList<string> Paths { get; } = Languages.Select(PathOf).ToArray();

    public static string PathOf(string language) => $"{FOLDER}pages-{language}.md";

    /// <param name="htmlByPath">The HTML of every page of the site, whatever its language, by its path.</param>
    public static IReadOnlyDictionary<string, string> ComposeAll(string siteAddress, IReadOnlyDictionary<string, string> htmlByPath)
    {
        MarkdownPage[] pages = [.. htmlByPath.Select(page => PublishedHtml.PageOf(page.Value, siteAddress + page.Key))];
        return Languages.ToDictionary(PathOf, language => Compose(siteAddress, language, pages.Where(page => page.Language == language)));
    }

    public static string Compose(string siteAddress, string language, IEnumerable<MarkdownPage> pages) =>
        string.Join("\n\n", pages.Select(page => page.Compose()).Prepend(IntroductionOf(siteAddress, language))) + "\n";

    private static string IntroductionOf(string siteAddress, string language) => language == SPANISH
        ? $"Todas las páginas de {siteAddress} en un archivo. Cada página y cada apartado empiezan con su título y, en la línea siguiente, su dirección."
        : $"Every page of {siteAddress} in one file. Each page and each section start with their title and, on the next line, their address.";
}
