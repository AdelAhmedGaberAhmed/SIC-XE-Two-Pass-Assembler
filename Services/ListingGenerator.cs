using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Services;

/// <summary>Listing file and symbol table file. Owner: Aya.</summary>
public class ListingGenerator : IListingGenerator
{
    public IReadOnlyList<string> GenerateListing(AssemblyResult result) =>
        throw new NotImplementedException("Aya: ListingGenerator.GenerateListing");

    public IReadOnlyList<string> GenerateSymbolTable(AssemblyResult result) =>
        throw new NotImplementedException("Aya: ListingGenerator.GenerateSymbolTable");

    private static string FormatHeader(ControlSection section) =>
        throw new NotImplementedException("Aya: ListingGenerator.FormatHeader");

    private static string FormatLine(IntermediateLine line, bool showBlockNumber) =>
        throw new NotImplementedException("Aya: ListingGenerator.FormatLine");

    private static string FormatObjectCode(byte[]? objectCode) =>
        throw new NotImplementedException("Aya: ListingGenerator.FormatObjectCode");

    private static string FormatSymbol(Symbol symbol) =>
        throw new NotImplementedException("Aya: ListingGenerator.FormatSymbol");
}
