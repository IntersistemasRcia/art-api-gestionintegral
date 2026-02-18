using System.Linq.Expressions;

namespace APIArt.core.Helpers;

//Basado en https://stackoverflow.com/a/12497283
public static class ExpressionCombiner
{
    private static Expression<Func<T, U>> CombineOperation<T, U>(
        Func<Expression, Expression, BinaryExpression> operation,
        Expression<Func<T, U>> a,
        Expression<Func<T, U>>? b
    )
    {
        ParameterExpression p = a.Parameters[0];

        if (b is null) return a;

        SubstExpressionVisitor visitor = new();
        visitor.subst[b.Parameters[0]] = p;

        return Expression.Lambda<Func<T, U>>(operation(a.Body, visitor.Visit(b.Body)), p);
    }

    public static Expression<Func<T, U>>? Combine<T, U>(
        Func<Expression, Expression, BinaryExpression> operation,
        params Expression<Func<T, U>>?[] operands
    )
    {
        Expression<Func<T, U>>? result = null;
        foreach (var e in operands)
        {
            if (e is null) continue;
            if (result == null)
            {
                result = e;
                continue;
            }
            result = CombineOperation(operation, result, e);
        }
        return result;
    }

    public static Expression<Func<T, bool>> Not<T>(this Expression<Func<T, bool>> a)
        => Expression.Lambda<Func<T, bool>>(Expression.Negate(a.Body), a.Parameters[0]);

    public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> a, params Expression<Func<T, bool>>?[] rest)
        => Combine(Expression.AndAlso, [a, .. rest])!;

    public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> a, params Expression<Func<T, bool>>?[] rest)
        => Combine(Expression.OrElse, [a, .. rest])!;

    public static Expression<Func<T, bool>> Xor<T>(this Expression<Func<T, bool>> a, params Expression<Func<T, bool>>?[] rest)
        => Combine(Expression.ExclusiveOr, [a, .. rest])!;

    internal class SubstExpressionVisitor : ExpressionVisitor
    {
        public Dictionary<Expression, Expression> subst = [];
        protected override Expression VisitParameter(ParameterExpression node)
            => subst.TryGetValue(node, out Expression? newValue) ? newValue : node;
    }
}
