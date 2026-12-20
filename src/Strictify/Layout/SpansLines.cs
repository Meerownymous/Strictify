using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>Whether the expression ends on another line than the one it begins on.</summary>
public sealed class SpansLines(ExpressionSyntax expression) : IFact
{
    public bool Holds() =>
        expression.GetLocation()
            .GetLineSpan() is var span && span.StartLinePosition.Line != span.EndLinePosition.Line;
}
