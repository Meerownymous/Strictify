using Microsoft.CodeAnalysis;

namespace Strictify.Layout;

/// <summary>Whether the closing sign has nothing but closing signs before it on its line.</summary>
public sealed class BeginsClosingLine(SyntaxToken closingSign) : IFact
{
    public bool Holds() => closingSign.BeginsLine() || closingSign.FollowsClosingLine();
}
