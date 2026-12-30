using System.IO;

namespace AtomUI.Generator;

/// <summary>
/// Reads one pipe table per control or semantic part. A global table uses its subheading
/// as a design section. The caller matches the full group heading against compiled symbols.
/// </summary>
internal sealed record DesignRoleMarkdown(int Line, string Group, string Section, string? Part,
    string[] Columns, string[] Cells)
{
    internal string? this[string column]
    {
        get
        {
            var index = Array.IndexOf(Columns, column);
            return index < 0 || Cells[index].Length == 0 ? null : Cells[index];
        }
    }

    internal static IEnumerable<DesignRoleMarkdown> Read(string text)
    {
        using var reader = new StringReader(text);
        var line = 1;
        InvalidDataException Error(string message) => new($"Design token role table, line {line}: {message}");
        if (reader.ReadLine()?.StartsWith("# ", StringComparison.Ordinal) != true)
        {
            throw Error("expected a document title.");
        }

        string? group = null;
        string? heading = null;
        string[]? columns = null;
        var hasRows = false;
        while (reader.ReadLine() is { } raw)
        {
            line++;
            var value = raw.Trim();
            if (value.Length == 0)
            {
                continue;
            }
            if (value.StartsWith("## ", StringComparison.Ordinal))
            {
                if (group != null && !hasRows)
                {
                    throw Error("the previous group has no rows.");
                }
                group = value.Substring(3);
                heading = null;
                columns = null;
                hasRows = false;
                continue;
            }
            if (group == null)
            {
                throw Error("expected a control and token set, for example '## Select (SelectToken)'.");
            }
            if (value.StartsWith("### ", StringComparison.Ordinal))
            {
                if (!hasRows && (heading != null || columns != null))
                {
                    throw Error("the previous table has no rows.");
                }
                heading = value.Substring(4);
                columns = null;
                hasRows = false;
                continue;
            }
            var global = group.StartsWith("Global (", StringComparison.Ordinal);
            if (global && heading == null)
            {
                throw Error("a global table needs a section heading.");
            }
            var cells = Split(value);
            if (columns == null)
            {
                columns = cells;
                if (!columns.Contains("Role") || columns.Distinct().Count() != columns.Length ||
                    columns.Any(c => c is not ("Token" or "Role" or "State" or "Unit" or "Setter" or "Paired setter"
                        or "Owner condition" or "Part condition" or "Style state" or "When true" or "When false")))
                {
                    throw Error("use known column names only, with one Role column and no duplicates.");
                }
                line++;
                var separator = Split(reader.ReadLine()?.Trim() ?? "");
                if (separator.Length != columns.Length || separator.Any(s => s.Length < 3 || s.Trim('-').Length != 0))
                {
                    throw Error("expected one --- separator per column.");
                }
                continue;
            }
            if (cells.Length != columns.Length || cells[Array.IndexOf(columns, "Role")].Length == 0)
            {
                throw Error("expected a role and one cell per column.");
            }
            hasRows = true;
            yield return new DesignRoleMarkdown(line, group, global ? heading! : "components", global ? null : heading, columns, cells);
        }
        if (!hasRows)
        {
            throw Error("expected a non-empty design token role table.");
        }

        string[] Split(string row)
        {
            if (row.Length < 3 || row[0] != '|' || row[row.Length - 1] != '|')
            {
                throw Error("expected a Markdown table row enclosed in pipes.");
            }
            return row.Substring(1, row.Length - 2).Split('|').Select(cell => cell.Trim()).ToArray();
        }
    }
}
