namespace SicXeAssembler.Models;

public sealed class InstructionEncodingRequest
{
    public required IntermediateLine Line { get; init; }
    public required ControlSection Section { get; init; }
    /// <summary>Address of the NEXT instruction, used for PC-relative.</summary>
    public int ProgramCounter { get; init; }
    /// <summary>Null when BASE is not active.</summary>
    public int? BaseAddress { get; init; }
    public required DiagnosticBag Diagnostics { get; init; }
}

public sealed class EncodedInstruction
{
    public byte[] Bytes { get; init; } = [];
    public IReadOnlyList<ModificationRecord> Modifications { get; init; } = [];
}
