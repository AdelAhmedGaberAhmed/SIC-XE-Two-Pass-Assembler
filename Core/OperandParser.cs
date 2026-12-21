using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Owner: Engy.</summary>
public class OperandParser : IOperandParser
{
    public Operand Parse(string operandText) =>
        throw new NotImplementedException("Engy: OperandParser.Parse");

    public IReadOnlyList<string> SplitList(string operandText) =>
        throw new NotImplementedException("Engy: OperandParser.SplitList");

    private static AddressingMode GetMode(string operandText) =>
        throw new NotImplementedException("Engy: OperandParser.GetMode");

    private static bool HasIndex(string operandText) =>
        throw new NotImplementedException("Engy: OperandParser.HasIndex");
}
