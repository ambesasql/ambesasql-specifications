namespace AmbesaSql.Specifications.LocalSite;

/// <summary>Every page has the help block and the footer of the home page of its language: all that follows its content.</summary>
public sealed class FooterCopy(string siteFolder)
{
    private const string START = "</main>";
    private const string END = "</footer>";
    private const string HOME_PAGE = "index.html";

    public void WriteAll()
    {
        WriteIn(siteFolder);
        WriteIn(Path.Combine(siteFolder, "es"));
    }

    private static void WriteIn(string folder)
    {
        string footer = Split(File.ReadAllText(Path.Combine(folder, HOME_PAGE)))[1];
        foreach (string file in Directory.GetFiles(folder, "*.html").Where(file => Path.GetFileName(file) != HOME_PAGE))
        {
            string[] page = Split(File.ReadAllText(file));
            File.WriteAllText(file, page[0] + footer + page[2]);
        }
    }

    private static string[] Split(string html)
    {
        int start = html.IndexOf(START, StringComparison.Ordinal);
        int end = html.IndexOf(END, StringComparison.Ordinal);
        if (start < 0 || end < start)
        {
            throw new InvalidDataException($"The page has no {START}: {html[..Math.Min(html.Length, 200)]}");
        }

        return [html[..start], html[start..end], html[end..]];
    }
}
