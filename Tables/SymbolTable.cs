using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Tables;

/// <summary>One per control section. Owner: Evronia.</summary>
public class SymbolTable : ISymbolTable
{
    private readonly Dictionary<string, Symbol> _symbols = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<Symbol> _ordered = [];

    public bool TryAdd(Symbol symbol)
    {
        if (!IsValidName(symbol.Name) || !_symbols.TryAdd(symbol.Name, symbol))
            return false;

        _ordered.Add(symbol);
        return true;
    }

    public bool TryGet(string name, out Symbol? symbol) =>
        _symbols.TryGetValue(name, out symbol);

    public IReadOnlyCollection<Symbol> GetAll() => _ordered;

    private static bool IsValidName(string name) =>
        name.Length > 0
        && char.IsLetter(name[0])
        && name.All(c => char.IsLetterOrDigit(c) || c == '_');
}