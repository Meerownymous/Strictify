using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a class or struct without members of its own, apart from a test class, a listed one and one a
/// package wants.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class EmptyObjectRule() : RuleEnvelope(
    "STRICT1008",
    "An object carries data or behaviour",
    "'{0}' carries neither data nor behaviour. Give it what it is about, as Paid(Guid InvoiceId) does, or remove it.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (IsRoot(type) && !Carries(type) && !type.IsTestClass() && !IsListed(type, context.Options) && !IsWantedByPackage(type, context.Compilation, context.Options))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name
                )
            );
    }

    /// <summary>Whether it is a class or struct that inherits from no other class.</summary>
    private static bool IsRoot(INamedTypeSymbol type) =>
        type.TypeKind is TypeKind.Class or TypeKind.Struct && !type.IsStatic && !type.IsImplicitlyDeclared &&
        type.BaseType?.SpecialType is SpecialType.System_Object or SpecialType.System_ValueType;

    /// <summary>Whether the class holds anything beside its constructors, generated members included.</summary>
    private static bool Carries(INamedTypeSymbol type) =>
        type.GetMembers()
            .Any(member =>
                !member.IsImplicitlyDeclared &&
                member is IFieldSymbol or IPropertySymbol or IEventSymbol or IMethodSymbol
                {
                    MethodKind: not MethodKind.Constructor and not MethodKind.StaticConstructor
                }
            );

    private static bool IsListed(INamedTypeSymbol type, AnalyzerOptions options) =>
        new ListedNames(
            options,
            type.AuthoredLocation(options),
            "strictify.empty_types"
        ).Contains(type.Name);

    /// <summary>Whether a package asks for the empty class, as xunit does for a collection of its tests.</summary>
    private static bool IsWantedByPackage(INamedTypeSymbol type, Compilation compilation, AnalyzerOptions options) =>
        new RoleGivingInterfaces(type.Interfaces)
            .Any(contract => !contract.ContainingAssembly.IsOfTheCode(compilation, options));
}
