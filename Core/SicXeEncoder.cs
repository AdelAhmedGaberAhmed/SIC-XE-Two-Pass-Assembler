using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>SIC/XE formats 1 to 4. Owner: Seif.</summary>
public class SicXeEncoder : IInstructionEncoder
{
    private const int MinPcDisplacement = -2048;
    private const int MaxPcDisplacement = 2047;
    private const int MaxBaseDisplacement = 4095;
    private const int MaxDirectFormat3 = 0xFFF;      // 12-bit unsigned (0..4095)
    private const int MaxFormat4Address = 0xFFFFF;   // 20-bit unsigned (0..1048575)
    private const int MinSignedFormat4 = -0x80000;   // allow small negative external offsets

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

    public EncodedInstruction Encode(InstructionEncodingRequest request)
    {
        InstructionDefinition? instruction = request.Line.Instruction;
        SourceLine source = request.Line.Source;

        if (instruction is null)
        {
            request.Diagnostics.Error(source.LineNumber, $"Missing instruction definition for '{source.Operation}'.");
            return new EncodedInstruction();
        }

        return request.Line.Format switch
        {
            1 => EncodeFormat1(request),
            2 => EncodeFormat2(request),
            3 => EncodeFormat3(request),
            4 => EncodeFormat4(request),
            _ => UnsupportedFormat(request, instruction)
        };
    }

    private static EncodedInstruction UnsupportedFormat(
        InstructionEncodingRequest request,
        InstructionDefinition instruction)
    {
        request.Diagnostics.Error(
            request.Line.Source.LineNumber,
            $"Unsupported format {request.Line.Format} for instruction '{instruction.Mnemonic}'.");
        return new EncodedInstruction();
    }

    private EncodedInstruction EncodeFormat1(InstructionEncodingRequest request)
    {
        SourceLine source = request.Line.Source;
        InstructionDefinition instruction = request.Line.Instruction!;

        if (!string.IsNullOrWhiteSpace(source.Operand))
        {
            request.Diagnostics.Error(source.LineNumber, $"Format 1 instruction '{instruction.Mnemonic}' does not take an operand.");
            return new EncodedInstruction();
        }

        return new EncodedInstruction { Bytes = [instruction.Opcode] };
    }

    private EncodedInstruction EncodeFormat2(InstructionEncodingRequest request)
    {
        SourceLine source = request.Line.Source;
        InstructionDefinition instruction = request.Line.Instruction!;

        if (string.IsNullOrWhiteSpace(source.Operand))
        {
            request.Diagnostics.Error(source.LineNumber, $"Format 2 instruction '{instruction.Mnemonic}' requires an operand.");
            return new EncodedInstruction();
        }

        IReadOnlyList<string> parts = _operandParser.SplitList(source.Operand);
        string mnemonic = instruction.Mnemonic.ToUpperInvariant();
        int r1;
        int r2 = 0;

        switch (mnemonic)
        {
            case "SVC":
                if (parts.Count != 1 || !int.TryParse(parts[0], out r1) || r1 is < 0 or > 15)
                {
                    request.Diagnostics.Error(source.LineNumber, "SVC requires an integer operand in range 0..15.");
                    return new EncodedInstruction();
                }
                break;

            case "CLEAR" or "TIXR":
                if (parts.Count != 1)
                {
                    request.Diagnostics.Error(source.LineNumber, $"{mnemonic} requires exactly one register operand.");
                    return new EncodedInstruction();
                }
                if (!_registers.TryGetNumber(parts[0], out r1))
                {
                    request.Diagnostics.Error(source.LineNumber, $"Unknown register '{parts[0]}'.");
                    return new EncodedInstruction();
                }
                break;

            case "SHIFTL" or "SHIFTR":
                if (parts.Count != 2)
                {
                    request.Diagnostics.Error(source.LineNumber, $"{mnemonic} requires a register and a shift count (r, n).");
                    return new EncodedInstruction();
                }
                if (!_registers.TryGetNumber(parts[0], out r1))
                {
                    request.Diagnostics.Error(source.LineNumber, $"Unknown register '{parts[0]}'.");
                    return new EncodedInstruction();
                }
                if (!int.TryParse(parts[1], out int shiftCount) || shiftCount is < 1 or > 16)
                {
                    request.Diagnostics.Error(source.LineNumber, $"{mnemonic} shift count must be an integer in range 1..16.");
                    return new EncodedInstruction();
                }
                r2 = shiftCount - 1;
                break;

            default:
                if (parts.Count != 2)
                {
                    request.Diagnostics.Error(source.LineNumber, $"{mnemonic} requires two register operands (r1, r2).");
                    return new EncodedInstruction();
                }
                if (!_registers.TryGetNumber(parts[0], out r1))
                {
                    request.Diagnostics.Error(source.LineNumber, $"Unknown register '{parts[0]}'.");
                    return new EncodedInstruction();
                }
                if (!_registers.TryGetNumber(parts[1], out r2))
                {
                    request.Diagnostics.Error(source.LineNumber, $"Unknown register '{parts[1]}'.");
                    return new EncodedInstruction();
                }
                break;
        }

        byte registerByte = (byte)(((r1 & 0x0F) << 4) | (r2 & 0x0F));
        return new EncodedInstruction { Bytes = [instruction.Opcode, registerByte] };
    }

