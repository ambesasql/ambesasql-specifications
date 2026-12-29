using System.Net;
using System.Text.RegularExpressions;

namespace AmbesaSql.Specifications.Tests;

internal static partial class SitePages
{
    public const string PUBLIC_ADDRESS = "https://specifications.ambesasql.com";

    public static readonly string[] English = ["/", "/protocol", "/password"];

    public static IEnumerable<string> All => English.Concat(English.Select(SpanishOf));

    public static string SpanishOf(string englishPath) => "/es" + englishPath;

    public static IEnumerable<string> LinksOf(string html) =>
        LinkPattern().Matches(html).Select(match => WebUtility.HtmlDecode(match.Groups[1].Value));

    public static IEnumerable<string> CodeBlocksOf(string html) =>
        CodeBlockPattern().Matches(html).Select(match => match.Value.ReplaceLineEndings("\n"));

    public static IEnumerable<string> HeadingLevelsOf(string html) =>
        HeadingPattern().Matches(html).Select(match => match.Groups[1].Value);

    [GeneratedRegex("(?:href|src)=\"([^\"]*)\"")]
    private static partial Regex LinkPattern();

    [GeneratedRegex("<pre.*?</pre>", RegexOptions.Singleline)]
    private static partial Regex CodeBlockPattern();

    [GeneratedRegex("<h([1-6])[ >]")]
    private static partial Regex HeadingPattern();
}
