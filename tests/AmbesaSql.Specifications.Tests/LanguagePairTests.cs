using AmbesaSql.Specifications.LocalSite.MarkdownPages;

namespace AmbesaSql.Specifications.Tests;

public sealed class LanguagePairTests(RunningSite site) : IClassFixture<RunningSite>
{
    public static TheoryData<string> EnglishPages() => new(SitePages.English);

    [Theory]
    [MemberData(nameof(EnglishPages))]
    public async Task Both_languages_have_the_same_structure_and_the_same_code(string englishPath)
    {
        string english = await site.Client.GetStringAsync(englishPath);
        string spanish = await site.Client.GetStringAsync(SitePages.SpanishOf(englishPath));

        Assert.Contains("<html lang=\"en\"", english);
        Assert.Contains("<html lang=\"es\"", spanish);
        Assert.Equal(SitePages.HeadingLevelsOf(english), SitePages.HeadingLevelsOf(spanish));
        Assert.Equal(SitePages.CodeBlocksOf(english), SitePages.CodeBlocksOf(spanish));
    }

    [Theory]
    [MemberData(nameof(EnglishPages))]
    public async Task Each_page_names_itself_and_its_translation(string englishPath)
    {
        string spanishPath = SitePages.SpanishOf(englishPath);

        foreach (string path in new[] { englishPath, spanishPath })
        {
            string html = await site.Client.GetStringAsync(path);

            Assert.Contains($"<link rel=\"canonical\" href=\"{SitePages.PUBLIC_ADDRESS}{path}\">", html);
            Assert.Contains($"hreflang=\"en\" href=\"{SitePages.PUBLIC_ADDRESS}{englishPath}\">", html);
            Assert.Contains($"hreflang=\"es\" href=\"{SitePages.PUBLIC_ADDRESS}{spanishPath}\">", html);
        }
    }

    [Fact]
    public async Task The_sitemap_lists_every_page()
    {
        string sitemap = await site.Client.GetStringAsync("/sitemap.xml");

        Assert.All(SitePages.All, path => Assert.Contains($"<loc>{SitePages.PUBLIC_ADDRESS}{path}</loc>", sitemap));
        Assert.All(MarkdownFile.Paths, path => Assert.Contains($"<loc>{SitePages.PUBLIC_ADDRESS}{path}</loc>", sitemap));
        Assert.Equal(SitePages.All.Count() + MarkdownFile.Paths.Count, sitemap.Split("<loc>").Length - 1);
    }
}
