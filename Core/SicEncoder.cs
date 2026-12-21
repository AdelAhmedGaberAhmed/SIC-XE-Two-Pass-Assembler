using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>
/// Standard SIC: 8-bit opcode, 1 index bit, 15-bit direct address. Owner: Seif.
/// </summary>
public class SicEncoder : IInstructionEncoder
{
    private readonly IOperandParser _operandParser;
    private readonly IExpressionEvaluator _evaluator;

    public SicEncoder(IOperandParser operandParser, IExpressionEvaluator evaluator)
    {
        _operandParser = operandParser;
        _evaluator = evaluator;
    }

    public EncodedInstruction Encode(InstructionEncodingRequest request) =>
        throw new NotImplementedException("Seif: SicEncoder.Encode");

    private int ResolveAddress(Operand operand, InstructionEncodingRequest request) =>
        throw new NotImplementedException("Seif: SicEncoder.ResolveAddress");

    private static byte[] Pack(byte opcode, bool indexed, int address) =>
        throw new NotImplementedException("Seif: SicEncoder.Pack");
}
