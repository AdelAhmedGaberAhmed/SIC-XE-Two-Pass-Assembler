namespace SicXeAssembler.Models;

public sealed class AssemblyResult
{
    public InstructionSetType InstructionSet { get; init; }
    public IReadOnlyList<ControlSection> Sections { get; init; } = [];
    public required DiagnosticBag Diagnostics { get; init; }

    /// <summary>One object program per control section. Empty when there are errors.</summary>
    public IReadOnlyList<ObjectProgram> ObjectPrograms { get; set; } = [];

    public bool Success => !Diagnostics.HasErrors;
}