    private EncodedInstruction EncodeFormat3(InstructionEncodingRequest request)
    {
        SourceLine source = request.Line.Source;
        InstructionDefinition instruction = request.Line.Instruction!;
        bool isRsub = instruction.Mnemonic.Equals("RSUB", StringComparison.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(source.Operand))
        {
            if (isRsub)
            {
                return new EncodedInstruction
                {
                    Bytes = PackFormat3(instruction.Opcode, n: true, i: true, x: false, b: false, p: false, displacement: 0)
                };
            }

            request.Diagnostics.Error(source.LineNumber, $"Instruction '{instruction.Mnemonic}' requires an operand.");
            return new EncodedInstruction();
        }

        if (isRsub)
        {
            request.Diagnostics.Error(source.LineNumber, "RSUB does not take an operand.");
            return new EncodedInstruction();
        }

        Operand operand = _operandParser.Parse(source.Operand);
        (bool n, bool i) = GetIndirectImmediateFlags(operand.Mode);
        bool x = !operand.IsLiteral && operand.IsIndexed;

        if (x && operand.Mode != AddressingMode.Simple)
        {
            request.Diagnostics.Error(source.LineNumber, "Indexed addressing (,X) cannot be combined with '#' or '@' addressing.");
            return new EncodedInstruction();
        }

        ExpressionResult target;
        try
        {
            target = ResolveTarget(operand, request);
        }
        catch (ExpressionException ex)
        {
            request.Diagnostics.Error(source.LineNumber, ex.Message);
            return new EncodedInstruction();
        }

        switch (target.Type)
        {
            case ExpressionType.External:
                request.Diagnostics.Error(
                    source.LineNumber,
                    $"External symbol in '{operand.Expression}' cannot use format 3; use '+{instruction.Mnemonic}'.");
                return new EncodedInstruction();

            case ExpressionType.Deferred:
                request.Diagnostics.Error(source.LineNumber, $"Unresolved expression '{operand.Expression}'.");
                return new EncodedInstruction();

            case ExpressionType.Absolute:
                if (target.Value is < 0 or > MaxDirectFormat3)
                {
                    request.Diagnostics.Error(
                        source.LineNumber,
                        $"Value {target.Value} is out of range for format 3 (0..{MaxDirectFormat3}); use '+{instruction.Mnemonic}'.");
                    return new EncodedInstruction();
                }

                return new EncodedInstruction
                {
                    Bytes = PackFormat3(instruction.Opcode, n, i, x, b: false, p: false, target.Value)
                };

            case ExpressionType.Relative:
                if (TryPcRelative(target.Value, request.ProgramCounter, out int pcDisp))
                {
                    return new EncodedInstruction
                    {
                        Bytes = PackFormat3(instruction.Opcode, n, i, x, b: false, p: true, pcDisp)
                    };
                }

                if (TryBaseRelative(target.Value, request.BaseAddress, out int baseDisp))
                {
                    return new EncodedInstruction
                    {
                        Bytes = PackFormat3(instruction.Opcode, n, i, x, b: true, p: false, baseDisp)
                    };
                }

                request.Diagnostics.Error(
                    source.LineNumber,
                    $"Displacement out of range for '{operand.Expression}'; use '+{instruction.Mnemonic}'.");
                return new EncodedInstruction();

            default:
                request.Diagnostics.Error(source.LineNumber, $"Unsupported expression result type for '{operand.Expression}'.");
                return new EncodedInstruction();
        }
    }

