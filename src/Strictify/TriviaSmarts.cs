using Microsoft.CodeAnalysis;

namespace Strictify;

/// <summary>Facts about what stands between the words of the code.</summary>
public static class TriviaSmarts
{
    /// <summary>Whether the trivia is a doc comment, in a project without a documentation file too.</summary>
    public static bool IsDocComment(this SyntaxTrivia trivia) =>
        new IsDocComment(trivia)
            .Holds();
}
