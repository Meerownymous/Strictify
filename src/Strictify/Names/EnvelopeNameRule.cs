using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>A rule that reports an abstract class called an envelope without the interface of its name, or with a base class.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EnvelopeNameRule() : RuleEnvelope(
    "STRICT4010",
    "An envelope is named for the interface it implements",
    "'{0}' is called an envelope, so it implements I{1} by itself and has no base class. Name it for the interface that it hands on, or compose what it does into a class of its own.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private const string ENVELOPE = "Envelope";

    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        // While its author still types, the compiler takes an interface that nobody declares for the base class.
        if (type is { TypeKind: TypeKind.Class, IsAbstract: true, IsRecord: false, BaseType.TypeKind: not TypeKind.Error }
            && type.Name.EndsWith(ENVELOPE, StringComparison.Ordinal)
            && !HandsOnItsInterfaceAlone(type)
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name,
                    type.Name.Substring(0, type.Name.Length - ENVELOPE.Length)
                )
            );
    }

    /// <summary>Whether the class is the envelope of an interface and inherits no work of a base class.</summary>
    private static bool HandsOnItsInterfaceAlone(INamedTypeSymbol type) =>
        type.BaseType is { SpecialType: SpecialType.System_Object }
        && type.Interfaces
            .Any(contract => new IsEnvelopeOf(type, contract).Holds());
}
