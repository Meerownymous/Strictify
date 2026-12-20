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
        new AnalyzerFileReference(typeof(InterfaceCountRule).Assembly.Location, new LoadedRules())
            .GetAnalyzers(LanguageNames.CSharp)
            .AsEnumerable()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>The assembly of the rules that this process runs already.</summary>
    private sealed class LoadedRules : IAnalyzerAssemblyLoader
    {
        public Assembly LoadFromPath(string fullPath) => typeof(InterfaceCountRule).Assembly;

        public void AddDependencyLocation(string fullPath) { }
    }
}
