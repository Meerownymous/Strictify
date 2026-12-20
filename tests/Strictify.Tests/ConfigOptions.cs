using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Tests;

// The compiler asks for a base class in place of an interface.
#pragma warning disable STRICT1003
/// <summary>The options of one file, each found by its key.</summary>
public sealed class ConfigOptions(IReadOnlyDictionary<string, string> valueByKey) : AnalyzerConfigOptions
#pragma warning restore STRICT1003
{
    public override bool TryGetValue(string key, [NotNullWhen(true)] out string? value) =>
        valueByKey.TryGetValue(key, out value);
}
