using AmbesaSql.Specifications.LocalSite;

namespace AmbesaSql.Specifications.Tests;

public sealed class RunningSite : IAsyncLifetime
{
    private LocalSiteServer? Server;

    public RepositoryFolders Folders { get; } = RepositoryFolders.Find(AppContext.BaseDirectory);

    public string Address => Server!.Address;

    public HttpClient Client { get; } = new(new HttpClientHandler { AllowAutoRedirect = false });

    public async Task InitializeAsync()
    {
        Server = await LocalSiteServer.StartAsync(Folders.Site, "http://127.0.0.1:0");
        Client.BaseAddress = new Uri(Server.Address);
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await Server!.DisposeAsync();
    }
}
