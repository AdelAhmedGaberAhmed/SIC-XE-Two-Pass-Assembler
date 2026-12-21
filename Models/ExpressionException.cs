namespace SicXeAssembler.Models;

/// <summary>
/// Thrown by the expression evaluator (undefined symbol, bad syntax, illegal relocation).
/// The caller catches it and adds it to the DiagnosticBag with the line number.
/// </summary>
public sealed class ExpressionException(string message) : Exception(message);
