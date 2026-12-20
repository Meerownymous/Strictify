using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>Reports an interface of the code that a record holds, directly or as an element.</summary>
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
            foreach (var member in type.GetMembers().Where(IsHeld))
                foreach (var behaving in Parts(Held(member)).Where(part => IsBehaving(context, part)).Take(1))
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

    /// <summary>Whether the member is a property or field that each record holds, what the compiler adds left out.</summary>
    private static bool IsHeld(ISymbol member) =>
        member is IPropertySymbol or IFieldSymbol && !member.IsStatic && member.CanBeReferencedByName;

    private static ITypeSymbol Held(ISymbol member) =>
        member is IPropertySymbol property ? property.Type : ((IFieldSymbol)member).Type;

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

    private static bool IsBehaving(SymbolAnalysisContext context, ITypeSymbol type) =>
        type.TypeKind == TypeKind.Interface &&
        type.ContainingAssembly.IsOfTheCode(context.Compilation, context.Options);
}
