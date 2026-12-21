namespace SicXeAssembler.Models;

public enum AddressingMode
{
    Simple,     // LDA VALUE
    Immediate,  // LDA #100
    Indirect    // LDA @VALUE
}

/// <summary>Operand of a format 3 / 4 instruction, split into its parts.</summary>
public sealed class Operand
{
    public AddressingMode Mode { get; init; }
    public bool IsIndexed { get; init; }
    public bool IsLiteral { get; init; }

    /// <summary>The operand without '#', '@' and ',X'. Example: "LISTB+4".</summary>
    public string Expression { get; init; } = "";
}
