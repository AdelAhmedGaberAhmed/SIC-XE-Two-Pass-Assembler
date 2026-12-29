using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;
using SicXeAssembler.Tables;

namespace SicXeAssembler.Core;

/// <summary>Addresses, symbols, literals, blocks, control sections. Owner: Evronia.</summary>
public class PassOne : IPassOne
{
    private readonly IOpcodeTable _opcodeTable;
    private readonly IOperandParser _operandParser;
    private readonly IConstantParser _constantParser;
    private readonly IExpressionEvaluator _evaluator;

    private InstructionSetType _instructionSet;

    // EQUs of the current section that must wait for final block addresses
    private readonly List<(Symbol Symbol, SourceLine Line)> _deferred = [];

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
        DiagnosticBag diagnostics)
    {
        _instructionSet = instructionSet;
        _deferred.Clear();

        var sections = new List<ControlSection>();
        SourceLine? first = lines.FirstOrDefault(l => !l.IsCommentOrBlank);
        SourceLine? start = first?.Operation == "START" ? first : null;
        SourceLine? end = null;

        ControlSection section = CreateSection(
            start?.Label ?? "",
            start is null ? 0 : GetStartAddress(start, diagnostics));
        sections.Add(section);

        foreach (SourceLine line in lines)
        {
            // Lines after END are kept for the listing only
            if (end is not null)
            {
                AddLine(line, section, 0);
                continue;
            }

            if (line.Operation == "CSECT" && _instructionSet == InstructionSetType.SicXe)
            {
                FinishSection(section, diagnostics);
                if (string.IsNullOrEmpty(line.Label))
                    diagnostics.Error(line.LineNumber, "CSECT needs a name");
                section = CreateSection(line.Label ?? "", 0);
                sections.Add(section);
            }

            if (line.Operation == "START" && line != start)
                diagnostics.Error(line.LineNumber, "START must be the first statement");

            ProcessLine(line, section, diagnostics);

            if (line.Operation == "END")
                end = line;
        }

        FinishSection(section, diagnostics);
        SetFirstExecutableAddress(sections[0], end, diagnostics);

        return new PassOneResult { InstructionSet = instructionSet, Sections = sections };
    }

    private ControlSection CreateSection(string name, int startAddress) =>
        new()
        {
            Name = name,
            StartAddress = startAddress,
            Symbols = new SymbolTable(),
            Literals = new LiteralTable(_constantParser),
            Blocks = new ProgramBlockTable()
        };

    private void ProcessLine(SourceLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        if (line.IsCommentOrBlank)
        {
            AddLine(line, section, 0);
            return;
        }

        DefineLabel(line, section, diagnostics);

        if (_opcodeTable.TryGet(line.Operation!, out InstructionDefinition? definition))
            ProcessInstruction(line, section, definition!, diagnostics);
        else
            ProcessDirective(line, section, diagnostics);
    }

    private static void AddLine(
        SourceLine line, ControlSection section, int size,
        InstructionDefinition? definition = null)
    {
        ProgramBlock block = section.Blocks.Current;

        section.Lines.Add(new IntermediateLine
        {
            Source = line,
            BlockNumber = block.Number,
            BlockOffset = block.LocationCounter,
            Size = size,
            Format = definition is null ? 0 : size,
            Instruction = definition
        });
    }

    private void DefineLabel(SourceLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        if (string.IsNullOrEmpty(line.Label) || line.Operation is "START" or "CSECT" or "EQU")
            return;

        ProgramBlock block = section.Blocks.Current;

        AddSymbol(new Symbol
        {
            Name = line.Label,
            Value = block.LocationCounter,
            BlockNumber = block.Number,
            Kind = SymbolKind.Relative,
            LineNumber = line.LineNumber
        }, section, diagnostics);
    }

    private static bool AddSymbol(Symbol symbol, ControlSection section, DiagnosticBag diagnostics)
    {
        if (section.Symbols.TryAdd(symbol))
            return true;

        diagnostics.Error(symbol.LineNumber, $"Duplicate or invalid symbol '{symbol.Name}'");
        return false;
    }

    private void ProcessInstruction(
        SourceLine line, ControlSection section,
        InstructionDefinition definition, DiagnosticBag diagnostics)
    {
        int size = GetInstructionSize(line, definition, diagnostics);
        CollectLiteral(line, section, diagnostics);
        AddLine(line, section, size, definition);
        section.Blocks.Advance(size);
    }

    private void ProcessDirective(SourceLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        bool isXeOnly = line.Operation is "CSECT" or "EXTDEF" or "EXTREF" or "BASE" or "NOBASE";

        if (isXeOnly && _instructionSet == InstructionSetType.Sic)
        {
            diagnostics.Error(line.LineNumber, $"{line.Operation} needs SIC/XE");
            AddLine(line, section, 0);
            return;
        }

        switch (line.Operation)
        {
            case "BYTE" or "WORD" or "RESB" or "RESW":
                int size = GetDataSize(line, section, diagnostics);
                AddLine(line, section, size);
                section.Blocks.Advance(size);
                return;

            case "USE":
                section.Blocks.Use(line.Operand);
                break;

            case "EQU":
                ProcessEqu(line, section, diagnostics);
                break;

            case "EXTDEF" or "EXTREF":
                ProcessExternalList(line, section, diagnostics);
                break;

            case "LTORG":
                AddLine(line, section, 0);
                PlaceLiterals(section);
                return;

            case "START" or "END" or "CSECT" or "BASE" or "NOBASE":
                break;

            default:
                diagnostics.Error(line.LineNumber, $"Unknown instruction '{line.Operation}'");
                break;
        }

        AddLine(line, section, 0);
    }

    private void ProcessEqu(SourceLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        if (string.IsNullOrEmpty(line.Label) || string.IsNullOrEmpty(line.Operand))
        {
            diagnostics.Error(line.LineNumber, "EQU needs a label and an operand");
            return;
        }

        ProgramBlock block = section.Blocks.Current;
        var symbol = new Symbol
        {
            Name = line.Label,
            BlockNumber = block.Number,
            LineNumber = line.LineNumber
        };

        if (line.Operand == "*")
        {
            symbol.Value = block.LocationCounter;
            symbol.Kind = SymbolKind.Relative;
        }
        else if (Evaluate(line, section, block.LocationCounter, block.Number, false, diagnostics)
                 is { } result)
        {
            if (result.Type == ExpressionType.Deferred)
            {
                symbol.IsResolved = false;
                _deferred.Add((symbol, line));
            }
            else
            {
                SetValue(symbol, result, diagnostics);
            }
        }
        else
        {
            return;
        }

        AddSymbol(symbol, section, diagnostics);
    }

    private static void SetValue(Symbol symbol, ExpressionResult result, DiagnosticBag diagnostics)
    {
        if (result.Type == ExpressionType.External)
            diagnostics.Error(symbol.LineNumber, "EQU cannot use external symbols");

        symbol.Value = result.Value;
        symbol.Kind = result.Type == ExpressionType.Relative ? SymbolKind.Relative : SymbolKind.Absolute;
        symbol.IsResolved = true;
    }

    private ExpressionResult? Evaluate(
        SourceLine line, ControlSection section, int currentAddress,
        int blockNumber, bool isFinal, DiagnosticBag diagnostics)
    {
        try
        {
            return _evaluator.Evaluate(line.Operand!, new ExpressionContext
            {
                Section = section,
                CurrentAddress = currentAddress,
                CurrentBlockNumber = blockNumber,
                LineNumber = line.LineNumber,
                AddressesAreFinal = isFinal
            });
        }
        catch (ExpressionException e)
        {
            diagnostics.Error(line.LineNumber, e.Message);
            return null;
        }
    }

    private void ProcessExternalList(SourceLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        if (string.IsNullOrEmpty(line.Operand))
        {
            diagnostics.Error(line.LineNumber, $"{line.Operation} needs names");
            return;
        }

        List<string> names = line.Operation == "EXTDEF"
            ? section.ExternalDefinitions
            : section.ExternalReferences;

        names.AddRange(_operandParser.SplitList(line.Operand));
    }

    private int GetStartAddress(SourceLine line, DiagnosticBag diagnostics)
    {
        try
        {
            return string.IsNullOrEmpty(line.Operand) ? 0 : Convert.ToInt32(line.Operand, 16);
        }
        catch (Exception e) when (e is FormatException or OverflowException or ArgumentException)
        {
            diagnostics.Error(line.LineNumber, $"Invalid START address '{line.Operand}'");
            return 0;
        }
    }

    private int GetInstructionSize(SourceLine line, InstructionDefinition definition, DiagnosticBag diagnostics)
    {
        if (line.IsExtended)
        {
            if (_instructionSet == InstructionSetType.SicXe && definition.Formats.Contains(4))
                return 4;

            diagnostics.Error(line.LineNumber, $"'{line.Operation}' cannot use format 4");
            return 3;
        }

        if (definition.Formats.Contains(1)) return 1;
        if (definition.Formats.Contains(2)) return 2;
        return 3;
    }

    private int GetDataSize(SourceLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        if (string.IsNullOrEmpty(line.Operand))
        {
            diagnostics.Error(line.LineNumber, $"{line.Operation} needs an operand");
            return 0;
        }

        if (line.Operation == "WORD")
            return 3;

        if (line.Operation == "BYTE")
        {
            try
            {
                return _constantParser.ToBytes(line.Operand).Length;
            }
            catch (Exception e) when (e is FormatException or ArgumentException)
            {
                diagnostics.Error(line.LineNumber, e.Message);
                return 0;
            }
        }

        if (!int.TryParse(line.Operand, out int count))
        {
            ProgramBlock block = section.Blocks.Current;
            ExpressionResult? result =
                Evaluate(line, section, block.LocationCounter, block.Number, false, diagnostics);

            if (result is null)
                return 0;

            count = result.Type == ExpressionType.Absolute ? result.Value : -1;
        }

        if (count < 0)
        {
            diagnostics.Error(line.LineNumber, $"Invalid size '{line.Operand}'");
            return 0;
        }

        return line.Operation == "RESW" ? 3 * count : count;
    }

    private static void CollectLiteral(SourceLine line, ControlSection section, DiagnosticBag diagnostics)
    {
        if (line.Operand is null || !line.Operand.StartsWith('='))
            return;

        try
        {
            section.Literals.Add(line.Operand, line.LineNumber);
        }
        catch (Exception e) when (e is FormatException or ArgumentException)
        {
            diagnostics.Error(line.LineNumber, e.Message);
        }
    }

    private static void PlaceLiterals(ControlSection section)
    {
        // ToList: the pending list changes while we place
        foreach (Literal literal in section.Literals.GetPending().ToList())
        {
            ProgramBlock block = section.Blocks.Current;
            var source = new SourceLine
            {
                LineNumber = literal.LineNumber,
                RawText = $"* {literal.Text}",
                Label = "*",
                Operation = literal.Text
            };

            section.Lines.Add(new IntermediateLine
            {
                Source = source,
                BlockNumber = block.Number,
                BlockOffset = block.LocationCounter,
                Size = literal.Value.Length,
                IsLiteral = true
            });

            section.Literals.Place(literal, block.LocationCounter, block.Number);
            section.Blocks.Advance(literal.Value.Length);
        }
    }

    private void FinishSection(ControlSection section, DiagnosticBag diagnostics)
    {
        PlaceLiterals(section);
        section.Length = section.Blocks.AssignStartAddresses(section.StartAddress);
        RelocateSymbolsAndLines(section);
        ResolveDeferredSymbols(section, diagnostics);
    }

    private static void RelocateSymbolsAndLines(ControlSection section)
    {
        int BlockStart(int number) => section.Blocks.Get(number).StartAddress;

        foreach (Symbol symbol in section.Symbols.GetAll())
        {
            if (symbol.IsResolved && symbol.Kind == SymbolKind.Relative)
                symbol.Value += BlockStart(symbol.BlockNumber);
        }

        foreach (Literal literal in section.Literals.GetAll())
            literal.Address += BlockStart(literal.BlockNumber);

        foreach (IntermediateLine line in section.Lines)
            line.Address = BlockStart(line.BlockNumber) + line.BlockOffset;
    }

    private void ResolveDeferredSymbols(ControlSection section, DiagnosticBag diagnostics)
    {
        foreach (var (symbol, line) in _deferred)
        {
            ProgramBlock block = section.Blocks.Get(symbol.BlockNumber);

            if (Evaluate(line, section, block.StartAddress, block.Number, true, diagnostics) is { } result)
                SetValue(symbol, result, diagnostics);
        }

        _deferred.Clear();
    }

    private static void SetFirstExecutableAddress(
        ControlSection section, SourceLine? end, DiagnosticBag diagnostics)
    {
        section.FirstExecutableAddress = section.StartAddress;

        if (string.IsNullOrEmpty(end?.Operand))
            return;

        // A symbol (label or EQU) wins; otherwise the operand may be a hex address
        if (section.Symbols.TryGet(end.Operand, out Symbol? symbol))
        {
            section.FirstExecutableAddress = symbol!.Value;
            return;
        }

        try
        {
            section.FirstExecutableAddress = Convert.ToInt32(end.Operand, 16);
        }
        catch (Exception e) when (e is FormatException or OverflowException or ArgumentException)
        {
            diagnostics.Error(end.LineNumber, $"Undefined symbol '{end.Operand}'");
        }
    }
}