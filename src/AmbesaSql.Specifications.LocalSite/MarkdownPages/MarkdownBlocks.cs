using System.Text;

namespace AmbesaSql.Specifications.LocalSite.MarkdownPages;

/// <summary>The blocks already written, each one at the level of its list.</summary>
internal sealed class MarkdownBlocks
{
    private const int SHORTEST_FENCE = 3;

    private readonly StringBuilder Written = new();
    private readonly Stack<int> NextNumbers = new();
    private string Marker = string.Empty;
    private bool LastIsItem;

    /// <summary>A section always starts at the margin, whatever list its heading was in.</summary>
    public void Section(int level, string title, string address)
    {
        Marker = string.Empty;
        Separate(isItem: false);
        Written.Append(new string('#', level)).Append(' ').Append(title).Append('\n').Append('<').Append(address).Append('>');
    }

    public void Heading(int level, string title) => Paragraph(NextNumbers.Count > 0 ? $"**{title}**" : $"{new string('#', level)} {title}");

    public void Paragraph(string text)
    {
        if (text.Length > 0)
        {
            Write([text], isItem: Marker.Length > 0);
        }
    }

    public void Code(string code, string kind)
    {
        string text = code.ReplaceLineEndings("\n").Trim('\n').TrimEnd();
        string fence = new('`', Math.Max(SHORTEST_FENCE, LongestFenceIn(text) + 1));
        Write([fence + kind, .. text.Split('\n'), fence], isItem: false);
    }

    public void Row(IReadOnlyList<string> cells, bool isHeader)
    {
        string row = $"| {string.Join(" | ", cells)} |";
        if (isHeader)
        {
            Write([row, $"|{string.Concat(cells.Select(_ => "---|"))}"], isItem: false);
        }
        else
        {
            Written.Append('\n').Append(Indentation()).Append(row);
        }
    }

    public void StartList(bool isOrdered) => NextNumbers.Push(isOrdered ? 1 : 0);

    public void EndList()
    {
        Marker = string.Empty;
        NextNumbers.TryPop(out int _);
        LastIsItem = LastIsItem && NextNumbers.Count > 0;
    }

    public void StartItem()
    {
        int number = NextNumbers.TryPop(out int next) ? next : 0;
        Marker = number == 0 ? "- " : $"{number}. ";
        NextNumbers.Push(number == 0 ? 0 : number + 1);
    }

    public override string ToString() => Written.ToString();

    private void Write(IReadOnlyList<string> lines, bool isItem)
    {
        string indentation = Indentation();
        string firstIndentation = Marker.Length > 0 ? indentation[..^2] + Marker : indentation;
        Separate(isItem);
        Written.Append(firstIndentation).Append(lines[0]);
        foreach (string line in lines.Skip(1))
        {
            Written.Append('\n').Append(line.Length > 0 ? indentation : string.Empty).Append(line);
        }

        Marker = string.Empty;
        LastIsItem = isItem;
    }

    private string Indentation() => new(' ', NextNumbers.Count * 2);

    private void Separate(bool isItem)
    {
        if (Written.Length > 0)
        {
            Written.Append(isItem && LastIsItem ? "\n" : "\n\n");
        }

        LastIsItem = isItem;
    }

    private static int LongestFenceIn(string text) =>
        text.Split('\n').Select(line => line.TrimStart()).Select(line => line.Length - line.TrimStart('`').Length).Append(0).Max();
}
