using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Arithmetic plus relocation information. Owner: Bebo.</summary>
public class ExpressionEvaluator : IExpressionEvaluator
{
    public ExpressionResult Evaluate(string expression, ExpressionContext context) =>
        throw new NotImplementedException("Bebo: ExpressionEvaluator.Evaluate");

    private IReadOnlyList<Token> Tokenize(string expression) =>
        throw new NotImplementedException("Bebo: ExpressionEvaluator.Tokenize");

    // expression := term (('+' | '-') term)*
    private PartialValue ParseExpression(TokenCursor cursor, ExpressionContext context) =>
        throw new NotImplementedException("Bebo: ExpressionEvaluator.ParseExpression");

    // term := factor (('*' | '/') factor)*
    private PartialValue ParseTerm(TokenCursor cursor, ExpressionContext context) =>
        throw new NotImplementedException("Bebo: ExpressionEvaluator.ParseTerm");

    // factor := number | symbol | '*' | '-' factor | '(' expression ')'
    private PartialValue ParseFactor(TokenCursor cursor, ExpressionContext context) =>
        throw new NotImplementedException("Bebo: ExpressionEvaluator.ParseFactor");

    private PartialValue ResolveSymbol(string name, ExpressionContext context) =>
        throw new NotImplementedException("Bebo: ExpressionEvaluator.ResolveSymbol");

    private static PartialValue Combine(PartialValue left, PartialValue right, char operation) =>
        throw new NotImplementedException("Bebo: ExpressionEvaluator.Combine");

    private static ExpressionResult Classify(PartialValue value, ExpressionContext context) =>
        throw new NotImplementedException("Bebo: ExpressionEvaluator.Classify");

    private enum TokenType { Number, Symbol, Plus, Minus, Star, Slash, LeftParen, RightParen }

    private sealed record Token(TokenType Type, string Text);

    private sealed class TokenCursor
    {
        private readonly IReadOnlyList<Token> _tokens;
#pragma warning disable CS0169 // used once implemented
        private int _position;
#pragma warning restore CS0169

        public TokenCursor(IReadOnlyList<Token> tokens) => _tokens = tokens;

        public Token? Peek() =>
            throw new NotImplementedException("Bebo: TokenCursor.Peek");

        public Token Next() =>
            throw new NotImplementedException("Bebo: TokenCursor.Next");
    }

    /// <summary>
    /// A value while it is being computed. LocalCount is the number of relative local
    /// symbols added minus the number subtracted. Externals maps name to coefficient.
    /// </summary>
    private sealed record PartialValue(
        int Value,
        int LocalCount,
        IReadOnlyDictionary<string, int> Externals,
        bool IsDeferred);
}
