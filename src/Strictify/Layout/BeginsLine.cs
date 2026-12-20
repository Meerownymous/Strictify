using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>Whether the token is the first on its line.</summary>
public sealed class BeginsLine(Func<SyntaxToken> token) : IFact
{
    public BeginsLine(SyntaxToken token) : this(() => token) { }

    public BeginsLine(ExpressionSyntax expression) : this(() => expression.GetFirstToken()) { }

    public bool Holds() =>
        LastLineNumber(
            token()
                .GetPreviousToken()
        ) < token()
            .LineNumber();

    private static int LastLineNumber(SyntaxToken token) =>
        token.GetLocation()
            .GetLineSpan()
            .EndLinePosition
            .Line + 1;
}
