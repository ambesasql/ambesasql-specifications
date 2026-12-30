using AmbesaSql.Specifications.LocalSite;
using AmbesaSql.Specifications.LocalSite.MarkdownPages;

const string LOCAL_ADDRESS = "https://localhost:7172";
const string WRITE_MARKDOWN = "markdown";

RepositoryFolders folders = RepositoryFolders.Find(AppContext.BaseDirectory);

if (args.Contains("print"))
{
    await using LocalSiteServer server = await LocalSiteServer.StartAsync(folders.Site, "https://127.0.0.1:0");
    await new SpecificationPrinter(folders, server.Address).PrintAllAsync();
}
else if (args.Contains("footer"))
{
    new FooterCopy(folders.Site).WriteAll();
    Console.WriteLine("Every page has the footer of the home page of its language.");
}
else if (args is [WRITE_MARKDOWN, string publishedFolder])
{
    SiteMarkdown.WriteIn(publishedFolder);
    Console.WriteLine($"The pages of {publishedFolder} are written in Markdown too.");
}
else
{
    await using LocalSiteServer server = await LocalSiteServer.StartAsync(folders.Site, LOCAL_ADDRESS);
    Console.WriteLine($"The site is at {server.Address}. Press Ctrl+C to stop it.");
    await server.WaitUntilStoppedAsync();
}
