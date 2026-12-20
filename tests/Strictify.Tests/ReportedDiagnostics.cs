using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Tests;

/// <summary>What code compiles with under one rule: the rule's diagnostics and any error of the compiler.</summary>
public sealed class ReportedDiagnostics(
    DiagnosticAnalyzer rule,
    IEnumerable<SyntaxTree> files,
    string editorConfig = "",
    params MetadataReference[] projects
) : IEnumerable<Diagnostic>
{
    public ReportedDiagnostics(DiagnosticAnalyzer rule, string snippet, string editorConfig = "")
        : this(
            rule,
            [
                CSharpSyntaxTree.ParseText(snippet, path: "Snippet.cs")
            ],
            editorConfig
        )
    { }

    public IEnumerator<Diagnostic> GetEnumerator() =>
        CSharpCompilation.Create(
            "Snippet",
            files,
            new PlatformReferences()
                .Concat(projects),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        ).WithAnalyzers(
            [rule],
            new AnalyzerOptions(
                [],
                new EditorConfigOptions(editorConfig)
            )
        ).GetAllDiagnosticsAsync()
            .GetAwaiter()
            .GetResult()
            .Where(diagnostic =>
                diagnostic.Severity == DiagnosticSeverity.Error ||
                // The compiler says with AD0001 that the rule threw, and that is no silence.
                diagnostic.Id == "AD0001" ||
                rule.SupportedDiagnostics.Any(known => known.Id == diagnostic.Id)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
