using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Runs the pipeline in order. Owner: Aya.</summary>
public class Assembler : IAssembler
{
    private readonly IOpcodeTable _opcodeTable;
    private readonly IFileManager _fileManager;
    private readonly ISourceParser _parser;
    private readonly IPassOne _passOne;
    private readonly IPassTwo _passTwo;
    private readonly IObjectProgramGenerator _objectProgramGenerator;

    public Assembler(
        IOpcodeTable opcodeTable,
        IFileManager fileManager,
        ISourceParser parser,
        IPassOne passOne,
        IPassTwo passTwo,
        IObjectProgramGenerator objectProgramGenerator)
    {
        _opcodeTable = opcodeTable;
        _fileManager = fileManager;
        _parser = parser;
        _passOne = passOne;
        _passTwo = passTwo;
        _objectProgramGenerator = objectProgramGenerator;
    }

    // This method only connects the modules. All the real work is inside them.
    public AssemblyResult Assemble(string sourcePath, InstructionSetType instructionSet)
    {
        var diagnostics = new DiagnosticBag();

        // 1. Data first: the parser needs the mnemonics.
        _opcodeTable.Load(GetInstructionSetPath(instructionSet));

        // 2. Text to SourceLine.
        var textLines = _fileManager.ReadSource(sourcePath);

        if (!textLines.Any(line => !string.IsNullOrWhiteSpace(line)))
        {
            diagnostics.Error(0, "Source file is empty.");

            return new AssemblyResult
            {
                InstructionSet = instructionSet,
                Diagnostics = diagnostics
            };
        }

        var lines = _parser.Parse(textLines, diagnostics);

        // 3. Pass 1 and Pass 2.
        var passOne = _passOne.Run(lines, instructionSet, diagnostics);
        var result = _passTwo.Run(passOne, diagnostics);

        // 4. H/D/R/T/M/E records, only for a program without errors.
        if (result.Success)
        {
            result.ObjectPrograms = _objectProgramGenerator.Generate(result);
        }

        return result;
    }

    private static string GetInstructionSetPath(InstructionSetType instructionSet)
    {
        var fileName = instructionSet switch
        {
            InstructionSetType.Sic => "SIC.json",
            InstructionSetType.SicXe => "SICXE.json",
            _ => throw new ArgumentException("Invalid instruction set")
        };

        return Path.Combine(AppContext.BaseDirectory, "Data", "InstructionSets", fileName);
    }
}
