using System.Diagnostics;

namespace AmbesaSql.Specifications.LocalSite;

public sealed class SpecificationPrinter(RepositoryFolders folders, string siteAddress)
{
    private const string PUBLIC_HOST = "specifications.ambesasql.com";
    private static readonly TimeSpan PrintLimit = TimeSpan.FromSeconds(60);

    public async Task PrintAllAsync()
    {
        string edge = FindEdge();
        await Task.WhenAll(PublishedPage.All.Select(page => PrintAsync(edge, page.Path, Path.Combine(folders.Pdf, page.PdfName))));

        Dictionary<string, string> hashByPdf = [];
        foreach (PublishedPage page in PublishedPage.All)
        {
            string pdf = Path.Combine(folders.Pdf, page.PdfName);
            hashByPdf[page.PdfName] = ArticleHash.Of(page.FileIn(folders.Site));
            Console.WriteLine($"{page.PdfName}: {new FileInfo(pdf).Length} bytes");
        }

        PrintedPages.Write(folders.PrintedPagesFile, hashByPdf);
    }

    private static string FindEdge()
    {
        string[] programFolders =
        [
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
        ];

        return programFolders
            .Select(folder => Path.Combine(folder, "Microsoft", "Edge", "Application", "msedge.exe"))
            .FirstOrDefault(File.Exists)
            ?? throw new FileNotFoundException("Microsoft Edge was not found.");
    }

    private async Task PrintAsync(string edge, string path, string pdf)
    {
        string temporaryFolder = Directory.CreateTempSubdirectory("edge-pdf-").FullName;
        string printedFile = Path.Combine(temporaryFolder, "printed.pdf");
        ProcessStartInfo start = new(edge)
        {
            ArgumentList =
            {
                "--headless",
                "--disable-gpu",
                "--accept-lang=en-US",
                "--no-pdf-header-footer",
                $"--user-data-dir={Path.Combine(temporaryFolder, "profile")}",
                $"--host-resolver-rules=MAP {PUBLIC_HOST} {new Uri(siteAddress).Authority}",
                "--ignore-certificate-errors",
                $"--print-to-pdf={printedFile}",
                $"https://{PUBLIC_HOST}{path}",
            },
            RedirectStandardError = true,
            RedirectStandardOutput = true,
        };

        using Process process = Process.Start(start) ?? throw new InvalidOperationException("Microsoft Edge did not start.");
        using CancellationTokenSource limit = new(PrintLimit);
        await process.WaitForExitAsync(limit.Token);
        await WaitForFileAsync(printedFile, limit.Token);
        File.Copy(printedFile, pdf, overwrite: true);
        RemoveFolder(temporaryFolder);
    }

    private static async Task WaitForFileAsync(string file, CancellationToken cancellationToken)
    {
        long previousLength = -1;
        long length = 0;
        while (length == 0 || length != previousLength)
        {
            previousLength = length;
            await Task.Delay(500, cancellationToken);
            length = File.Exists(file) ? new FileInfo(file).Length : 0;
        }
    }

    private static void RemoveFolder(string folder)
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Edge still uses {folder}; it can be deleted later.");
        }
    }
}
