using System.Text;

namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>The text of one block, with its emphasis, its code and its links. A section title is plain.</summary>
internal sealed class InlineMarkdown
{
    private readonly StringBuilder Written = new();
    private int CodeStart = -1;
    private int LinkStart = -1;
    private string LinkAddress = string.Empty;

    public bool IsPlain { get; set; }

    public void Text(string text)
    {
        foreach (char character in text)
        {
            if (!char.IsWhiteSpace(character))
            {
                Written.Append(character);
            }
            else if (Written.Length > 0 && Written[^1] != ' ')
            {
                Written.Append(' ');
            }
        }
    }

    public void Mark(string mark)
    {
        if (!IsPlain)
        {
            Written.Append(mark);
        }
    }

    public void StartOrEndCode()
    {
        if (CodeStart < 0)
        {
            CodeStart = Written.Length;
        }
        else
        {
            string code = Written.ToString(CodeStart, Written.Length - CodeStart).Trim();
            string mark = code.Contains('`') ? "`` " : "`";
            if (!IsPlain && code.Length > 0)
            {
                Written.Length = CodeStart;
                Written.Append(mark).Append(code).Append(mark.Length > 1 ? " ``" : mark);
            }

            CodeStart = -1;
        }
    }

    public void StartLink(string address)
    {
        LinkStart = Written.Length;
        LinkAddress = address;
    }

    /// <summary>A link that had blocks inside is already written without its address, which goes after them.</summary>
    public void EndLink()
    {
        string text = LinkStart < 0 ? string.Empty : Written.ToString(LinkStart, Written.Length - LinkStart).Trim();
        if (!IsPlain && LinkAddress.Length > 0 && (LinkStart < 0 || text.Length > 0))
        {
            Written.Length = Math.Max(LinkStart, 0);
            Written.Append(text.Length > 0 ? $"[{text}]({LinkAddress})" : $"<{LinkAddress}>");
        }

        LinkStart = -1;
        LinkAddress = string.Empty;
    }

    public string Take()
    {
        string text = Written.ToString().Trim();
        Written.Clear();
        CodeStart = -1;
        LinkStart = -1;
        return text;
    }
}
