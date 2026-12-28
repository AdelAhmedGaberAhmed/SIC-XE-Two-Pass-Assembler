using SicXeAssembler.Interfaces;
using SicXeAssembler.Models;

namespace SicXeAssembler.Core;

/// <summary>Arithmetic plus relocation information. </summary>
public class ExpressionEvaluator : IExpressionEvaluator
{
    public ExpressionResult Evaluate(string expression, ExpressionContext context)
    {
        var tokens = Tokenize(expression);
        if (tokens.Count == 0)
        {
            throw new ExpressionException("Empty expression.");
        }

        var cursor = new TokenCursor(tokens);
        var value = ParseExpression(cursor, context);

        if (cursor.Peek() is { } extra)
        {
            throw new ExpressionException($"Unexpected '{extra.Text}' in expression '{expression}'.");
        }

        return Classify(value, context);
    }

    private IReadOnlyList<Token> Tokenize(string expression)
    {
        var tokens = new List<Token>();
        int i = 0;

        while (i < expression.Length)
        {
            char c = expression[i];

            if (char.IsWhiteSpace(c)) { i++; continue; }

            if (char.IsDigit(c))
            {
                int start = i;
                while (i < expression.Length && char.IsDigit(expression[i])) i++;
                tokens.Add(new Token(TokenType.Number, expression[start..i]));
                continue;
            }

            if (char.IsLetter(c) || c == '_' || c == '$')
            {
                int start = i;
                while (i < expression.Length &&
                       (char.IsLetterOrDigit(expression[i]) || expression[i] == '_' || expression[i] == '$'))
                {
                    i++;
                }
                tokens.Add(new Token(TokenType.Symbol, expression[start..i]));
                continue;
            }

            var type = c switch
            {
                '+' => TokenType.Plus,
                '-' => TokenType.Minus,
                '*' => TokenType.Star,
                '/' => TokenType.Slash,
                '(' => TokenType.LeftParen,
                ')' => TokenType.RightParen,
                _ => throw new ExpressionException($"Illegal character '{c}' in expression '{expression}'.")
            };
            tokens.Add(new Token(type, c.ToString()));
            i++;
        }

        return tokens;
    }

    // expression := term (('+' | '-') term)*
    private PartialValue ParseExpression(TokenCursor cursor, ExpressionContext context)
    {
        var left = ParseTerm(cursor, context);

        while (cursor.Peek() is { Type: TokenType.Plus or TokenType.Minus } op)
        {
            cursor.Next();
            var right = ParseTerm(cursor, context);
            left = Combine(left, right, op.Text[0]);
        }

        return left;
    }

    // term := factor (('*' | '/') factor)*
    private PartialValue ParseTerm(TokenCursor cursor, ExpressionContext context)
    {
        var left = ParseFactor(cursor, context);

        while (cursor.Peek() is { Type: TokenType.Star or TokenType.Slash } op)
        {
            cursor.Next();
            var right = ParseFactor(cursor, context);
            left = Combine(left, right, op.Text[0]);
        }

        return left;
    }

    // factor := number | symbol | '*' | '-' factor | '(' expression ')'
    private PartialValue ParseFactor(TokenCursor cursor, ExpressionContext context)
    {
        var token = cursor.Peek() ?? throw new ExpressionException("Expression ended unexpectedly.");
        cursor.Next();

        switch (token.Type)
        {
            case TokenType.Number:
                if (!int.TryParse(token.Text, out int number))
                {
                    throw new ExpressionException($"Number '{token.Text}' is too large.");
                }
                return new PartialValue(number, 0, NoExternals, false);

            case TokenType.Symbol:
                return ResolveSymbol(token.Text, context);

            case TokenType.Star:
                // In factor position '*' means "the current address": one relative symbol.
                return new PartialValue(context.CurrentAddress, 1, NoExternals, false);

            case TokenType.Plus:
                return ParseFactor(cursor, context);

            case TokenType.Minus:
                return Negate(ParseFactor(cursor, context));

            case TokenType.LeftParen:
                var inner = ParseExpression(cursor, context);
                if (cursor.Peek() is not { Type: TokenType.RightParen })
                {
                    throw new ExpressionException("Missing ')' in expression.");
                }
                cursor.Next();
                return inner;

            default:
                throw new ExpressionException($"Unexpected '{token.Text}' in expression.");
        }
    }

