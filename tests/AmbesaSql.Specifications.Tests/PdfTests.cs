using AmbesaSql.Specifications.LocalSite;

namespace AmbesaSql.Specifications.Tests;

public sealed class PdfTests(RunningSite site) : IClassFixture<RunningSite>
{
    public static TheoryData<string, string> PdfByPage()
    {
        TheoryData<string, string> pdfs = [];
        foreach (PublishedPage page in PublishedPage.All)
        {
            pdfs.Add(page.Path, page.PdfName);
        }

        return pdfs;
    }

    [Theory]
    [MemberData(nameof(PdfByPage))]
    public async Task The_pdf_is_the_one_of_its_page(string path, string pdfName)
    {
        string html = await site.Client.GetStringAsync(path);
        HttpResponseMessage response = await site.Client.GetAsync("/pdf/" + pdfName);
        byte[] pdf = await response.Content.ReadAsByteArrayAsync();
        string printedHash = PrintedPages.Read(site.Folders.PrintedPagesFile)[pdfName];

        Assert.Contains($"href=\"/pdf/{pdfName}\"", html);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("%PDF"u8.ToArray(), pdf.Take(4).ToArray());
        Assert.True(printedHash == ArticleHash.Of(new PublishedPage(path, pdfName).FileIn(site.Folders.Site)),
            $"{path} changed after printing {pdfName}: run the project AmbesaSql.Specifications.LocalSite with the argument print.");
    }

    [Fact]
    public void There_is_no_pdf_without_its_page()
    {
        IEnumerable<string> files = Directory.GetFiles(site.Folders.Pdf).Select(file => Path.GetFileName(file)).Order();

        Assert.Equal(PublishedPage.All.Select(page => page.PdfName).Order(), files);
    }
}
