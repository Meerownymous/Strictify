using System.Linq;
using Microsoft.CodeAnalysis;

namespace Strictify.Layout;

/// <summary>Whether a directive such as #if is on a line between this token and the one before it.</summary>
public sealed class FollowsDirective(SyntaxToken token) : IFact
{
    public bool Holds() => token.LeadingTrivia.Any(trivia => trivia.IsDirective);
}
