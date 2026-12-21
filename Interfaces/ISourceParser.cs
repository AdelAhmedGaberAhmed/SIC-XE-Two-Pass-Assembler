using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface ISourceParser
{
    IReadOnlyList<SourceLine> Parse(IReadOnlyList<string> textLines, DiagnosticBag diagnostics);
}
