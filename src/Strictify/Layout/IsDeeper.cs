using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace Strictify.Layout;

/// <summary>Whether the line of the token is that many levels deeper than the line of the other one.</summary>
public sealed class IsDeeper(SyntaxToken token, SyntaxToken start, int levels, AnalyzerOptions options) : IFact
{
    private const int DEFAULT_LEVEL_COLUMNS = 4;

    public bool Holds() =>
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
