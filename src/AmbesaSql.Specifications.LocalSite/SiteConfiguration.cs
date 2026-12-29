using System.Text.Json;

namespace AmbesaSql.Specifications.LocalSite;

public sealed class SiteConfiguration
{
    public const string FILE_NAME = "staticwebapp.config.json";

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public List<SiteRoute> Routes { get; init; } = [];

    public Dictionary<string, string> GlobalHeaders { get; init; } = [];

    public Dictionary<string, string> MimeTypes { get; init; } = [];

    public static SiteConfiguration Read(string siteFolder)
    {
        string json = File.ReadAllText(Path.Combine(siteFolder, FILE_NAME));
        return JsonSerializer.Deserialize<SiteConfiguration>(json, Options)
            ?? throw new InvalidDataException($"{FILE_NAME} is empty.");
    }
}
