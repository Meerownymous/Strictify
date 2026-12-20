using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Strictify.Layout;

/// <summary>Where a token is among the lines of its file.</summary>
public static class TokenSmarts
{
    private const int DEFAULT_LEVEL_COLUMNS = 4;

    /// <summary>The number of the line that the token begins on, counted from one.</summary>
    public static int LineNumber(this SyntaxToken token) =>
        token.GetLocation()
            .GetLineSpan()
            .StartLinePosition
            .Line + 1;

    /// <summary>Whether no other token is before this one on its line.</summary>
    public static bool BeginsLine(this SyntaxToken token) =>
        LastLineNumber(
            token.GetPreviousToken()
        ) < token.LineNumber();

    /// <summary>Whether the token comes right behind a closing sign that has nothing but closing signs before it on its line.</summary>
    public static bool FollowsClosingLine(this SyntaxToken token) =>
        IsClosingSign(
            token.GetPreviousToken()
        ) &&
        BeginsClosingLine(
            token.GetPreviousToken()
        );

    /// <summary>Whether the token comes next to a closing line and begins the line right under it.</summary>
    public static bool IsBelowClosingLine(this SyntaxToken token) =>
        token.FollowsClosingLine() &&
        token.LineNumber() ==
        token.GetPreviousToken()
            .LineNumber() + 1;

    /// <summary>Whether nothing but closing signs is before this one on its line.</summary>
    public static bool BeginsClosingLine(this SyntaxToken closingSign) =>
        closingSign.BeginsLine() || closingSign.FollowsClosingLine();

    /// <summary>Whether a directive such as #if is on a line between this token and the one before it.</summary>
    public static bool FollowsDirective(this SyntaxToken token) =>
        token.LeadingTrivia.Any(trivia => trivia.IsDirective);

    /// <summary>Whether the line of the token is that many levels deeper than the line of the other one.</summary>
    public static bool IsDeeper(this SyntaxToken token, SyntaxToken start, int levels, AnalyzerOptions options) =>
        // A line that begins with the text of a string has no depth to compare with.
        BeginsInsideText(start) ||
        Columns(
            Indentation(token),
            LevelColumns(token, options)
        ) ==
        Columns(
            Indentation(start),
            LevelColumns(start, options)
        ) + levels * LevelColumns(start, options);

    private static bool IsClosingSign(SyntaxToken token) =>
        token.IsKind(SyntaxKind.CloseParenToken) ||
        token.IsKind(SyntaxKind.CloseBracketToken) ||
        token.IsKind(SyntaxKind.CloseBraceToken);

    private static int LastLineNumber(SyntaxToken token) =>
        token.GetLocation()
            .GetLineSpan()
            .EndLinePosition
            .Line + 1;

    /// <summary>Whether the line of the token begins with the text of a string that spans lines, its closing quotes aside.</summary>
    private static bool BeginsInsideText(SyntaxToken token)
    {
        var begin = Line(token).Start + Indentation(token).Length;
        return token.SyntaxTree is { } file &&
            file.GetText()[begin] != '"' &&
            file.GetRoot()
                .FindToken(begin)
                .SpanStart < begin;
    }

    /// <summary>The width of the indentation, where a tab reaches the next level.</summary>
    private static int Columns(string indentation, int levelColumns) =>
        indentation.Aggregate(
            0,
            (columns, sign) => columns + (sign == '\t' ? levelColumns - columns % levelColumns : 1)
        );

    private static string Indentation(SyntaxToken token) =>
        string.Concat(
            Line(token)
                .ToString()
                .TakeWhile(char.IsWhiteSpace)
        );

    private static TextLine Line(SyntaxToken token) =>
        token.SyntaxTree is { } file
            ? file.GetText()
                .Lines
                .GetLineFromPosition(token.SpanStart)
            : default;

    /// <summary>The columns of one level, as the .editorconfig gives them for the file.</summary>
    private static int LevelColumns(SyntaxToken token, AnalyzerOptions options) =>
        new[] { "indent_size", "tab_width" }
            .SelectMany(key => new ListedNames(options, token.GetLocation(), key))
            .Select(size => int.TryParse(size, out var columns) ? columns : 0)
            .Where(columns => columns > 0)
            .DefaultIfEmpty(DEFAULT_LEVEL_COLUMNS)
            .First();
}
