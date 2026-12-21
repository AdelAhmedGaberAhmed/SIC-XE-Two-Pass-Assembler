using SicXeAssembler.Interfaces;

namespace SicXeAssembler.Models;

/// <summary>
/// Everything that belongs to one control section. A program without CSECT has exactly one.
/// Each section has its own symbols, literals, blocks and object program.
/// </summary>
public sealed class ControlSection
{
    public string Name { get; init; } = "";
    public int StartAddress { get; init; }
    public int Length { get; set; }

    /// <summary>Set only on the first section: the address for its E record.</summary>
    public int? FirstExecutableAddress { get; set; }

    public required ISymbolTable Symbols { get; init; }
    public required ILiteralTable Literals { get; init; }
    public required IProgramBlockTable Blocks { get; init; }

    public List<string> ExternalDefinitions { get; } = [];
    public List<string> ExternalReferences { get; } = [];
    public List<IntermediateLine> Lines { get; } = [];
    public List<ModificationRecord> Modifications { get; } = [];
}