    private PartialValue ResolveSymbol(string name, ExpressionContext context)
    {
        // EXTREF symbols first: value 0, the loader supplies the real address.
        if (context.Section.ExternalReferences.Contains(name))
        {
            return new PartialValue(0, 0, new Dictionary<string, int> { [name] = 1 }, false);
        }

        if (!context.Section.Symbols.TryGet(name, out var symbol) || symbol is null)
        {
            throw new ExpressionException($"Undefined symbol '{name}'.");
        }

        if (symbol.Kind == SymbolKind.Absolute)
        {
            return new PartialValue(symbol.Value, 0, NoExternals, !symbol.IsResolved);
        }

        bool otherBlock = !context.AddressesAreFinal && symbol.BlockNumber != context.CurrentBlockNumber;
        return new PartialValue(symbol.Value, 1, NoExternals, otherBlock || !symbol.IsResolved);
    }

    private static PartialValue Combine(PartialValue left, PartialValue right, char operation)
    {
        bool deferred = left.IsDeferred || right.IsDeferred;

        switch (operation)
        {
            case '+':
                return new PartialValue(
                    left.Value + right.Value,
                    left.LocalCount + right.LocalCount,
                    MergeExternals(left.Externals, right.Externals, 1),
                    deferred);

            case '-':
                return new PartialValue(
                    left.Value - right.Value,
                    left.LocalCount - right.LocalCount,
                    MergeExternals(left.Externals, right.Externals, -1),
                    deferred);

            case '*':
            case '/':
                if (!IsPlainAbsolute(left) || !IsPlainAbsolute(right))
                {
                    throw new ExpressionException($"'{operation}' can only be used on absolute values.");
                }
                if (operation == '/' && right.Value == 0)
                {
                    throw new ExpressionException("Division by zero.");
                }
                int result = operation == '*' ? left.Value * right.Value : left.Value / right.Value;
                return new PartialValue(result, 0, NoExternals, deferred);

            default:
                throw new ExpressionException($"Unknown operator '{operation}'.");
        }
    }

    private static ExpressionResult Classify(PartialValue value, ExpressionContext context)
    {
        if (value.IsDeferred)
        {
            return new ExpressionResult { Value = value.Value, Type = ExpressionType.Deferred };
        }

        bool hasExternals = value.Externals.Count > 0;

        foreach (var (name, coefficient) in value.Externals)
        {
            if (coefficient is not (1 or -1))
            {
                throw new ExpressionException($"Illegal relocation: external '{name}' is used {coefficient} times.");
            }
        }

        if (value.LocalCount == 0 && !hasExternals)
        {
            return new ExpressionResult { Value = value.Value, Type = ExpressionType.Absolute };
        }

        if (value.LocalCount is not (0 or 1))
        {
            throw new ExpressionException("Illegal relocation: the expression is not absolute or a single relative value.");
        }

        var terms = new List<RelocationTerm>();
        if (value.LocalCount == 1)
        {
            terms.Add(new RelocationTerm(context.Section.Name, '+'));
        }

        foreach (var (name, coefficient) in value.Externals)
        {
            terms.Add(new RelocationTerm(name, coefficient > 0 ? '+' : '-'));
        }

        return new ExpressionResult
        {
            Value = value.Value,
            Type = hasExternals ? ExpressionType.External : ExpressionType.Relative,
            Terms = terms
        };
    }

    // ---------- helpers ----------

    private static readonly IReadOnlyDictionary<string, int> NoExternals = new Dictionary<string, int>();

    private static bool IsPlainAbsolute(PartialValue v) => v.LocalCount == 0 && v.Externals.Count == 0;

    private static PartialValue Negate(PartialValue v) =>
        new(-v.Value, -v.LocalCount, MergeExternals(NoExternals, v.Externals, -1), v.IsDeferred);

    /// <summary>left + sign * right, dropping names whose coefficient becomes 0.</summary>
    private static IReadOnlyDictionary<string, int> MergeExternals(
        IReadOnlyDictionary<string, int> left, IReadOnlyDictionary<string, int> right, int sign)
    {
        if (left.Count == 0 && right.Count == 0) return NoExternals;

        var merged = new Dictionary<string, int>(left);
        foreach (var (name, coefficient) in right)
        {
            merged[name] = merged.GetValueOrDefault(name) + sign * coefficient;
            if (merged[name] == 0) merged.Remove(name);
        }
        return merged;
    }

    private enum TokenType { Number, Symbol, Plus, Minus, Star, Slash, LeftParen, RightParen }

    private sealed record Token(TokenType Type, string Text);

    private sealed class TokenCursor
    {
        private readonly IReadOnlyList<Token> _tokens;
        private int _position;

        public TokenCursor(IReadOnlyList<Token> tokens) => _tokens = tokens;

        public Token? Peek() => _position < _tokens.Count ? _tokens[_position] : null;

        public Token Next() =>
            _position < _tokens.Count
                ? _tokens[_position++]
                : throw new ExpressionException("Expression ended unexpectedly.");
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
