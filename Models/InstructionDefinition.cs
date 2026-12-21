namespace SicXeAssembler.Models;

/// <summary>One row of SIC.json / SICXE.json.</summary>
public sealed class InstructionDefinition
{
    public string Mnemonic { get; init; } = "";
    public byte Opcode { get; init; }
    public IReadOnlyList<int> Formats { get; init; } = [];
}
