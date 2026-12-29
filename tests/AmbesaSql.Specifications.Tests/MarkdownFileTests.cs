using System.Net;
using System.Text.RegularExpressions;

namespace AmbesaSql.Specifications.Tests;

/// <summary>
/// The search of ambesasql.com and the MCP server read the pages in Markdown, and tell each page and each section by a title with its address on the next
/// line. If that changes here, it has to change there first.
/// </summary>
public sealed partial class MarkdownFileTests(RunningSite site) : IClassFixture<RunningSite>
{
    [Theory]
    [InlineData("/ai/pages-en.md", false)]
    [InlineData("/ai/pages-es.md", true)]
    public async Task Each_file_has_every_page_and_every_section_of_its_language(string file, bool isSpanish)
    {
        using HttpResponseMessage response = await site.Client.GetAsync(file);
        string markdown = await response.Content.ReadAsStringAsync();
        List<string> expected = [];
        foreach (string path in SitePages.All.Where(path => path.StartsWith("/es/", StringComparison.Ordinal) == isSpanish))
        {
            string html = await site.Client.GetStringAsync(path);
            string address = SitePages.PUBLIC_ADDRESS + path;
            expected.Add(address);
            expected.AddRange(Anchors().Matches(html[html.IndexOf("<main", StringComparison.Ordinal)..]).Select(anchor => $"{address}#{anchor.Groups["id"].Value}"));
        }

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/markdown", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(expected.Order(), Titles().Matches(markdown).Select(title => title.Groups["address"].Value).Order());
        Assert.DoesNotContain("<div", markdown);
        Assert.DoesNotContain("ambesasql.com/to/", markdown);
        Assert.DoesNotContain("ambesasql.com/es/to/", markdown);
    }

    [GeneratedRegex("^#{1,6} [^\\n]+\\n<(?<address>https://[^>\\s]+)>", RegexOptions.Multiline)]
    private static partial Regex Titles();

    [GeneratedRegex("<h[2-6][^>]*\\bid=\"(?<id>[^\"]+)\"")]
    private static partial Regex Anchors();
}
