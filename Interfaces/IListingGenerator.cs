using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IListingGenerator
{
    IReadOnlyList<string> GenerateListing(AssemblyResult result);

    IReadOnlyList<string> GenerateSymbolTable(AssemblyResult result);
}
