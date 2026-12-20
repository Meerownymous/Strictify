using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>How an expression lies on its lines.</summary>
public static class LineSmarts
{
    /// <summary>Whether the expression ends on another line than the one it begins on.</summary>
    public static bool SpansLines(this ExpressionSyntax expression) =>
        new SpansLines(expression)
            .Holds();

    /// <summary>Whether nothing is before the expression on its line.</summary>
    public static bool BeginsLine(this ExpressionSyntax expression) =>
        new BeginsLine(expression.GetFirstToken())
            .Holds();

    /// <summary>Whether the chain is broken, with a "." of it at the beginning of a line.</summary>
    public static bool AreBroken(this ChainLinks links) =>
        new AreBroken(links)
            .Holds();
}
