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

    public IReadOnlyList<SourceLine> Parse(
    IReadOnlyList<string> textLines,
    DiagnosticBag diagnostics)
{
    var sourceLines = new List<SourceLine>();

    for (int i = 0; i < textLines.Count; i++)
    {
        SourceLine line = ParseLine(textLines[i], i + 1, diagnostics);
        sourceLines.Add(line);
    }

    return sourceLines;
}

    private SourceLine ParseLine(string text, int lineNumber, DiagnosticBag diagnostics)
{
    string normalizedText = NormalizeQuotes(text);

    var (code, comment) = SplitComment(normalizedText);

    IReadOnlyList<string> tokens = Tokenize(code);

    if (tokens.Count == 0)
    {
        return new SourceLine
        {
            LineNumber = lineNumber,
            RawText = text,
            Comment = comment
        };
    }

    string? label = null;
    string? operation;
    string? operand = null;

    int operationIndex = 0;

    bool startsWithWhitespace =
        !string.IsNullOrEmpty(text) && char.IsWhiteSpace(text[0]);

    if (!startsWithWhitespace &&
        tokens.Count >= 2 &&
        IsOperation(tokens[1]))
    {
        label = tokens[0];
        operationIndex = 1;
        operation = tokens[1];
    }
    else if (IsOperation(tokens[0]))
    {
        operation = tokens[0];
    }
    else if (startsWithWhitespace)
    {
        operation = tokens[0];
        diagnostics.Error(lineNumber, $"Unknown operation '{operation}'.");
    }
    else
{
    label = tokens[0];

    if (tokens.Count >= 2)
    {
        operation = tokens[1];
        operationIndex = 1;

        diagnostics.Error(lineNumber, $"Unknown operation '{operation}'.");
    }
    else
    {
        operation = null;

        diagnostics.Error(lineNumber, "Unknown operation ''.");
    }
}

    bool isExtended = operation?.StartsWith("+") == true;

    if (isExtended)
        operation = operation![1..];

    if (operation != null)
        operation = operation.ToUpperInvariant();

    if (operationIndex + 1 < tokens.Count)
    {
        operand = JoinOperand(tokens.Skip(operationIndex + 1).ToList());
    }

    return new SourceLine
    {
        LineNumber = lineNumber,
        RawText = text,
        Label = label,
        Operation = operation,
        IsExtended = isExtended,
        Operand = operand,
        Comment = comment
    };
}

    private static string NormalizeQuotes(string text)
{
    return text
        .Replace('‘', '\'')
        .Replace('’', '\'')
        .Replace('\u0091', '\'')
        .Replace('\u0092', '\'');
}

private static (string Code, string? Comment) SplitComment(string text)
{
    bool insideQuotes = false;

    for (int i = 0; i < text.Length; i++)
    {
        if (text[i] == '\'')
        {
            insideQuotes = !insideQuotes;
        }
        else if (text[i] == '.' && !insideQuotes)
        {
            return (
                text[..i].TrimEnd(),
                text[i..].Trim()
            );
        }
    }

    return (text.TrimEnd(), null);
}

private static IReadOnlyList<string> Tokenize(string code)
{
    var tokens = new List<string>();
    var currentToken = new System.Text.StringBuilder();

    bool insideQuotes = false;

    foreach (char character in code)
    {
        if (character == '\'')
        {
            insideQuotes = !insideQuotes;
            currentToken.Append(character);
        }
        else if (char.IsWhiteSpace(character) && !insideQuotes)
        {
            if (currentToken.Length > 0)
            {
                tokens.Add(currentToken.ToString());
                currentToken.Clear();
            }
        }
        else
        {
            currentToken.Append(character);
        }
    }

    if (currentToken.Length > 0)
    {
        tokens.Add(currentToken.ToString());
    }

    return tokens;
}

private bool IsOperation(string token)
{
    if (string.IsNullOrWhiteSpace(token))
        return false;

    string operation = token.StartsWith("+")
        ? token[1..]
        : token;

    return _opcodeTable.TryGet(operation, out _) ||
           _directiveTable.IsDirective(operation);
}

private static string? JoinOperand(IReadOnlyList<string> operandTokens)
{
    if (operandTokens.Count == 0)
        return null;

    return string.Join("", operandTokens);
}
}
