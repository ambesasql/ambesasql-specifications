using AmbesaSql.Specifications.LocalSite.MarkdownPages;

namespace AmbesaSql.Specifications.LocalSite;

public sealed class SiteResponder(SiteConfiguration configuration, SiteFiles files, SiteMarkdown markdown)
{
    public async Task RespondAsync(HttpContext context)
    {
        string path = context.Request.Path.Value ?? "/";
        SiteRoute? route = configuration.Routes.FirstOrDefault(candidate => candidate.Matches(path));
        WriteHeaders(context.Response, configuration.GlobalHeaders);

        if (route?.Redirect is not null)
        {
            context.Response.StatusCode = route.StatusCode ?? StatusCodes.Status302Found;
            context.Response.Headers.Location = route.Redirect;
        }
        else if (MarkdownFile.Paths.Contains(path))
        {
            context.Response.ContentType = files.ContentTypeOf(path);
            await context.Response.WriteAsync(markdown.Compose()[path]);
        }
        else
        {
            WriteHeaders(context.Response, route?.Headers ?? []);
            string? file = route?.StatusCode == StatusCodes.Status404NotFound ? null : files.Find(path);
            await SendAsync(context.Response, file);
        }
    }

    private static void WriteHeaders(HttpResponse response, Dictionary<string, string> headers)
    {
        foreach (KeyValuePair<string, string> header in headers)
        {
            response.Headers[header.Key] = header.Value;
        }
    }

    private async Task SendAsync(HttpResponse response, string? file)
    {
        string servedFile = file ?? files.NotFoundPage;
        response.StatusCode = file is null ? StatusCodes.Status404NotFound : StatusCodes.Status200OK;
        response.ContentType = files.ContentTypeOf(servedFile);
        await response.SendFileAsync(servedFile);
    }
}
