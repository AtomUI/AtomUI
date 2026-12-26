namespace AtomUI.Build.Tasks.Registration;

internal enum Native8Format
{
    Elf,
    MachO,
    Pe
}

/// <summary>
/// Checks the ILC export file before linking and again when verifying the linked executable.
/// </summary>
internal static class Native8Exports
{
    internal static bool HasSingleReceipt(string[] lines, string symbol, Native8Format format)
    {
        switch (format)
        {
            case Native8Format.MachO:
                return lines.Count(line => line == "_" + symbol) == 1;
            case Native8Format.Pe:
                return lines.Length >= 2 && lines[0] == "EXPORTS" &&
                       lines.Count(line => line.Trim() == symbol + " DATA") == 1;
            case Native8Format.Elf:
                // ILC8 writes a version script on Linux. Only the global block exports symbols.
                if (lines.Length < 5 || lines[0] != "V1.0 {" || lines[1].Trim() != "global: _init; _fini;" ||
                    lines[^2].Trim() != "local: *;" || lines[^1].Trim() != "};")
                {
                    return false;
                }
                var entry = symbol + ";";
                var count = 0;
                for (var i = 2; i < lines.Length - 2; i++)
                {
                    var line = lines[i].Trim();
                    if (line.Contains(':') || !line.EndsWith(';'))
                    {
                        return false;
                    }
                    if (line == entry)
                    {
                        count++;
                    }
                }
                return count == 1;
            default:
                throw new InvalidDataException("Unknown native export format.");
        }
    }
}
