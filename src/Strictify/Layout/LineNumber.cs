using Microsoft.CodeAnalysis;

namespace Strictify.Layout;

/// <summary>The number of the line that the token begins on, counted from one.</summary>
public sealed class LineNumber(SyntaxToken token) : ScalarEnvelope<int>(() =>
    token.GetLocation()
        .GetLineSpan()
        .StartLinePosition
        .Line + 1
);
