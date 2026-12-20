using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Testing;

/// <summary>A rule that reports a test that asserts more than once.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TestAssertionRule() : RuleEnvelope(
    "STRICT5002",
    "A test asserts once",
    "'{0}' asserts {1} times. Split it into one test for each fact, or state the facts as one value and compare that.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(start =>
        start.RegisterSymbolAction(
            symbol => Report(symbol, start.Compilation, descriptor),
            SymbolKind.Method
        )
    )
)
{
    private static void Report(SymbolAnalysisContext context, Compilation compilation, DiagnosticDescriptor descriptor)
    {
        if (context.Symbol.IsTest())
            foreach (var count in
                context.Symbol.DeclaringSyntaxReferences
                    .Select(reference =>
                        new AssertingCalls(
                            compilation,
                            reference.GetSyntax(context.CancellationToken)
                        ).Count()
                    ).Where(count => count > 1)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        context.Symbol.AuthoredLocation(context.Options),
                        context.Symbol.Name,
                        count
                    )
                );
    }

    /// <summary>The calls within a test that assert, less those that only hand their value to another assertion.</summary>
    private sealed class AssertingCalls(Compilation compilation, SyntaxNode test) : IEnumerable<InvocationExpressionSyntax>
    {
        public IEnumerator<InvocationExpressionSyntax> GetEnumerator() =>
            Calls(test)
                .Where(call => Asserts(call) && !LeadsUpToAssertion(call) && !IsWithinCollectionAssertion(call))
                .GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        /// <summary>The calls of a declaration, those within its local functions left out.</summary>
        private static IEnumerable<InvocationExpressionSyntax> Calls(SyntaxNode declaration) =>
            declaration.DescendantNodes(node => node == declaration || node is not LocalFunctionStatementSyntax)
                .OfType<InvocationExpressionSyntax>();

        /// <summary>Whether the call reaches an assertion, be it through any number of helpers.</summary>
        private bool Asserts(InvocationExpressionSyntax call)
        {
            var seen = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            var pending = new Queue<IMethodSymbol>(
                Called(call)
            );
            var asserts = false;
            while (!asserts && pending.Count > 0)
            {
                var method = pending.Dequeue();
                asserts = IsAssertion(method);
                // A generic helper may call itself with ever new type arguments, so its declaration is what was seen.
                if (!asserts && seen.Add(method.OriginalDefinition))
                    foreach (var reached in CalledWithin(method))
                        pending.Enqueue(reached);
            }
            return asserts;
        }

        /// <summary>The methods that the body of a method calls, none where the body lies in another project.</summary>
        private IEnumerable<IMethodSymbol> CalledWithin(IMethodSymbol method) =>
            method.DeclaringSyntaxReferences
                .Where(reference => compilation.ContainsSyntaxTree(reference.SyntaxTree))
                .SelectMany(reference => Calls(reference.GetSyntax()))
                .SelectMany(Called);

        /// <summary>The method that the call invokes, none where the compiler found no single one.</summary>
        private IEnumerable<IMethodSymbol> Called(InvocationExpressionSyntax call) =>
            new[]
            {
                compilation.GetSemanticModel(call.SyntaxTree)
                    .GetSymbolInfo(call)
                    .Symbol
            }.OfType<IMethodSymbol>();

        /// <summary>Whether the call is in the lambda of an assertion about each element of a collection.</summary>
        private bool IsWithinCollectionAssertion(InvocationExpressionSyntax call) =>
            call.Ancestors()
                .OfType<InvocationExpressionSyntax>()
                .SelectMany(Called)
                .Any(method => IsOfXunit(method) && method.Name is "All" or "AllAsync" or "Collection" or "CollectionAsync");

        /// <summary>Whether the call hands its value to an assertion around it, within the same statement.</summary>
        private bool LeadsUpToAssertion(InvocationExpressionSyntax call) =>
            Called(call)
                .Any(method => !method.ReturnsVoid && IsAssertion(method))
            && call.Ancestors()
                .TakeWhile(ancestor => ancestor is not (StatementSyntax or AnonymousFunctionExpressionSyntax))
                .OfType<InvocationExpressionSyntax>()
                .SelectMany(Called)
                .Any(IsAssertion);

        private static bool IsAssertion(IMethodSymbol method) =>
            // Assert.Skip and its siblings leave a test out and check nothing.
            IsOfXunit(method) && !method.Name.StartsWith("Skip", StringComparison.Ordinal)
            || method.Name.StartsWith("Verify", StringComparison.Ordinal) && IsOfRoslynTesting(method.ContainingNamespace);

        private static bool IsOfXunit(IMethodSymbol method) =>
            method.ContainingType?.ToDisplayString() == "Xunit.Assert";

        /// <summary>Whether the namespace is one of the packages that test an analyzer of Roslyn.</summary>
        private static bool IsOfRoslynTesting(INamespaceSymbol space) =>
            space.ToDisplayString() is var name
            && name.StartsWith("Microsoft.CodeAnalysis.", StringComparison.Ordinal)
            && name.EndsWith(".Testing", StringComparison.Ordinal);
    }
}
