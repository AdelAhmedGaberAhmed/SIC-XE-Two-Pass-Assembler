using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>
/// Standard SIC: 8-bit opcode, 1 index bit, 15-bit direct address. Owner: Seif.
/// </summary>
public class SicEncoder : IInstructionEncoder
{
    private const int MaxAddress = 0x7FFF; // 15-bit unsigned address (0..32767)

    private readonly IOperandParser _operandParser;
    private readonly IExpressionEvaluator _evaluator;

    public SicEncoder(IOperandParser operandParser, IExpressionEvaluator evaluator)
    {
        _operandParser = operandParser;
        _evaluator = evaluator;
    }

    public EncodedInstruction Encode(InstructionEncodingRequest request)
    {
        IntermediateLine line = request.Line;
        SourceLine source = line.Source;
        InstructionDefinition? instruction = line.Instruction;

        if (instruction is null)
        {
            request.Diagnostics.Error(source.LineNumber, $"Missing instruction definition for '{source.Operation}'.");
            return new EncodedInstruction();
        }

        if (source.IsExtended || line.Format == 4)
        {
            request.Diagnostics.Error(source.LineNumber, $"Format 4 ('+{instruction.Mnemonic}') is not supported in SIC mode.");
            return new EncodedInstruction();
        }

        if (line.Format is 1 or 2 || !instruction.Formats.Contains(3))
        {
            request.Diagnostics.Error(source.LineNumber, $"Instruction '{instruction.Mnemonic}' is not supported in SIC mode.");
            return new EncodedInstruction();
        }

        if (string.IsNullOrWhiteSpace(source.Operand))
        {
            if (instruction.Mnemonic.Equals("RSUB", StringComparison.OrdinalIgnoreCase))
            {
                return new EncodedInstruction { Bytes = Pack(instruction.Opcode, false, 0) };
            }

            request.Diagnostics.Error(source.LineNumber, $"Instruction '{instruction.Mnemonic}' requires an operand.");
            return new EncodedInstruction();
        }

        if (instruction.Mnemonic.Equals("RSUB", StringComparison.OrdinalIgnoreCase))
        {
            request.Diagnostics.Error(source.LineNumber, "RSUB does not take an operand.");
            return new EncodedInstruction();
        }

        Operand operand = _operandParser.Parse(source.Operand);

        if (operand.Mode == AddressingMode.Immediate)
        {
            request.Diagnostics.Error(source.LineNumber, "Immediate addressing (#) is not supported in SIC mode.");
            return new EncodedInstruction();
        }

        if (operand.Mode == AddressingMode.Indirect)
        {
            request.Diagnostics.Error(source.LineNumber, "Indirect addressing (@) is not supported in SIC mode.");
            return new EncodedInstruction();
        }

        bool indexed = !operand.IsLiteral && operand.IsIndexed;

        int address;
        try
        {
            address = ResolveAddress(operand, request);
        }
        catch (ExpressionException ex)
        {
            request.Diagnostics.Error(source.LineNumber, ex.Message);
            return new EncodedInstruction();
        }

        if (address is < 0 or > MaxAddress)
        {
            request.Diagnostics.Error(
                source.LineNumber,
                $"Address 0x{address:X} is out of range for SIC (0x0000..0x{MaxAddress:X4}).");
            return new EncodedInstruction();
        }

        // Standard SIC never emits modification records.
        return new EncodedInstruction
        {
            Bytes = Pack(instruction.Opcode, indexed, address)
        };
    }

    private int ResolveAddress(Operand operand, InstructionEncodingRequest request)
    {
        if (operand.IsLiteral)
        {
            if (!request.Section.Literals.TryGet(operand.Expression, out Literal? literal) ||
                literal?.Address is null)
            {
                throw new ExpressionException($"Undefined or unplaced literal '{operand.Expression}'.");
            }

            return literal.Address.Value;
        }

        if (string.IsNullOrWhiteSpace(operand.Expression))
        {
            throw new ExpressionException("Missing operand expression.");
        }

        var context = new ExpressionContext
        {
            Section = request.Section,
            CurrentAddress = request.Line.Address,
            CurrentBlockNumber = request.Line.BlockNumber,
            LineNumber = request.Line.Source.LineNumber,
            AddressesAreFinal = true
        };

        ExpressionResult result = _evaluator.Evaluate(operand.Expression, context);

        if (result.Type == ExpressionType.External)
        {
            throw new ExpressionException(
                $"External symbol in '{operand.Expression}' is not supported in SIC mode.");
        }

        if (result.Type == ExpressionType.Deferred)
        {
            throw new ExpressionException($"Unresolved expression '{operand.Expression}'.");
        }

        return result.Value;
    }

    private static byte[] Pack(byte opcode, bool indexed, int address)
    {
        int addressField = (indexed ? 0x8000 : 0) | (address & MaxAddress);
        return
        [
            opcode,
            (byte)(addressField >> 8),
            (byte)(addressField & 0xFF)
        ];
    }
}
