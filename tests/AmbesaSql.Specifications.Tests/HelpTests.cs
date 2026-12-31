using System.Net;

namespace AmbesaSql.Specifications.Tests;

public sealed class HelpTests(RunningSite site) : IClassFixture<RunningSite>
{
    public static TheoryData<string> Pages() => new([.. SitePages.All, "/404.html"]);

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Every_page_offers_help_and_the_premium_request_after_its_content(string page)
    {
        string language = page.StartsWith("/es/", StringComparison.Ordinal) ? "/es" : string.Empty;
        string html = await site.Client.GetStringAsync(page);
        string help = html[html.IndexOf("</main>", StringComparison.Ordinal)..html.IndexOf("<footer", StringComparison.Ordinal)];

        Assert.Contains($"href=\"{language}/to/ambesasql/ask-for-help\"", help);
        Assert.Contains($"href=\"{language}/to/ambesasql/premium-support\"", help);
    }

    [Theory]
    [InlineData("/to/ambesasql/ask-for-help", "https://ambesasql.com/contact?topic=Support")]
    [InlineData("/es/to/ambesasql/ask-for-help", "https://ambesasql.com/es/contacto?topic=Support")]
    [InlineData("/to/ambesasql/premium-support", "https://ambesasql.com/premium-support")]
    [InlineData("/es/to/ambesasql/premium-support", "https://ambesasql.com/es/soporte-premium")]
    public async Task The_help_goes_to_the_page_of_its_language(string address, string destination)
    {
        HttpResponseMessage response = await site.Client.GetAsync(address);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(destination, response.Headers.Location?.OriginalString);
    }
}
