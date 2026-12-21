using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IPassOne
{
    PassOneResult Run(
        IReadOnlyList<SourceLine> lines,
        InstructionSetType instructionSet,
        DiagnosticBag diagnostics);
}
