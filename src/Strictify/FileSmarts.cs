using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>Facts about a file of the code.</summary>
public static class FileSmarts
{
    /// <summary>Whether the file is generated, by the signs that the compiler reads too.</summary>
    public static bool IsGenerated(this SyntaxTree file, AnalyzerOptions options) =>
        new IsGenerated(file, options)
            .Holds();
}
