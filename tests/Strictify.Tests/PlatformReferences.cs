using System.Collections;
using Microsoft.CodeAnalysis;

namespace Strictify.Tests;

/// <summary>The assemblies this process runs on, xunit among them.</summary>
public sealed class PlatformReferences : IEnumerable<MetadataReference>
{
    public IEnumerator<MetadataReference> GetEnumerator() =>
        $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
            .Split(Path.PathSeparator)
            .Select(path => MetadataReference.CreateFromFile(path))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
