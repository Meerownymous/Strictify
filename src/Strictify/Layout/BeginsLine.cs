using Microsoft.CodeAnalysis;

namespace Strictify.Layout;

/// <summary>Whether the token is the first on its line.</summary>
public sealed class BeginsLine(SyntaxToken token) : IFact
{
    public bool Holds() =>
        LastLineNumber(
            token.GetPreviousToken()
        ) < token.LineNumber();

    private static int LastLineNumber(SyntaxToken token) =>
        token.GetLocation()
            .GetLineSpan()
            .EndLinePosition
            .Line + 1;
}
