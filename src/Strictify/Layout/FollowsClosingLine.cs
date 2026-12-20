using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Strictify.Layout;

/// <summary>Whether the token comes right behind a closing sign that has nothing but closing signs before it on its line.</summary>
public sealed class FollowsClosingLine(SyntaxToken token) : FactEnvelope(() =>
    IsClosingSign(
        token.GetPreviousToken()
    ) &&
    token.GetPreviousToken()
        .BeginsClosingLine()
)
{
    private static bool IsClosingSign(SyntaxToken token) =>
        token.IsKind(SyntaxKind.CloseParenToken) ||
        token.IsKind(SyntaxKind.CloseBracketToken) ||
        token.IsKind(SyntaxKind.CloseBraceToken);
}
