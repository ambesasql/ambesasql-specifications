using System.Net;
using System.Text.RegularExpressions;

namespace AmbesaSql.Specifications.Tests;

public sealed partial class ConfigurationTests(RunningSite site) : IClassFixture<RunningSite>
{
    public static TheoryData<string> Pages() => new(SitePages.All);

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task The_only_script_is_the_one_that_takes_an_English_page_to_its_Spanish_one(string page)
    {
        string[] expectedScripts = page.StartsWith("/es/", StringComparison.Ordinal)
            ? []
            : [$"<script src=\"/js/language.js\" data-spanish=\"/es{page}\">"];
        HttpResponseMessage response = await site.Client.GetAsync(page);
        string html = await response.Content.ReadAsStringAsync();

        Assert.Equal(expectedScripts, ScriptPattern().Matches(html).Select(match => match.Value));
        Assert.DoesNotContain(" style=", html, StringComparison.OrdinalIgnoreCase);
        Assert.StartsWith("default-src 'none'; script-src 'self'; ", response.Headers.GetValues("Content-Security-Policy").Single());
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Search_engines_can_index_every_page(string page)
    {
        HttpResponseMessage response = await site.Client.GetAsync(page);
        string html = await response.Content.ReadAsStringAsync();
        string robots = await site.Client.GetStringAsync("/robots.txt");

        Assert.False(response.Headers.Contains("X-Robots-Tag"));
        Assert.DoesNotContain("noindex", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Disallow", robots);
    }

    [Theory]
    [InlineData("/pdf/ambesasql-protocol-1-en.pdf")]
    [InlineData("/pdf/ambesasql-protocol-1-es.pdf")]
    [InlineData("/pdf/ambesasql-password-1-en.pdf")]
    [InlineData("/pdf/ambesasql-password-1-es.pdf")]
    public async Task Search_engines_can_index_every_pdf(string path)
    {
        HttpResponseMessage response = await site.Client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(response.Headers.Contains("X-Robots-Tag"));
    }

    [Theory]
    [InlineData("/missing")]
    [InlineData("/es/missing")]
    [InlineData("/staticwebapp.config.json")]
    public async Task What_does_not_exist_answers_404_with_its_page(string path)
    {
        HttpResponseMessage response = await site.Client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Page not found", await response.Content.ReadAsStringAsync());
    }

    [GeneratedRegex("<script[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex ScriptPattern();
}
