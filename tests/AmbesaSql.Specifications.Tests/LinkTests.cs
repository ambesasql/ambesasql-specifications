using System.Net;

namespace AmbesaSql.Specifications.Tests;

public sealed class LinkTests(RunningSite site) : IClassFixture<RunningSite>
{
    public static TheoryData<string> Pages() => new(SitePages.All.Append("/404.html"));

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Every_link_to_this_site_leads_somewhere(string page)
    {
        string html = await site.Client.GetStringAsync(page);
        List<string> broken = [];

        foreach (string link in SitePages.LinksOf(html).Where(link => link.StartsWith('/')).Distinct())
        {
            string[] parts = link.Split('#');
            HttpResponseMessage response = await site.Client.GetAsync(parts[0]);
            string content = await response.Content.ReadAsStringAsync();
            bool answers = response.StatusCode is HttpStatusCode.OK or HttpStatusCode.Found;
            bool hasAnchor = parts.Length == 1 || content.Contains($"id=\"{parts[1]}\"", StringComparison.Ordinal);
            if (!answers || !hasAnchor)
            {
                broken.Add(link);
            }
        }

        Assert.Empty(broken);
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Links_start_at_the_root_or_are_complete(string page)
    {
        string html = await site.Client.GetStringAsync(page);

        Assert.All(SitePages.LinksOf(html), link => Assert.True(link.StartsWith('/') || link.StartsWith("https://", StringComparison.Ordinal), link));
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task The_addresses_of_the_other_sites_are_only_in_the_configuration(string page)
    {
        string html = await site.Client.GetStringAsync(page);

        Assert.DoesNotContain(SitePages.LinksOf(html), link =>
            (link.Contains("ambesasql.com", StringComparison.Ordinal) || link.Contains("sergiortizgomez.com", StringComparison.Ordinal))
            && !link.StartsWith(SitePages.PUBLIC_ADDRESS, StringComparison.Ordinal));
    }
}
