using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>A rule that reports an interface of the code that a record holds, directly or as an element.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class RecordValuesRule() : RuleEnvelope(
    "STRICT1011",
    "A record holds values",
    "'{0}.{1}' holds '{2}', an interface that stands for behaviour. Hand the record the values that the object answers, or make '{0}' a class.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (type.IsRecord)
            foreach (var member in type.GetMembers())
                foreach (var behaving in
                    HeldTypes(member)
                        .Where(part => IsBehaving(part, context.Compilation, context.Options))
                        .Take(1)
                )
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            descriptor,
                            member.AuthoredLocation(context.Options),
                            type.Name,
                            member.Name,
                            behaving.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)
                        )
                    );
    }

    /// <summary>What each record holds in the property or field: nothing where the compiler added it or all share it.</summary>
    private static IEnumerable<ITypeSymbol> HeldTypes(ISymbol member) =>
        member switch
        {
            { IsStatic: true } or { CanBeReferencedByName: false } => [],
            IPropertySymbol property => Parts(property.Type),
            IFieldSymbol field => Parts(field.Type),
            _ => []
        };

    /// <summary>What a value is made of: itself, then its elements and type arguments.</summary>
    private static IEnumerable<ITypeSymbol> Parts(ITypeSymbol type) =>
        (
            type switch
            {
                IArrayTypeSymbol array => Parts(array.ElementType),
                INamedTypeSymbol named => named.TypeArguments.SelectMany(Parts),
                _ => Array.Empty<ITypeSymbol>()
            }
        ).Prepend(type);

    private static bool IsBehaving(ITypeSymbol type, Compilation compilation, AnalyzerOptions options) =>
        type.TypeKind == TypeKind.Interface &&
        type.ContainingAssembly.IsOfTheCode(compilation, options);
}
