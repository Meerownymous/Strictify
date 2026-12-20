using System.Collections;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Tests;

/// <summary>The ids a snippet compiles with under one rule, any error of the compiler included.</summary>
public sealed class ReportedIds(DiagnosticAnalyzer rule, string snippet) : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        new ReportedDiagnostics(rule, snippet)
            .Select(diagnostic => diagnostic.Id)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
