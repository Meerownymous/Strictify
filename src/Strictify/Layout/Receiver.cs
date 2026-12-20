using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>The expression that a link is built on.</summary>
public sealed class Receiver(ExpressionSyntax link) : IScalar<ExpressionSyntax>
{
    public ExpressionSyntax Value() =>
        link switch
        {
            InvocationExpressionSyntax call => call.Expression,
            MemberAccessExpressionSyntax access => access.Expression,
            ElementAccessExpressionSyntax element => element.Expression,
            ConditionalAccessExpressionSyntax access => access.WhenNotNull,
            PostfixUnaryExpressionSyntax postfix => postfix.Operand,
            _ => link.BoundAccess().Expression
        };
}
