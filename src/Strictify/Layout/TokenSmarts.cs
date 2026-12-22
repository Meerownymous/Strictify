using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Layout;

/// <summary>Where a token is among the lines of its file.</summary>
public static class TokenSmarts
{
    /// <summary>The number of the line that the token begins on, counted from one.</summary>
    public static int LineNumber(this SyntaxToken token) =>
        new LineNumber(token)
            .Value();

    /// <summary>Whether the token is the first on its line.</summary>
    public static bool BeginsLine(this SyntaxToken token) =>
        new BeginsLine(token)
            .Holds();

    /// <summary>Whether the token comes right behind a closing sign that has nothing but closing signs before it on its line.</summary>
    public static bool FollowsClosingLine(this SyntaxToken token) =>
        new FollowsClosingLine(token)
            .Holds();

    /// <summary>Whether the token comes next to a closing line and begins the line right under it.</summary>
    public static bool IsBelowClosingLine(this SyntaxToken token) =>
        new IsBelowClosingLine(token)
            .Holds();

    /// <summary>Whether the closing sign has nothing but closing signs before it on its line.</summary>
    public static bool BeginsClosingLine(this SyntaxToken closingSign) =>
        new BeginsClosingLine(closingSign)
            .Holds();

    /// <summary>Whether a directive such as #if is on a line between this token and the one before it.</summary>
    public static bool FollowsDirective(this SyntaxToken token) =>
        new FollowsDirective(token)
            .Holds();

    /// <summary>Whether the line of the token is that many levels deeper than the line of the other one.</summary>
    public static bool IsDeeper(this SyntaxToken token, SyntaxToken start, int levels, AnalyzerOptions options) =>
        new IsDeeper(token, start, levels, options)
            .Holds();
}
