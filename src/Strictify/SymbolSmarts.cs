using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>Facts about a symbol: where its author wrote it.</summary>
public static class SymbolSmarts
{
    /// <summary>The first place where an author wrote the symbol, its parts in generated files passed over.</summary>
    public static Location AuthoredLocation(this ISymbol symbol, AnalyzerOptions options) =>
        // The compiler drops a report that lies in a generated file.
        symbol.Locations
            .Where(location => location.SourceTree is { } file && !file.IsGenerated(options))
            .DefaultIfEmpty(symbol.Locations[0])
            .First();
}
