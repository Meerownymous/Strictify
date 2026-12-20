using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>Whether the expression is built on another one ahead of it, as a call on its receiver.</summary>
public sealed class IsLink(ExpressionSyntax expression) : IFact
{
    public bool Holds() =>
        expression is InvocationExpressionSyntax call && !call.IsNameOf() ||
        expression is MemberAccessExpressionSyntax or ElementAccessExpressionSyntax or ConditionalAccessExpressionSyntax or
            MemberBindingExpressionSyntax or ElementBindingExpressionSyntax ||
        expression.IsKind(SyntaxKind.SuppressNullableWarningExpression);
}
