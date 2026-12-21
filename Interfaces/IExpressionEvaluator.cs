using SicXeAssembler.Models;

namespace SicXeAssembler.Interfaces;

public interface IExpressionEvaluator
{
    ExpressionResult Evaluate(string expression, ExpressionContext context);
}
