using System.Text;

namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>Gathers the text of a block and writes it when the block ends, inside its list or its table.</summary>
internal sealed class MarkdownWriter
{
    private static readonly HashSet<string> Blocks =
    [
        "address", "article", "aside", "blockquote", "dd", "details", "div", "dl", "dt", "figcaption", "figure", "footer", "header", "hr", "label", "li",
        "main", "p", "section", "summary"
    ];

    private readonly MarkdownBlocks Output = new();
    private readonly InlineMarkdown Inline = new();
    private readonly List<string> Row = [];
    private bool IsInCell;
    private bool HasTableHeader;
    private int HeadingLevel;
    private string HeadingAddress = string.Empty;

    public void Text(string text) => Inline.Text(text);

    public void StartLink(string address) => Inline.StartLink(address);

    public void EndLink() => Inline.EndLink();

    /// <summary>The elements that do the same where they start and where they end.</summary>
    public void StartOrEnd(string element)
    {
        switch (element)
        {
            case "strong" or "b":
                Inline.Mark("**");
                break;
            case "em" or "i":
                Inline.Mark("*");
                break;
            case "code":
                Inline.StartOrEndCode();
                break;
            case "br":
                Inline.Text(" ");
                break;
            default:
                if (Blocks.Contains(element))
                {
                    EndBlock();
                }
                break;
        }
    }

    public void StartHeading(int level, string address)
    {
        EndBlock();
        HeadingLevel = level;
        HeadingAddress = address;
        Inline.IsPlain = address.Length > 0;
    }

    public void EndHeading()
    {
        string title = Inline.Take();
        Inline.IsPlain = false;
        if (HeadingAddress.Length > 0)
        {
            Output.Section(HeadingLevel, title, HeadingAddress);
        }
        else if (title.Length > 0)
        {
            Output.Heading(HeadingLevel, title);
        }

        HeadingAddress = string.Empty;
    }

    public void StartList(bool isOrdered)
    {
        EndBlock();
        Output.StartList(isOrdered);
    }

    public void EndList()
    {
        EndBlock();
        Output.EndList();
    }

    public void StartItem()
    {
        EndBlock();
        Output.StartItem();
    }

    public void Code(string code, string kind)
    {
        if (IsInCell)
        {
            Inline.StartOrEndCode();
            Inline.Text(code);
            Inline.StartOrEndCode();
        }
        else
        {
            EndBlock();
            Output.Code(code, kind);
        }
    }

    public void StartCell()
    {
        EndBlock();
        IsInCell = true;
    }

    public void EndCell()
    {
        IsInCell = false;
        Row.Add(Inline.Take().Replace("|", "\\|"));
    }

    public void EndRow()
    {
        Output.Row(Row, isHeader: !HasTableHeader);
        HasTableHeader = true;
        Row.Clear();
    }

    public void EndTable() => HasTableHeader = false;

    public string Finish()
    {
        EndBlock();
        return Output.ToString();
    }

    private void EndBlock()
    {
        if (IsInCell)
        {
            Inline.Text(" ");
        }
        else
        {
            Output.Paragraph(Inline.Take());
        }
    }
}
