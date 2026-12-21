using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Addresses, symbols, literals, blocks, control sections. Owner: Evronia.</summary>
public class PassOne : IPassOne
{
    private readonly IOpcodeTable _opcodeTable;
    private readonly IOperandParser _operandParser;
    private readonly IConstantParser _constantParser;
    private readonly IExpressionEvaluator _evaluator;

    public PassOne(
        IOpcodeTable opcodeTable,
        IOperandParser operandParser,
        IConstantParser constantParser,
        IExpressionEvaluator evaluator)
    {
        _opcodeTable = opcodeTable;
        _operandParser = operandParser;
        _constantParser = constantParser;
        _evaluator = evaluator;
    }

    public PassOneResult Run(
        IReadOnlyList<SourceLine> lines,
        InstructionSetType instructionSet,
        DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.Run");

    private ControlSection CreateSection(string name, int startAddress) =>
        throw new NotImplementedException("Evronia: PassOne.CreateSection");

    private void ProcessLine(SourceLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.ProcessLine");

    private void DefineLabel(SourceLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.DefineLabel");

    private void ProcessInstruction(SourceLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.ProcessInstruction");

    private void ProcessDirective(SourceLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.ProcessDirective");

    private void ProcessEqu(SourceLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.ProcessEqu");

    private void ProcessExternalList(SourceLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.ProcessExternalList");

    private int GetStartAddress(SourceLine line, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.GetStartAddress");

    private int GetInstructionSize(SourceLine line, InstructionDefinition definition, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.GetInstructionSize");

    private int GetDataSize(SourceLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.GetDataSize");

    private void CollectLiteral(SourceLine line, ControlSection section) =>
        throw new NotImplementedException("Evronia: PassOne.CollectLiteral");

    private void PlaceLiterals(ControlSection section) =>
        throw new NotImplementedException("Evronia: PassOne.PlaceLiterals");

    private void FinishSection(ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.FinishSection");

    private void RelocateSymbolsAndLines(ControlSection section) =>
        throw new NotImplementedException("Evronia: PassOne.RelocateSymbolsAndLines");

    private void ResolveDeferredSymbols(ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Evronia: PassOne.ResolveDeferredSymbols");
}
