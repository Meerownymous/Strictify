using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>The names that an option lists, separated by commas: none where the option is absent.</summary>
public sealed class ListedNames(AnalyzerConfigOptions options, string key) : IEnumerable<string>
{
    /// <summary>The names that the .editorconfig lists for the file of the given place.</summary>
    public ListedNames(AnalyzerOptions options, Location place, string key) : this(
        place.SourceTree is { } file
            ? options.AnalyzerConfigOptionsProvider.GetOptions(file)
            : options.AnalyzerConfigOptionsProvider.GlobalOptions,
        key
    )
    { }

    public IEnumerator<string> GetEnumerator() =>
        (options.TryGetValue(key, out var names) ? names : string.Empty)
            .Split(',')
            .Select(name => name.Trim())
            .Where(name => name.Length > 0)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
