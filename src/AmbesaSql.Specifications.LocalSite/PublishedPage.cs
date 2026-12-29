namespace AmbesaSql.Specifications.LocalSite;

public sealed record PublishedPage(string Path, string PdfName)
{
    public static IReadOnlyList<PublishedPage> All { get; } =
    [
        new("/protocol", "ambesasql-protocol-1-en.pdf"),
        new("/es/protocol", "ambesasql-protocol-1-es.pdf"),
        new("/password", "ambesasql-password-1-en.pdf"),
        new("/es/password", "ambesasql-password-1-es.pdf"),
    ];

    public string FileIn(string siteFolder) => System.IO.Path.Combine(siteFolder, Path.TrimStart('/') + ".html");
}
