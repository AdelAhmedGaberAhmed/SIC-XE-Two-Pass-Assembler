using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Text lines to SourceLine objects. Owner: Engy.</summary>
public class SourceParser : ISourceParser
{
    private readonly IOpcodeTable _opcodeTable;
    private readonly IDirectiveTable _directiveTable;

    public SourceParser(IOpcodeTable opcodeTable, IDirectiveTable directiveTable)
    {
        _opcodeTable = opcodeTable;
        _directiveTable = directiveTable;
    }

    public IReadOnlyList<SourceLine> Parse(IReadOnlyList<string> textLines, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Engy: SourceParser.Parse");

    private SourceLine ParseLine(string text, int lineNumber, DiagnosticBag diagnostics) =>
        throw new NotImplementedException("Engy: SourceParser.ParseLine");

    private static string NormalizeQuotes(string text) =>
        throw new NotImplementedException("Engy: SourceParser.NormalizeQuotes");

    private static (string Code, string? Comment) SplitComment(string text) =>
        throw new NotImplementedException("Engy: SourceParser.SplitComment");

    private static IReadOnlyList<string> Tokenize(string code) =>
        throw new NotImplementedException("Engy: SourceParser.Tokenize");

    private bool IsOperation(string token) =>
        throw new NotImplementedException("Engy: SourceParser.IsOperation");

    private static string? JoinOperand(IReadOnlyList<string> operandTokens) =>
        throw new NotImplementedException("Engy: SourceParser.JoinOperand");
}
