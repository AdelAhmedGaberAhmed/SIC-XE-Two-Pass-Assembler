namespace SicXeAssembler.Models;

public enum DiagnosticSeverity
{
    Warning,
    Error
}

public sealed record Diagnostic(int LineNumber, DiagnosticSeverity Severity, string Message)
{
    public override string ToString() => $"Line {LineNumber}: {Severity}: {Message}";
}

/// <summary>Shared error list. Already implemented so that nobody is blocked on day 1.</summary>
public sealed class DiagnosticBag
{
    private readonly List<Diagnostic> _items = [];

    public IReadOnlyList<Diagnostic> Items => _items;
    public bool HasErrors => _items.Any(d => d.Severity == DiagnosticSeverity.Error);

    public void Error(int lineNumber, string message) =>
        _items.Add(new Diagnostic(lineNumber, DiagnosticSeverity.Error, message));

    public void Warning(int lineNumber, string message) =>
        _items.Add(new Diagnostic(lineNumber, DiagnosticSeverity.Warning, message));
}
