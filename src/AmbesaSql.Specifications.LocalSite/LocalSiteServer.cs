using AmbesaSql.Specifications.LocalSite.MarkdownPages;
using Microsoft.Extensions.FileProviders;

namespace AmbesaSql.Specifications.LocalSite;

public sealed class LocalSiteServer : IAsyncDisposable
{
    private readonly WebApplication Application;

    private LocalSiteServer(WebApplication application) => Application = application;

    public string Address => Application.Urls.First();

    public static async Task<LocalSiteServer> StartAsync(string siteFolder, string address)
    {
        SiteConfiguration configuration = SiteConfiguration.Read(siteFolder);
        SiteMarkdown markdown = new(new PhysicalFileProvider(Path.GetFullPath(siteFolder)));
        SiteResponder responder = new(configuration, new SiteFiles(siteFolder, configuration), markdown);

        WebApplicationBuilder builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls(address);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);

        WebApplication application = builder.Build();
        application.Run(responder.RespondAsync);
        await application.StartAsync();
        return new LocalSiteServer(application);
    }

    public Task WaitUntilStoppedAsync() => Application.WaitForShutdownAsync();

    public ValueTask DisposeAsync() => Application.DisposeAsync();
}
