namespace SicXeAssembler.Models;

/// <summary>What the expression evaluator needs to know about the current line.</summary>
public sealed class ExpressionContext
{
    public required ControlSection Section { get; init; }
    /// <summary>The value of '*'.</summary>
    public int CurrentAddress { get; init; }
    public int CurrentBlockNumber { get; init; }
    public int LineNumber { get; init; }
    /// <summary>False during Pass 1, true once program blocks have final addresses.</summary>
    public bool AddressesAreFinal { get; init; }
}
