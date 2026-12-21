namespace SicXeAssembler.Models;

/// <summary>One block created by the USE directive. Block 0 is the default block.</summary>
public sealed class ProgramBlock
{
    public string Name { get; init; } = "";
    public int Number { get; init; }
    public int LocationCounter { get; set; }
    public int StartAddress { get; set; }
    public int Length { get; set; }
}
