using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>Whether the expression is a value the code spells out, such as a literal, a typeof or a nameof.</summary>
public sealed class IsSpelledOut(ExpressionSyntax expression) : IFact
{
    public bool Holds() =>
        expression is LiteralExpressionSyntax or InterpolatedStringExpressionSyntax or TypeOfExpressionSyntax or
            SizeOfExpressionSyntax or DefaultExpressionSyntax ||
        expression is InvocationExpressionSyntax call && call.IsNameOf() ||
        expression is ParenthesizedExpressionSyntax && expression.StepDepth() == 0 && expression.Steps() == 0;
}
