using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Owner: Engy.</summary>
public class OperandParser : IOperandParser
{
    public Operand Parse(string operandText)
{
    string text = operandText.Trim();

    bool isLiteral = text.StartsWith("=");
    bool isIndexed = HasIndex(text);

    AddressingMode mode = GetMode(text);

    string expression = text;

    if (isLiteral)
    {
        expression = text;
    }
    else
    {
        if (mode == AddressingMode.Immediate ||
            mode == AddressingMode.Indirect)
        {
            expression = expression[1..];
        }

        if (isIndexed)
        {
            expression = expression[..^2];
        }
    }

    return new Operand
    {
        Mode = mode,
        IsIndexed = isIndexed,
        IsLiteral = isLiteral,
        Expression = expression
    };
}
   public IReadOnlyList<string> SplitList(string operandText)
{
    return operandText
        .Split(',')
        .Select(item => item.Trim())
        .Where(item => !string.IsNullOrWhiteSpace(item))
        .ToList();
}

private static AddressingMode GetMode(string operandText)
{
    if (operandText.StartsWith("#"))
        return AddressingMode.Immediate;

    if (operandText.StartsWith("@"))
        return AddressingMode.Indirect;

    return AddressingMode.Simple;
}

   private static bool HasIndex(string operandText)
{
    return operandText.TrimEnd().EndsWith(",X", StringComparison.OrdinalIgnoreCase);
}
}
