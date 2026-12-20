using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Strictify;

/// <summary>Facts about what stands between the words of the code.</summary>
public static class TriviaSmarts
{
    /// <summary>Whether the trivia is a doc comment, in a project without a documentation file too.</summary>
    public static bool IsDocComment(this SyntaxTrivia trivia) =>
        trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
        trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia) ||
        trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) && Begins(trivia, "///") && !Begins(trivia, "////") ||
        trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) && Begins(trivia, "/**") &&
        !Begins(trivia, "/***") && !Begins(trivia, "/**/");

    private static bool Begins(SyntaxTrivia trivia, string signs) =>
        trivia.ToString()
            .StartsWith(signs, StringComparison.Ordinal);
}
