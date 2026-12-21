using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface ISymbolTable
{
    /// <summary>False when the symbol already exists.</summary>
    bool TryAdd(Symbol symbol);

    bool TryGet(string name, out Symbol? symbol);

    IReadOnlyCollection<Symbol> GetAll();
}
