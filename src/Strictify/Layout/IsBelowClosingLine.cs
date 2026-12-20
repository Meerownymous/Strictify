using Microsoft.CodeAnalysis;

namespace Strictify.Layout;

/// <summary>Whether the token comes next to a closing line and begins the line right under it.</summary>
public sealed class IsBelowClosingLine(SyntaxToken token) : IFact
{
    public bool Holds() =>
        token.FollowsClosingLine() &&
        token.LineNumber() ==
        token.GetPreviousToken()
            .LineNumber() + 1;
}
