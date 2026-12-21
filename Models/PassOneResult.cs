namespace SicXeAssembler.Models;

public sealed class PassOneResult
{
    public InstructionSetType InstructionSet { get; init; }
    public IReadOnlyList<ControlSection> Sections { get; init; } = [];
}
