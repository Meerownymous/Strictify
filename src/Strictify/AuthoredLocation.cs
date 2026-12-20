using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>The first place where an author declared the symbol, its parts in generated files passed over.</summary>
public sealed class AuthoredLocation(ISymbol symbol, AnalyzerOptions options) : IScalar<Location>
{
    public Location Value() =>
        // The compiler drops a report that lies in a generated file.
        symbol.Locations
            .Where(location => location.SourceTree is { } file && !file.IsGenerated(options))
            .DefaultIfEmpty(symbol.Locations[0])
            .First();
}
