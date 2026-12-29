using System.Net;
using System.Text.RegularExpressions;

namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>What a published page says of itself: its title, its language, its translation and its main part.</summary>
public static partial class PublishedHtml
{
    private const string MAIN_START = "<main";
    private const string MAIN_END = "</main>";

    public static MarkdownPage PageOf(string html, string address)
    {
        string language = Language().Match(html).Groups["language"].Value;
        int start = html.IndexOf(MAIN_START, StringComparison.Ordinal);
        int end = html.IndexOf(MAIN_END, StringComparison.Ordinal);
        string title = PlainText(Title().Match(html).Groups["title"].Value);
        if (start < 0 || end < start || title.Length == 0 || language.Length == 0)
        {
            throw new InvalidDataException($"{address} has no language, no title or no main part: it cannot be written in Markdown.");
        }

        return new MarkdownPage(title, language, address, TranslationOf(html, language, address), html[start..end]);
    }

    public static string PlainText(string html) => Spaces().Replace(WebUtility.HtmlDecode(Tag().Replace(html, string.Empty)), " ").Trim();

    private static string TranslationOf(string html, string language, string address)
    {
        string other = language == MarkdownFile.SPANISH ? MarkdownFile.ENGLISH : MarkdownFile.SPANISH;
        Match? link = LinkWithLanguage().Matches(html).FirstOrDefault(link => link.Value.Contains($"hreflang=\"{other}\"", StringComparison.Ordinal));
        return link is null ? string.Empty : new Uri(new Uri(address), WebUtility.HtmlDecode(Target().Match(link.Value).Groups["target"].Value)).AbsoluteUri;
    }

    [GeneratedRegex("<html[^>]*\\blang=\"(?<language>[a-z]{2})")]
    private static partial Regex Language();

    [GeneratedRegex("<h1[^>]*>(?<title>.*?)</h1>", RegexOptions.Singleline)]
    private static partial Regex Title();

    [GeneratedRegex("<(?:link|a)\\b[^>]*\\bhreflang=\"[^>]*>")]
    private static partial Regex LinkWithLanguage();

    [GeneratedRegex("\\bhref=\"(?<target>[^\"]*)\"")]
    private static partial Regex Target();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Tag();

    [GeneratedRegex("\\s+")]
    private static partial Regex Spaces();
}
