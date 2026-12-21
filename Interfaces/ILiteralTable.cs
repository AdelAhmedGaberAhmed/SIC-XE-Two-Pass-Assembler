using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface ILiteralTable
{
    /// <summary>Returns the existing entry when the same literal is already there.</summary>
    Literal Add(string literalText, int lineNumber);

    bool TryGet(string literalText, out Literal? literal);

    IReadOnlyList<Literal> GetPending();

    void Place(Literal literal, int address, int blockNumber);

    IReadOnlyCollection<Literal> GetAll();
}
