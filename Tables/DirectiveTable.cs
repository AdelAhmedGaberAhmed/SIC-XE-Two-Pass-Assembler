using SicXeAssembler.Interfaces;

namespace SicXeAssembler.Tables;

/// <summary>Owner: Engy.</summary>
public class DirectiveTable : IDirectiveTable
{
    private static readonly HashSet<string> Directives = new(StringComparer.OrdinalIgnoreCase)
    {
        "START", "END", "BYTE", "WORD", "RESB", "RESW", "EQU",
        "BASE", "NOBASE", "LTORG", "USE", "CSECT", "EXTDEF", "EXTREF"
    };

    public bool IsDirective(string name) =>
        throw new NotImplementedException("Engy: DirectiveTable.IsDirective");
}
