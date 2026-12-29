namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <param name="Address">Where the page is, whole.</param>
/// <param name="TranslationAddress">Where the same page is in the other language, or empty.</param>
/// <param name="Html">The content of the page, without what every page repeats.</param>
public sealed record MarkdownPage(string Title, string Language, string Address, string TranslationAddress, string Html)
{
    public string Compose()
    {
        string otherLanguage = Language == MarkdownFile.SPANISH ? "Inglés" : "Spanish";
        string translation = TranslationAddress.Length == 0 ? string.Empty : $" ({otherLanguage}: <{TranslationAddress}>)";
        return $"# {Title}\n<{Address}>{translation}\n\n{HtmlToMarkdown.Convert(Html, Address)}".TrimEnd();
    }
}
