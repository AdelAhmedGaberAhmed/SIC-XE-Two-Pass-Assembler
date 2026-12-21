using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>SIC/XE formats 1 to 4. Owner: Seif.</summary>
public class SicXeEncoder : IInstructionEncoder
{
    private readonly IOperandParser _operandParser;
    private readonly IRegisterTable _registers;
    private readonly IExpressionEvaluator _evaluator;

    public SicXeEncoder(
        IOperandParser operandParser,
        IRegisterTable registers,
        IExpressionEvaluator evaluator)
    {
        _operandParser = operandParser;
        _registers = registers;
        _evaluator = evaluator;
    }

    public EncodedInstruction Encode(InstructionEncodingRequest request) =>
        throw new NotImplementedException("Seif: SicXeEncoder.Encode");

    private EncodedInstruction EncodeFormat1(InstructionEncodingRequest request) =>
        throw new NotImplementedException("Seif: SicXeEncoder.EncodeFormat1");

    private EncodedInstruction EncodeFormat2(InstructionEncodingRequest request) =>
        throw new NotImplementedException("Seif: SicXeEncoder.EncodeFormat2");

    private EncodedInstruction EncodeFormat3(InstructionEncodingRequest request) =>
        throw new NotImplementedException("Seif: SicXeEncoder.EncodeFormat3");

    private EncodedInstruction EncodeFormat4(InstructionEncodingRequest request) =>
        throw new NotImplementedException("Seif: SicXeEncoder.EncodeFormat4");

    private ExpressionResult ResolveTarget(Operand operand, InstructionEncodingRequest request) =>
        throw new NotImplementedException("Seif: SicXeEncoder.ResolveTarget");

    private bool TryPcRelative(int target, int programCounter, out int displacement) =>
        throw new NotImplementedException("Seif: SicXeEncoder.TryPcRelative");

    private bool TryBaseRelative(int target, int? baseAddress, out int displacement) =>
        throw new NotImplementedException("Seif: SicXeEncoder.TryBaseRelative");

    private static (bool N, bool I) GetIndirectImmediateFlags(AddressingMode mode) =>
        throw new NotImplementedException("Seif: SicXeEncoder.GetIndirectImmediateFlags");

    private static byte[] PackFormat3(byte opcode, bool n, bool i, bool x, bool b, bool p, int displacement) =>
        throw new NotImplementedException("Seif: SicXeEncoder.PackFormat3");

    private static byte[] PackFormat4(byte opcode, bool n, bool i, bool x, int address) =>
        throw new NotImplementedException("Seif: SicXeEncoder.PackFormat4");
}
