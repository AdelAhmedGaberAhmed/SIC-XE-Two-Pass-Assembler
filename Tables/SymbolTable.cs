using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Tables;

/// <summary>One per control section. Owner: Evronia.</summary>
public class SymbolTable : ISymbolTable
{
    private readonly Dictionary<string, Symbol> _symbols = new(StringComparer.OrdinalIgnoreCase);

    public bool TryAdd(Symbol symbol) =>
        throw new NotImplementedException("Evronia: SymbolTable.TryAdd");

    public bool TryGet(string name, out Symbol? symbol) =>
        throw new NotImplementedException("Evronia: SymbolTable.TryGet");

    public IReadOnlyCollection<Symbol> GetAll() =>
        throw new NotImplementedException("Evronia: SymbolTable.GetAll");

    private static bool IsValidName(string name) =>
        throw new NotImplementedException("Evronia: SymbolTable.IsValidName");
}
