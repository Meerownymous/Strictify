using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Tests;

/// <summary>The options of one file, each found by its key.</summary>
public sealed class ConfigOptions(IReadOnlyDictionary<string, string> valueByKey) : AnalyzerConfigOptions
{
    public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) =>
        valueByKey.TryGetValue(key, out value);
}
