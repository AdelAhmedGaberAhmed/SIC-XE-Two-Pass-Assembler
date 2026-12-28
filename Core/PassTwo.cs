using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Generates the object code of every line. Owner: Seif.</summary>
public class PassTwo : IPassTwo
{
    private const int MinSignedWord = -0x800000;
    private const int MaxUnsignedWord = 0xFFFFFF;

    private readonly IInstructionEncoder _encoder;
    private readonly IExpressionEvaluator _evaluator;
    private readonly IConstantParser _constantParser;
    private InstructionSetType _instructionSet;
    private int? _baseAddress;

    public PassTwo(
        IInstructionEncoder encoder,
        IExpressionEvaluator evaluator,
        IConstantParser constantParser)
    {
        _encoder = encoder;
        _evaluator = evaluator;
        _constantParser = constantParser;
    }

    public AssemblyResult Run(PassOneResult passOne, DiagnosticBag diagnostics)
    {
        _instructionSet = passOne.InstructionSet;

        foreach (ControlSection section in passOne.Sections)
        {
            ProcessSection(section, diagnostics);
        }

        return new AssemblyResult
        {
            InstructionSet = passOne.InstructionSet,
            Sections = passOne.Sections,
            Diagnostics = diagnostics
        };
    }

    private void ProcessSection(ControlSection section, DiagnosticBag diagnostics)
    {
        ClearBase();
        CheckExternalDefinitions(section, diagnostics);

        foreach (IntermediateLine line in section.Lines)
        {
            if (line.IsLiteral)
            {
                EncodeLiteral(line, section);
                continue;
            }

            if (line.Source.IsCommentOrBlank)
            {
                continue;
            }

            if (line.Instruction is not null)
            {
                EncodeInstructionLine(line, section, diagnostics);
                continue;
            }

            switch (line.Source.Operation)
            {
                case "BYTE":
                    EncodeByte(line, diagnostics);
                    break;

                case "WORD":
                    EncodeWord(line, section, diagnostics);
                    break;

                case "BASE":
                    if (_instructionSet == InstructionSetType.SicXe)
                    {
                        SetBase(line, section, diagnostics);
                    }
                    break;

                case "NOBASE":
                    ClearBase();
                    break;
            }
        }
    }

    private void EncodeInstructionLine(IntermediateLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        var request = new InstructionEncodingRequest
        {
            Line = line,
            Section = section,
            ProgramCounter = line.Address + line.Size,
            BaseAddress = _baseAddress,
            Diagnostics = diagnostics
        };

        EncodedInstruction encoded = _encoder.Encode(request);
        line.ObjectCode = encoded.Bytes.Length > 0 ? encoded.Bytes : null;

        if (_instructionSet == InstructionSetType.SicXe && encoded.Modifications.Count > 0)
        {
            section.Modifications.AddRange(encoded.Modifications);
        }
    }

    private void EncodeByte(IntermediateLine line, DiagnosticBag diagnostics)
    {
        if (string.IsNullOrWhiteSpace(line.Source.Operand))
        {
            return;
        }

        try
        {
            line.ObjectCode = _constantParser.ToBytes(line.Source.Operand);
        }
        catch (Exception ex) when (ex is FormatException or ArgumentException)
        {
            bool alreadyReported = diagnostics.Items.Any(
                d => d.LineNumber == line.Source.LineNumber && d.Message == ex.Message);

            if (!alreadyReported)
            {
                diagnostics.Error(line.Source.LineNumber, ex.Message);
            }
        }
    }

    private void EncodeWord(IntermediateLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        if (string.IsNullOrWhiteSpace(line.Source.Operand))
        {
            return;
        }

        ExpressionResult result;
        try
        {
            result = _evaluator.Evaluate(line.Source.Operand, CreateContext(line, section));
        }
        catch (ExpressionException ex)
        {
            diagnostics.Error(line.Source.LineNumber, ex.Message);
            return;
        }

        if (result.Type == ExpressionType.Deferred)
        {
            diagnostics.Error(line.Source.LineNumber, $"Unresolved expression '{line.Source.Operand}'.");
            return;
        }

        if (result.Value is < MinSignedWord or > MaxUnsignedWord)
        {
            diagnostics.Error(
                line.Source.LineNumber,
                $"WORD value {result.Value} is out of 24-bit range ({MinSignedWord}..{MaxUnsignedWord}).");
            return;
        }

        int value = result.Value & MaxUnsignedWord;
        line.ObjectCode =
        [
            (byte)((value >> 16) & 0xFF),
            (byte)((value >> 8) & 0xFF),
            (byte)(value & 0xFF)
        ];

        if (_instructionSet == InstructionSetType.SicXe)
        {
            int modAddress = line.Address - section.StartAddress;

            foreach (RelocationTerm term in result.Terms)
            {
                section.Modifications.Add(new ModificationRecord
                {
                    Address = modAddress,
                    LengthInHalfBytes = 6,
                    Sign = term.Sign,
                    Symbol = term.Symbol
                });
            }
        }
    }

    private void EncodeLiteral(IntermediateLine line, ControlSection section)
    {
        string? literalText = line.Source.Operation;
        if (literalText is not null && section.Literals.TryGet(literalText, out Literal? literal) && literal is not null)
        {
            line.ObjectCode = literal.Value.ToArray();
        }
    }

    private void SetBase(IntermediateLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        if (string.IsNullOrWhiteSpace(line.Source.Operand))
        {
            diagnostics.Error(line.Source.LineNumber, "BASE requires an operand.");
            return;
        }

        ExpressionResult result;
        try
        {
            result = _evaluator.Evaluate(line.Source.Operand, CreateContext(line, section));
        }
        catch (ExpressionException ex)
        {
            diagnostics.Error(line.Source.LineNumber, ex.Message);
            return;
        }

        if (result.Type is ExpressionType.External or ExpressionType.Deferred)
        {
            diagnostics.Error(line.Source.LineNumber, $"Invalid BASE operand '{line.Source.Operand}'.");
            return;
        }

        _baseAddress = result.Value;
    }

    private void ClearBase() => _baseAddress = null;

    private void CheckExternalDefinitions(ControlSection section, DiagnosticBag diagnostics)
    {
        if (section.ExternalDefinitions.Count == 0)
        {
            return;
        }

        int extdefLine = section.Lines
            .FirstOrDefault(l => l.Source.Operation == "EXTDEF")?.Source.LineNumber ?? 1;

        foreach (string name in section.ExternalDefinitions)
        {
            if (!section.Symbols.TryGet(name, out _))
            {
                diagnostics.Error(
                    extdefLine,
                    $"EXTDEF symbol '{name}' is not defined in section '{section.Name}'.");
            }
        }
    }

    private static ExpressionContext CreateContext(IntermediateLine line, ControlSection section) =>
        new()
        {
            Section = section,
            CurrentAddress = line.Address,
            CurrentBlockNumber = line.BlockNumber,
            LineNumber = line.Source.LineNumber,
            AddressesAreFinal = true
        };
}
