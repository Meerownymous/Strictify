using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>How an expression lies on its lines.</summary>
public static class LineSmarts
{
    /// <summary>Whether the expression ends on another line than the one it begins on.</summary>
    public static bool SpansLines(this ExpressionSyntax expression) =>
        expression.GetLocation()
            .GetLineSpan() is var span && span.StartLinePosition.Line != span.EndLinePosition.Line;

    /// <summary>Whether nothing is before the expression on its line.</summary>
    public static bool BeginsLine(this ExpressionSyntax expression) =>
        expression.GetFirstToken()
            .BeginsLine();

    /// <summary>Whether a "." of the chain begins a line.</summary>
    public static bool AreBroken(this ChainLinks links) =>
        links.Any(link => link.Sign.BeginsLine());
}
