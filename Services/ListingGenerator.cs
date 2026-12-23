using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Services;

/// <summary>Listing file and symbol table file. Owner: Aya.</summary>
public class ListingGenerator : IListingGenerator
{
    public IReadOnlyList<string> GenerateListing(AssemblyResult result)
{
    var output = new List<string>();

    foreach (var section in result.Sections)
    {
        output.Add(FormatHeader(section));

        bool showBlockNumber = section.Blocks.GetAll().Count > 1;

        foreach (var line in section.Lines)
        {
            output.Add(FormatLine(line, showBlockNumber));

            var diagnostics = result.Diagnostics.Items
                .Where(d => d.LineNumber == line.Source.LineNumber);

            foreach (var diagnostic in diagnostics)
            {
                output.Add($"    {diagnostic}");
            }
        }

        output.Add("");
    }

    return output;
}

public IReadOnlyList<string> GenerateSymbolTable(AssemblyResult result)
{
    var output = new List<string>();

    foreach (var section in result.Sections)
    {
        output.Add($"Section: {section.Name}");
        output.Add("");

        // Symbols
        output.Add("SYMBOL TABLE");
        output.Add("Name        Address  Type");

        foreach (var symbol in section.Symbols.GetAll()
                     .OrderBy(s => s.Name))
        {
            output.Add(FormatSymbol(symbol));
        }

        output.Add("");

        // Literals
        output.Add("LITERAL TABLE");
        output.Add("Literal          Address  Object Code");

        foreach (var literal in section.Literals.GetAll()
                     .OrderBy(l => l.Address))
        {
            string address = literal.Address.HasValue
                ? literal.Address.Value.ToString("X4")
                : "----";

            string objectCode = Convert.ToHexString(literal.Value);

            output.Add(
                $"{literal.Text,-17}{address,-9}{objectCode}");
        }

        output.Add("");

        // Program Blocks
        output.Add("PROGRAM BLOCKS");
        output.Add("Number  Name       Start   Length");

        foreach (var block in section.Blocks.GetAll()
                     .OrderBy(b => b.Number))
        {
            output.Add(
                $"{block.Number,-8}{block.Name,-11}" +
                $"{block.StartAddress:X4}    {block.Length:X4}");
        }

        output.Add("");
    }

    return output;
}

    private static string FormatHeader(ControlSection section)
{
    bool showBlockNumber = section.Blocks.GetAll().Count > 1;

    string header = "LOC";

    if (showBlockNumber)
        header += "  Block";

    header += "  Label  Operation  Operand  Object code";

    return $"Section: {section.Name}\n{header}";
}

    private static string FormatLine(IntermediateLine line, bool showBlockNumber)
{
    var source = line.Source;

    if (source.IsCommentOrBlank && !line.IsLiteral)
    {
        return $"      {source.RawText}";
    }

    int location = showBlockNumber ? line.BlockOffset : line.Address;
    string loc = location.ToString("X4");

    string block = showBlockNumber
        ? line.BlockNumber.ToString()
        : "";

    string label = line.IsLiteral ? "*" : source.Label ?? "";

    string operation = source.Operation ?? "";

    if (source.IsExtended)
    {
        operation = "+" + operation;
    }

    string operand = source.Operand ?? "";
    string objectCode = FormatObjectCode(line.ObjectCode);

    if (showBlockNumber)
    {
        return $"{loc,-6}{block,-7}{label,-10}{operation,-12}{operand,-15}{objectCode}";
    }

    return $"{loc,-6}{label,-10}{operation,-12}{operand,-15}{objectCode}";
}

    private static string FormatObjectCode(byte[]? objectCode)
{
    if (objectCode == null || objectCode.Length == 0)
    {
        return "";
    }

    return Convert.ToHexString(objectCode);
}

    private static string FormatSymbol(Symbol symbol)
{
    string address = symbol.Value.ToString("X4");

    string type = symbol.Kind == SymbolKind.Relative ? "R" : "A";

    return $"{symbol.Name,-12}{address,-8}{type}";
}
}