    private EncodedInstruction EncodeFormat4(InstructionEncodingRequest request)
    {
        SourceLine source = request.Line.Source;
        InstructionDefinition instruction = request.Line.Instruction!;
        bool isRsub = instruction.Mnemonic.Equals("RSUB", StringComparison.OrdinalIgnoreCase);

        if (!instruction.Formats.Contains(4))
        {
            request.Diagnostics.Error(source.LineNumber, $"Instruction '{instruction.Mnemonic}' does not support format 4.");
            return new EncodedInstruction();
        }

        if (string.IsNullOrWhiteSpace(source.Operand))
        {
            if (isRsub)
            {
                return new EncodedInstruction
                {
                    Bytes = PackFormat4(instruction.Opcode, n: true, i: true, x: false, address: 0)
                };
            }

            request.Diagnostics.Error(source.LineNumber, $"Instruction '+{instruction.Mnemonic}' requires an operand.");
            return new EncodedInstruction();
        }

        if (isRsub)
        {
            request.Diagnostics.Error(source.LineNumber, "RSUB does not take an operand.");
            return new EncodedInstruction();
        }

        Operand operand = _operandParser.Parse(source.Operand);
        (bool n, bool i) = GetIndirectImmediateFlags(operand.Mode);
        bool x = !operand.IsLiteral && operand.IsIndexed;

        if (x && operand.Mode != AddressingMode.Simple)
        {
            request.Diagnostics.Error(source.LineNumber, "Indexed addressing (,X) cannot be combined with '#' or '@' addressing.");
            return new EncodedInstruction();
        }

        ExpressionResult target;
        try
        {
            target = ResolveTarget(operand, request);
        }
        catch (ExpressionException ex)
        {
            request.Diagnostics.Error(source.LineNumber, ex.Message);
            return new EncodedInstruction();
        }

        if (target.Type == ExpressionType.Deferred)
        {
            request.Diagnostics.Error(source.LineNumber, $"Unresolved expression '{operand.Expression}'.");
            return new EncodedInstruction();
        }

        bool validRange = target.Type == ExpressionType.External
            ? target.Value is >= MinSignedFormat4 and <= MaxFormat4Address
            : target.Value is >= 0 and <= MaxFormat4Address;

        if (!validRange)
        {
            request.Diagnostics.Error(
                source.LineNumber,
                $"Address 0x{target.Value:X} is out of range for format 4 (0x00000..0x{MaxFormat4Address:X5}).");
            return new EncodedInstruction();
        }

        var modifications = new List<ModificationRecord>();
        int modAddress = request.Line.Address - request.Section.StartAddress + 1;

        if (target.Type == ExpressionType.Relative)
        {
            if (target.Terms.Count > 0)
            {
                foreach (RelocationTerm term in target.Terms)
                {
                    modifications.Add(new ModificationRecord
                    {
                        Address = modAddress,
                        LengthInHalfBytes = 5,
                        Sign = term.Sign,
                        Symbol = term.Symbol
                    });
                }
            }
            else
            {
                modifications.Add(new ModificationRecord
                {
                    Address = modAddress,
                    LengthInHalfBytes = 5,
                    Sign = '+',
                    Symbol = request.Section.Name
                });
            }
        }
        else if (target.Type == ExpressionType.External)
        {
            foreach (RelocationTerm term in target.Terms)
            {
                modifications.Add(new ModificationRecord
                {
                    Address = modAddress,
                    LengthInHalfBytes = 5,
                    Sign = term.Sign,
                    Symbol = term.Symbol
                });
            }
        }

        return new EncodedInstruction
        {
            Bytes = PackFormat4(instruction.Opcode, n, i, x, target.Value),
            Modifications = modifications
        };
    }

    private ExpressionResult ResolveTarget(Operand operand, InstructionEncodingRequest request)
    {
        if (operand.IsLiteral)
        {
            if (!request.Section.Literals.TryGet(operand.Expression, out Literal? literal) ||
                literal?.Address is null)
            {
                throw new ExpressionException($"Undefined or unplaced literal '{operand.Expression}'.");
            }

            return new ExpressionResult
            {
                Value = literal.Address.Value,
                Type = ExpressionType.Relative,
                Terms = [new RelocationTerm(request.Section.Name, '+')]
            };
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

        return _evaluator.Evaluate(operand.Expression, context);
    }

    private bool TryPcRelative(int target, int programCounter, out int displacement)
    {
        int diff = target - programCounter;
        if (diff is >= MinPcDisplacement and <= MaxPcDisplacement)
        {
            displacement = diff;
            return true;
        }

        displacement = 0;
        return false;
    }

    private bool TryBaseRelative(int target, int? baseAddress, out int displacement)
    {
        if (baseAddress is int baseValue)
        {
            int diff = target - baseValue;
            if (diff is >= 0 and <= MaxBaseDisplacement)
            {
                displacement = diff;
                return true;
            }
        }

        displacement = 0;
        return false;
    }

    private static (bool N, bool I) GetIndirectImmediateFlags(AddressingMode mode) => mode switch
    {
        AddressingMode.Immediate => (false, true),
        AddressingMode.Indirect => (true, false),
        _ => (true, true)
    };

    private static byte[] PackFormat3(byte opcode, bool n, bool i, bool x, bool b, bool p, int displacement)
    {
        byte byte0 = (byte)((opcode & 0xFC) | (n ? 0x02 : 0) | (i ? 0x01 : 0));
        int flags = (x ? 0x08 : 0) | (b ? 0x04 : 0) | (p ? 0x02 : 0); // e = 0
        int disp = displacement & MaxDirectFormat3;

        return
        [
            byte0,
            (byte)((flags << 4) | (disp >> 8)),
            (byte)(disp & 0xFF)
        ];
    }

    private static byte[] PackFormat4(byte opcode, bool n, bool i, bool x, int address)
    {
        byte byte0 = (byte)((opcode & 0xFC) | (n ? 0x02 : 0) | (i ? 0x01 : 0));
        int flags = (x ? 0x08 : 0) | 0x01; // b = 0, p = 0, e = 1
        int addr = address & MaxFormat4Address;

        return
        [
            byte0,
            (byte)((flags << 4) | (addr >> 16)),
            (byte)((addr >> 8) & 0xFF),
            (byte)(addr & 0xFF)
        ];
    }
}
