using System.Net;
using System.Text.RegularExpressions;

namespace AmbesaSql.Specifications.Tests;

public sealed partial class FooterTests(RunningSite site) : IClassFixture<RunningSite>
{
    private const string START = "<footer";
    private const string END = "</footer>";
    private const int MAXIMUM_CONFIGURATION_BYTES = 20 * 1024;

    [Fact]
    public async Task Every_page_of_a_language_has_the_same_footer()
    {
        List<string> english = await FootersOfAsync(SitePages.English.Append("/404.html"));
        List<string> spanish = await FootersOfAsync(SitePages.English.Select(SitePages.SpanishOf));

        Assert.Single(english.Distinct());
        Assert.Single(spanish.Distinct());
    }

    [Fact]
    public async Task Both_languages_link_to_the_same_places_in_the_same_order()
    {
        string english = (await FootersOfAsync(["/"])).Single();
        string spanish = (await FootersOfAsync(["/es/"])).Single();

        Assert.Equal(SitePages.LinksOf(english), SitePages.LinksOf(spanish).Select(EnglishOf));
    }

    [Theory]
    [InlineData("/", "footer-en.txt")]
    [InlineData("/es/", "footer-es.txt")]
    public async Task The_footer_has_every_group_and_every_link(string home, string expectedFile)
    {
        string footer = (await FootersOfAsync([home])).Single();
        List<string> found = [];
        foreach (Match match in TitleOrLink().Matches(footer))
        {
            string text = WebUtility.HtmlDecode(match.Groups["text"].Value);
            string address = match.Groups["address"].Value;
            found.Add(address.Length == 0 ? text : $"{text} > {await DestinationOfAsync(address)}");
        }

        Assert.Equal(await File.ReadAllLinesAsync(Path.Combine(AppContext.BaseDirectory, expectedFile)), found);
    }

    [Theory]
    [InlineData("/", "https://ambesasql.com/docs/search")]
    [InlineData("/es/", "https://ambesasql.com/es/docs/buscar")]
    public async Task The_footer_has_the_search_box_of_its_language_and_it_can_be_sent(string home, string search)
    {
        HttpResponseMessage response = await site.Client.GetAsync(home);

        Assert.Contains($"<form class=\"site-search\" action=\"{search}\" method=\"get\" role=\"search\">", (await FootersOfAsync([home])).Single());
        Assert.Contains("form-action https://ambesasql.com;", response.Headers.GetValues("Content-Security-Policy").Single());
    }

    [Fact]
    public void The_configuration_is_within_the_limit_of_Azure()
    {
        FileInfo configuration = new(Path.Combine(site.Folders.Site, "staticwebapp.config.json"));

        Assert.InRange(configuration.Length, 1, MAXIMUM_CONFIGURATION_BYTES);
    }

    private static string EnglishOf(string link) => link.StartsWith("/es/", StringComparison.Ordinal) ? link[3..] : link;

    [GeneratedRegex("<(?:h2 class=\"site-footer-title\"|a href=\"(?<address>[^\"]*)\")>(?<text>[^<]*)</")]
    private static partial Regex TitleOrLink();

    private async Task<string> DestinationOfAsync(string address)
    {
        HttpResponseMessage response = await site.Client.GetAsync(address);
        return response.Headers.Location?.OriginalString ?? SitePages.PUBLIC_ADDRESS + address;
    }

    private async Task<List<string>> FootersOfAsync(IEnumerable<string> paths)
    {
        List<string> footers = [];
        foreach (string path in paths)
        {
            string html = await site.Client.GetStringAsync(path);
            footers.Add(html[html.IndexOf(START, StringComparison.Ordinal)..html.IndexOf(END, StringComparison.Ordinal)]);
        }

        return footers;
    }
}
