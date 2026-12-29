using System.Text.Json;

namespace AmbesaSql.Specifications.LocalSite;

public static class PrintedPages
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static Dictionary<string, string> Read(string file) =>
        JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? [];

    public static void Write(string file, Dictionary<string, string> hashByPdf) =>
        File.WriteAllText(file, JsonSerializer.Serialize(hashByPdf, Options).ReplaceLineEndings("\n") + "\n");
}
