using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Tables;

/// <summary>One per control section. Owner: Engy. Used by Evronia and Seif.</summary>
public class LiteralTable : ILiteralTable
{
    private readonly List<Literal> _literals = [];
    private readonly IConstantParser _constantParser;

    public LiteralTable(IConstantParser constantParser)
    {
        _constantParser = constantParser;
    }

    public Literal Add(string literalText, int lineNumber) =>
        throw new NotImplementedException("Engy: LiteralTable.Add");

    public bool TryGet(string literalText, out Literal? literal) =>
        throw new NotImplementedException("Engy: LiteralTable.TryGet");

    public IReadOnlyList<Literal> GetPending() =>
        throw new NotImplementedException("Engy: LiteralTable.GetPending");

    public void Place(Literal literal, int address, int blockNumber) =>
        throw new NotImplementedException("Engy: LiteralTable.Place");

    public IReadOnlyCollection<Literal> GetAll() =>
        throw new NotImplementedException("Engy: LiteralTable.GetAll");

    private byte[] GetLiteralBytes(string literalText) =>
        throw new NotImplementedException("Engy: LiteralTable.GetLiteralBytes");
}
