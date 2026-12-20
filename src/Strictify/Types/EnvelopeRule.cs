using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a class that implements an interface by itself although the code holds an envelope for it.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EnvelopeRule() : RuleEnvelope(
    "STRICT1020",
    "A class wears the envelope of its interface",
    "'{0}' implements {1} by itself. Make it a class that derives from {2}, and hand that a lambda or a composed object.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterCompilationStartAction(started =>
    {
        var envelopes = new AllProjectEnvelopes(started.Compilation, started.Options)
            .ToImmutableArray();
        started.RegisterSymbolAction(
            symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, envelopes, descriptor),
            SymbolKind.NamedType
        );
    })
)
{
    private static void Report(
        SymbolAnalysisContext context,
        INamedTypeSymbol type,
        ImmutableArray<INamedTypeSymbol> envelopes,
        DiagnosticDescriptor descriptor
    )
    {
        if (type.TypeKind is TypeKind.Class or TypeKind.Struct)
            foreach (var contract in type.Interfaces.Select(implemented => implemented.OriginalDefinition))
                foreach (var envelope in
                    envelopes.Where(candidate => IsWithinReach(candidate, contract, context.Compilation))
                        .Take(1)
                )
                    if (!Wears(type, contract) && !DoesGenericWork(type, contract, envelope))
                        context.ReportDiagnostic(
                            Diagnostic.Create(
                                descriptor,
                                type.AuthoredLocation(context.Options),
                                type.Name,
                                contract.Name,
                                envelope.Name
                            )
                        );
    }

    /// <summary>Whether the class is the envelope of the interface, and this project may derive from it.</summary>
    private static bool IsWithinReach(INamedTypeSymbol candidate, INamedTypeSymbol contract, Compilation compilation) =>
        IsEnvelope(candidate, contract) &&
        compilation.IsSymbolAccessibleWithin(candidate, compilation.Assembly);

    /// <summary>Whether the class is the envelope of the interface or derives from it.</summary>
    private static bool Wears(INamedTypeSymbol type, INamedTypeSymbol contract) =>
        new Lineage(type)
            .Any(ancestor => IsEnvelope(ancestor, contract));

    /// <summary>Whether the class is abstract and named for the interface that it implements.</summary>
    private static bool IsEnvelope(INamedTypeSymbol type, INamedTypeSymbol contract) =>
        type.IsAbstract && $"I{type.Name}" == $"{contract.Name}Envelope" && Implements(type, contract);

    /// <summary>Whether the class answers a generic member, which no lambda states, and no class takes a lambda for it.</summary>
    private static bool DoesGenericWork(INamedTypeSymbol type, INamedTypeSymbol contract, INamedTypeSymbol envelope) =>
        contract.GetMembers()
            .OfType<IMethodSymbol>()
            .Any(member => member.IsGenericMethod)
        && (
            IsLambdaClass(type, contract, envelope)
            || !envelope.ContainingNamespace
                .GetTypeMembers()
                .Any(neighbour => IsLambdaClass(neighbour, contract, envelope))
        );

    /// <summary>Whether the class stands beside the envelope and is made of lambdas alone.</summary>
    private static bool IsLambdaClass(INamedTypeSymbol type, INamedTypeSymbol contract, INamedTypeSymbol envelope) =>
        type.TypeKind == TypeKind.Class
        && !type.IsAbstract
        && Implements(type, contract)
        && SymbolEqualityComparer.Default.Equals(type.ContainingSymbol, envelope.ContainingSymbol)
        && type.InstanceConstructors
            .All(constructor =>
                constructor.Parameters.Length > 0
                && constructor.Parameters
                    .All(parameter => parameter.Type.TypeKind == TypeKind.Delegate)
            );

    private static bool Implements(INamedTypeSymbol type, INamedTypeSymbol contract) =>
        type.Interfaces
            .Any(implemented => SymbolEqualityComparer.Default.Equals(implemented.OriginalDefinition, contract));

    /// <summary>The abstract classes named an envelope in the projects of the code, those of packages and of the SDK left out.</summary>
    private sealed class AllProjectEnvelopes(Compilation compilation, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
    {
        public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
            compilation.SourceModule
                .ReferencedAssemblySymbols
                .Append(compilation.Assembly)
                .Where(assembly => assembly.IsOfTheCode(compilation, options))
                .SelectMany(assembly => Envelopes(assembly.GlobalNamespace))
                .GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        private static IEnumerable<INamedTypeSymbol> Envelopes(INamespaceSymbol space) =>
            space.GetTypeMembers()
                .Where(type =>
                    type.TypeKind == TypeKind.Class
                    && type.IsAbstract
                    && type.Name.EndsWith("Envelope", StringComparison.Ordinal)
                ).Concat(
                    space.GetNamespaceMembers()
                        .SelectMany(Envelopes)
                );
    }
}
