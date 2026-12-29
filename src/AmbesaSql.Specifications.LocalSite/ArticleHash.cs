using System.Security.Cryptography;
using System.Text;

namespace AmbesaSql.Specifications.LocalSite;

public static class ArticleHash
{
    private const string START = "<div class=\"specification\">";
    private const string END = "<nav class=\"documentation-pager\"";

    public static string Of(string pageFile)
    {
        string html = File.ReadAllText(pageFile).ReplaceLineEndings("\n");
        int start = html.IndexOf(START, StringComparison.Ordinal);
        int end = html.IndexOf(END, StringComparison.Ordinal);
        if (start < 0 || end < start)
        {
            throw new InvalidDataException($"{pageFile} has no specification.");
        }

        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(html[start..end])));
    }
}
