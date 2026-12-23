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

   public Literal Add(string literalText, int lineNumber)
{
    if (TryGet(literalText, out Literal? existing))
        return existing!;

    var literal = new Literal
    {
        Text = literalText,
        Value = GetLiteralBytes(literalText),
        LineNumber = lineNumber
    };

    _literals.Add(literal);

    return literal;
}

    public bool TryGet(string literalText, out Literal? literal)
{
    literal = _literals.FirstOrDefault(
        item => item.Text.Equals(literalText, StringComparison.OrdinalIgnoreCase));

    return literal != null;
}

    public IReadOnlyList<Literal> GetPending()
{
    return _literals
        .Where(literal => literal.Address == null)
        .ToList();
}

   public void Place(Literal literal, int address, int blockNumber)
{
    literal.Address = address;
    literal.BlockNumber = blockNumber;
}

    public IReadOnlyCollection<Literal> GetAll()
{
    return _literals.AsReadOnly();
}

    public byte[] GetLiteralBytes(string literalText)
{
    if (string.IsNullOrWhiteSpace(literalText) || literalText[0] != '=')
        throw new FormatException("Invalid literal format.");

    string constantText = literalText[1..];

    return _constantParser.ToBytes(constantText);
}
}
