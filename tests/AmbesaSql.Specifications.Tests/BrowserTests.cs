using Microsoft.Playwright;

namespace AmbesaSql.Specifications.Tests;

[Trait("Category", "Browser")]
public sealed class BrowserTests(RunningSite site) : IClassFixture<RunningSite>
{
    [Theory]
    [InlineData(1280)]
    [InlineData(390)]
    public async Task Every_page_fits_the_window_and_loads_without_errors(int width)
    {
        using IPlaywright playwright = await Playwright.CreateAsync();
        await using IBrowser edge = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        IPage page = await edge.NewPageAsync(new BrowserNewPageOptions { Locale = "en-US" });
        await page.SetViewportSizeAsync(width, 900);
        List<string> problems = [];
        page.Console += (_, message) =>
        {
            if (message.Type == "error")
            {
                problems.Add(message.Text);
            }
        };

        foreach (string path in SitePages.All)
        {
            await page.GotoAsync(site.Address + path);
            int contentWidth = await page.EvaluateAsync<int>("document.documentElement.scrollWidth");
            if (contentWidth > width)
            {
                problems.Add($"{path} is {contentWidth} pixels wide");
            }
        }

        Assert.Empty(problems);
    }
}
