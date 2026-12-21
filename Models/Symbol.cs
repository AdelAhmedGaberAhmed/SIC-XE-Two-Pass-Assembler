namespace SicXeAssembler.Models;

public enum SymbolKind
{
    Relative,
    Absolute
}

public sealed class Symbol
{
    public string Name { get; init; } = "";

    /// <summary>
    /// During Pass 1: offset inside its program block.
    /// After Pass 1: final address (section start + block start + offset).
    /// </summary>
    public int Value { get; set; }

    public int BlockNumber { get; set; }
    public SymbolKind Kind { get; set; }
    public int LineNumber { get; init; }

    /// <summary>False for an EQU that must wait until block addresses are known.</summary>
    public bool IsResolved { get; set; } = true;
}
