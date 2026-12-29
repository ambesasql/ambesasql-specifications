using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>Writes in Markdown the HTML of our own pages. A heading with an id is a section, with its address on the next line.</summary>
internal sealed partial class HtmlToMarkdown
{
    private readonly Uri PageAddress;
    private readonly MarkdownWriter Writer = new();
    private StringBuilder? Code;
    private string CodeKind = string.Empty;
    private string SkippedElement = string.Empty;
    private int SkippedDepth;

    private HtmlToMarkdown(string pageAddress) => PageAddress = new Uri(pageAddress);

    public static string Convert(string html, string pageAddress)
    {
        HtmlToMarkdown conversion = new(pageAddress);
        foreach (Match token in Token().Matches(html))
        {
            conversion.Read(token);
        }

        return conversion.Writer.Finish();
    }

    private void Read(Match token)
    {
        string element = token.Groups["element"].Value.ToLowerInvariant();
        string attributes = token.Groups["attributes"].Value;
        bool isEnd = token.Groups["end"].Success;
        if (SkippedDepth > 0)
        {
            SkippedDepth += element != SkippedElement || attributes.EndsWith('/') ? 0 : isEnd ? -1 : 1;
        }
        else if (Code is not null)
        {
            ReadCode(token, element, isEnd);
        }
        else if (token.Groups["text"].Success)
        {
            Writer.Text(WebUtility.HtmlDecode(token.Value));
        }
        else if (isEnd)
        {
            End(element);
        }
        else if (SkippedHtml.Has(element, attributes))
        {
            SkippedElement = element;
            SkippedDepth = SkippedHtml.HasNoEnd(element) || attributes.EndsWith('/') ? 0 : 1;
        }
        else
        {
            Start(element, attributes);
        }
    }

    private void ReadCode(Match token, string element, bool isEnd)
    {
        if (token.Groups["text"].Success)
        {
            Code!.Append(WebUtility.HtmlDecode(token.Value));
        }
        else if (element == "br")
        {
            Code!.Append('\n');
        }
        else if (element == "pre" && isEnd)
        {
            Writer.Code(Code!.ToString(), CodeKind);
            Code = null;
        }
    }

    private void Start(string element, string attributes)
    {
        switch (element)
        {
            case "pre":
                Code = new StringBuilder();
                CodeKind = attributes.Contains("documentation-result", StringComparison.Ordinal) ? "result" : string.Empty;
                break;
            case "h2" or "h3" or "h4" or "h5" or "h6":
                Writer.StartHeading(element[1] - '0', AddressOf(Id().Match(attributes), "#"));
                break;
            case "ul" or "ol":
                Writer.StartList(isOrdered: element == "ol");
                break;
            case "li":
                Writer.StartItem();
                break;
            case "td" or "th":
                Writer.StartCell();
                break;
            case "a":
                Writer.StartLink(AddressOf(Target().Match(attributes), string.Empty));
                break;
            default:
                Writer.StartOrEnd(element);
                break;
        }
    }

    private void End(string element)
    {
        switch (element)
        {
            case "h2" or "h3" or "h4" or "h5" or "h6":
                Writer.EndHeading();
                break;
            case "ul" or "ol":
                Writer.EndList();
                break;
            case "td" or "th":
                Writer.EndCell();
                break;
            case "tr":
                Writer.EndRow();
                break;
            case "table":
                Writer.EndTable();
                break;
            case "a":
                Writer.EndLink();
                break;
            default:
                Writer.StartOrEnd(element);
                break;
        }
    }

    private string AddressOf(Match target, string prefix) =>
        target.Success ? new Uri(PageAddress, prefix + WebUtility.HtmlDecode(target.Groups["value"].Value)).AbsoluteUri : string.Empty;

    [GeneratedRegex("<!--.*?-->|<(?:script|style)\\b.*?</(?:script|style)>|<!DOCTYPE[^>]*>|<(?<end>/)?(?<element>[a-zA-Z][a-zA-Z0-9]*)(?<attributes>(?:[^>\"']|\"[^\"]*\"|'[^']*')*)>|(?<text>[^<]+|<)", RegexOptions.Singleline)]
    private static partial Regex Token();

    [GeneratedRegex("\\bid=\"(?<value>[^\"]+)\"")]
    private static partial Regex Id();

    [GeneratedRegex("\\bhref=\"(?<value>[^\"]*)\"")]
    private static partial Regex Target();
}
