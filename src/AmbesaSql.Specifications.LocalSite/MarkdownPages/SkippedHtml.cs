namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>What a page has around its text, and what is not written in Markdown: menus, forms, drawings, the notices for the browser and the code of other engines.</summary>
internal static class SkippedHtml
{
    private static readonly HashSet<string> Elements = ["button", "form", "h1", "img", "input", "nav", "noscript", "select", "svg", "template", "textarea"];

    private static readonly HashSet<string> WithoutEnd = ["br", "hr", "img", "input", "link", "meta", "source", "wbr"];

    private static readonly string[] Marks =
    [
        "engine-comparison-others", "engine-comparison-counts", "documentation-outline", "documentation-sidebar", "role=\"status\"", "aria-hidden=\"true\""
    ];

    public static bool Has(string element, string attributes) =>
        Elements.Contains(element) || Marks.Any(mark => attributes.Contains(mark, StringComparison.Ordinal));

    public static bool HasNoEnd(string element) => WithoutEnd.Contains(element);
}
