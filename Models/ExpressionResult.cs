namespace SicXeAssembler.Models;

public enum ExpressionType
{
    Absolute,
    Relative,
    External,   // contains at least one EXTREF symbol
    Deferred    // cannot be computed yet (symbols in different blocks during Pass 1)
}

/// <summary>One thing the loader must add or subtract.</summary>
/// <param name="Symbol">Section name for local relocation, or the external symbol.</param>
/// <param name="Sign">'+' or '-'.</param>
public sealed record RelocationTerm(string Symbol, char Sign);

public sealed class ExpressionResult
{
    public int Value { get; init; }
    public ExpressionType Type { get; init; }
    public IReadOnlyList<RelocationTerm> Terms { get; init; } = [];
}
