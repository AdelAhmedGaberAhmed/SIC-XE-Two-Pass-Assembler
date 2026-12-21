using SicXeAssembler.Core;
using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;
using SicXeAssembler.Services;
using SicXeAssembler.Tables;

// Usage:  dotnet run                      (asks for everything)
//         dotnet run -- 2 Input/sum.asm   (1 = SIC, 2 = SIC/XE)

const string OutputFolder = "Output";

IFileManager fileManager = new FileManager();
IListingGenerator listingGenerator = new ListingGenerator();

Console.WriteLine("================================");
Console.WriteLine("     SIC / SIC/XE ASSEMBLER");
Console.WriteLine("================================");

// ---------- INPUT ----------
InstructionSetType instructionSet = ReadInstructionSet(args);
string sourcePath = ReadSourcePath(args);
ShowSource(sourcePath);

// ---------- ASSEMBLE ----------
try
{
    IAssembler assembler = BuildAssembler(instructionSet, fileManager);
    AssemblyResult result = assembler.Assemble(sourcePath, instructionSet);

    // ---------- OUTPUT ----------
    ShowResult(result, listingGenerator);
    SaveResult(result, listingGenerator, fileManager);
    return result.Success ? 0 : 1;
}
catch (NotImplementedException ex)
{
    Console.WriteLine();
    Console.WriteLine($"Not implemented yet -> {ex.Message}");
    return 2;
}

static InstructionSetType ReadInstructionSet(string[] args)
{
    string? choice = args.Length > 0 ? args[0] : null;

    while (true)
    {
        if (choice is null)
        {
            Console.WriteLine();
            Console.WriteLine("Select Instruction Set:");
            Console.WriteLine("1. SIC");
            Console.WriteLine("2. SIC/XE");
            Console.Write("Choice: ");
            choice = Console.ReadLine() ?? Quit();
        }

        switch (choice.Trim())
        {
            case "1": return InstructionSetType.Sic;
            case "2": return InstructionSetType.SicXe;
        }

        Console.WriteLine("Invalid choice. Enter 1 or 2.");
        choice = null;
    }
}

static string ReadSourcePath(string[] args)
{
    string? path = args.Length > 1 ? args[1] : null;

    while (true)
    {
        if (path is null)
        {
            Console.WriteLine();
            Console.Write("Enter assembly source file path: ");
            path = Console.ReadLine() ?? Quit();
        }

        path = path.Trim().Trim('"');

        if (File.Exists(path))
        {
            return path;
        }

        Console.WriteLine($"File not found: {path}");
        path = null;
    }
}

// Ends the program when there is no more console input.
static string Quit()
{
    Environment.Exit(1);
    return "";
}

static void ShowSource(string path)
{
    Console.WriteLine();
    Console.WriteLine($"----- INPUT: {path} -----");

    int lineNumber = 1;
    foreach (string line in File.ReadLines(path))
    {
        Console.WriteLine($"{lineNumber++,3}  {line}");
    }
}

static IAssembler BuildAssembler(InstructionSetType instructionSet, IFileManager fileManager)
{
    // Shared data and helpers
    IOpcodeTable opcodes = new OpcodeTable();
    IDirectiveTable directives = new DirectiveTable();
    IRegisterTable registers = new RegisterTable();
    IOperandParser operandParser = new OperandParser();
    IConstantParser constantParser = new ConstantParser();
    IExpressionEvaluator evaluator = new ExpressionEvaluator();

    // SIC and SIC/XE differ in how an instruction is encoded
    IInstructionEncoder encoder = instructionSet == InstructionSetType.Sic
        ? new SicEncoder(operandParser, evaluator)
        : new SicXeEncoder(operandParser, registers, evaluator);

    return new Assembler(
        opcodes,
        fileManager,
        new SourceParser(opcodes, directives),
        new PassOne(opcodes, operandParser, constantParser, evaluator),
        new PassTwo(encoder, evaluator, constantParser),
        new ObjectProgramGenerator());
}

static void ShowResult(AssemblyResult result, IListingGenerator listingGenerator)
{
    PrintBlock("SYMBOL TABLE", listingGenerator.GenerateSymbolTable(result));
    PrintBlock("LISTING", listingGenerator.GenerateListing(result));
    PrintBlock("OBJECT PROGRAM", GetRecordLines(result));
    PrintBlock("MESSAGES", result.Diagnostics.Items.Select(d => d.ToString()));
}

static void SaveResult(AssemblyResult result, IListingGenerator listingGenerator, IFileManager fileManager)
{
    string objectFile = Path.Combine(OutputFolder, "output.obj");

    fileManager.WriteLines(Path.Combine(OutputFolder, "output.lst"), listingGenerator.GenerateListing(result));
    fileManager.WriteLines(Path.Combine(OutputFolder, "symbols.txt"), listingGenerator.GenerateSymbolTable(result));

    if (result.Success)
    {
        fileManager.WriteLines(objectFile, GetRecordLines(result));
    }
    else
    {
        // Never leave the object program of an older run next to a failed one.
        fileManager.DeleteIfExists(objectFile);
    }

    Console.WriteLine();
    Console.WriteLine($"Output files written to: {Path.GetFullPath(OutputFolder)}");
}

static IEnumerable<string> GetRecordLines(AssemblyResult result) =>
    result.ObjectPrograms
        .SelectMany(program => program.Records)
        .Select(record => record.ToRecordString());

static void PrintBlock(string title, IEnumerable<string> lines)
{
    Console.WriteLine();
    Console.WriteLine($"----- {title} -----");

    foreach (string line in lines)
    {
        Console.WriteLine(line);
    }
}
