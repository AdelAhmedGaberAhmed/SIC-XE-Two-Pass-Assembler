namespace SicXeAssembler.Models;

/// <summary>A source line plus everything Pass 1 and Pass 2 learn about it.</summary>
public sealed class IntermediateLine
{
    public required SourceLine Source { get; init; }

    // ----- filled by Pass 1 -----
    public int BlockNumber { get; init; }
    /// <summary>Offset inside the block (the LOC column of the listing).</summary>
    public int BlockOffset { get; init; }
    /// <summary>Final address, set after program blocks are laid out.</summary>
    public int Address { get; set; }
    public int Size { get; init; }
    /// <summary>1..4 for instructions, 0 for directives.</summary>
    public int Format { get; init; }
    public InstructionDefinition? Instruction { get; init; }
    /// <summary>True for the lines Pass 1 adds where a literal pool is placed.</summary>
    public bool IsLiteral { get; init; }

    // ----- filled by Pass 2 -----
    public byte[]? ObjectCode { get; set; }
}
