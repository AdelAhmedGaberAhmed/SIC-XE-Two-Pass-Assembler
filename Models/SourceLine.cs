namespace SicXeAssembler.Models;

/// <summary>One line of the .asm file after parsing.</summary>
public sealed class SourceLine
{
    public int LineNumber { get; init; }
    public string RawText { get; init; } = "";
    public string? Label { get; init; }

    /// <summary>Mnemonic or directive, upper case, WITHOUT the '+' prefix.</summary>
    public string? Operation { get; init; }

    /// <summary>True when the mnemonic was written with '+' (format 4).</summary>
    public bool IsExtended { get; init; }

    /// <summary>Operand with spaces around commas removed: "TABLE, X" becomes "TABLE,X".</summary>
    public string? Operand { get; init; }

    public string? Comment { get; init; }

    public bool IsCommentOrBlank => Operation is null;
}
