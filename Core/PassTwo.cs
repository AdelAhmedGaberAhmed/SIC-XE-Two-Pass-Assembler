using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Generates the object code of every line. Owner: Seif.</summary>
public class PassTwo : IPassTwo
{
    private readonly IInstructionEncoder _encoder;
    private readonly IExpressionEvaluator _evaluator;
    private readonly IConstantParser _constantParser;
#pragma warning disable CS0169 // used once implemented
    private int? _baseAddress;
#pragma warning restore CS0169

    public PassTwo(
        IInstructionEncoder encoder,
        IExpressionEvaluator evaluator,
        IConstantParser constantParser)
    {
        _encoder = encoder;
        _evaluator = evaluator;
        _constantParser = constantParser;
    }

    public AssemblyResult Run(PassOneResult passOne, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Seif: PassTwo.Run");

    private void ProcessSection(ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Seif: PassTwo.ProcessSection");

    private void EncodeInstructionLine(IntermediateLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Seif: PassTwo.EncodeInstructionLine");

    private void EncodeByte(IntermediateLine line, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Seif: PassTwo.EncodeByte");

    private void EncodeWord(IntermediateLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Seif: PassTwo.EncodeWord");

    private void EncodeLiteral(IntermediateLine line, ControlSection section) =>
        throw new NotImplementedException("Seif: PassTwo.EncodeLiteral");

    private void SetBase(IntermediateLine line, ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Seif: PassTwo.SetBase");

    private void ClearBase() =>
        throw new NotImplementedException("Seif: PassTwo.ClearBase");

    private void CheckExternalDefinitions(ControlSection section, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Seif: PassTwo.CheckExternalDefinitions");
}
