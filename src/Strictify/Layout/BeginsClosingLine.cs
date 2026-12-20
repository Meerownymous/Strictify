using Microsoft.CodeAnalysis;

namespace Strictify.Layout;

/// <summary>Whether nothing but closing signs is before this one on its line.</summary>
public sealed class BeginsClosingLine(SyntaxToken closingSign) : IFact
{
    public bool Holds() => closingSign.BeginsLine() || closingSign.FollowsClosingLine();
}
