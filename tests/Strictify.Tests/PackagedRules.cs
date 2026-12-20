using System.Collections;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Strictify.Types;

namespace Strictify.Tests;

/// <summary>Every rule of the packages, found and loaded as the compiler does it.</summary>
public sealed class PackagedRules : IEnumerable<DiagnosticAnalyzer>
{
    public IEnumerator<DiagnosticAnalyzer> GetEnumerator() =>
        new AnalyzerFileReference(
            typeof(InterfaceCountRule).Assembly.Location,
            new GivenAssemblyLoader(typeof(InterfaceCountRule).Assembly)
        ).GetAnalyzers(LanguageNames.CSharp)
            .AsEnumerable()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>A loader that answers every path with the given assembly.</summary>
    private sealed class GivenAssemblyLoader(Assembly assembly) : IAnalyzerAssemblyLoader
    {
        public Assembly LoadFromPath(string fullPath) => assembly;

        public void AddDependencyLocation(string fullPath) { }
    }
}
