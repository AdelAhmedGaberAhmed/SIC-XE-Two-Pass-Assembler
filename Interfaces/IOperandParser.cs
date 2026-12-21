using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IOperandParser
{
    Operand Parse(string operandText);

    IReadOnlyList<string> SplitList(string operandText);
}
