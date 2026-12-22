using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a public member that no interface defines, and a property that an interface declares.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class PublicMemberRule() : RuleEnvelope(
    "STRICT1010",
    "A public member is defined by an interface",
    "'{0}.{1}' {2}",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        foreach (var member in ReportedMembers(type, context.Options))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    member.AuthoredLocation(context.Options),
                    type.Name,
                    member.Name,
                    Advice(type, member)
                )
            );
    }

    private static string Advice(INamedTypeSymbol type, ISymbol member) =>
        (type, member) switch
        {
            ({ TypeKind: TypeKind.Interface }, _) =>
                "is a property of an interface. Declare a method that does what its callers need.",
            ({ IsRecord: true }, _) =>
                "gives a record public behaviour. Move it into a class with an interface that declares it.",
            (_, IMethodSymbol) =>
                "is public, and no interface defines it. Declare it in the interface of its class, or make it private.",
            _ =>
                "shows what its object holds. Keep the value private, and let the interface declare a method that works with it."
        };

    /// <summary>The properties of an interface, or the public members of a class or struct that no interface defines.</summary>
    private static IEnumerable<ISymbol> ReportedMembers(INamedTypeSymbol type, AnalyzerOptions options) =>
        type.TypeKind switch
        {
            TypeKind.Interface => type.GetMembers()
                .OfType<IPropertySymbol>(),
            // A ref struct implements no interface before C# 13.
            TypeKind.Class or TypeKind.Struct when !type.IsRefLikeType => UndefinedMembers(type, options),
            _ => Enumerable.Empty<ISymbol>()
        };

    /// <summary>The public members of a class or struct that none of its interfaces defines.</summary>
    private static IEnumerable<ISymbol> UndefinedMembers(INamedTypeSymbol type, AnalyzerOptions options) =>
        AuthoredMembers(type, options)
            .Where(member => IsOpen(member) && !IsFreeOfInterfaces(type, member))
            .Except(
                DefinedMembers(type),
                SymbolEqualityComparer.Default
            ).OfType<ISymbol>();

    private static bool IsOpen(ISymbol member) =>
        member.DeclaredAccessibility == Accessibility.Public && !member.IsImplicitlyDeclared && !member.IsOverride;

    /// <summary>Whether the member stands beside the interface: an extension method, a test, the start, an attribute's value.</summary>
    private static bool IsFreeOfInterfaces(INamedTypeSymbol type, ISymbol member) =>
        member is IMethodSymbol { IsExtensionMethod: true } || member.IsTest() || member.IsEntryPoint() ||
        member is IPropertySymbol or IFieldSymbol && type.IsAttribute();

    /// <summary>The members that implement a member of one of its interfaces.</summary>
    private static IEnumerable<ISymbol?> DefinedMembers(INamedTypeSymbol type) =>
        type.AllInterfaces
            .SelectMany(contract => contract.GetMembers())
            .Select(type.FindImplementationForInterfaceMember);

    /// <summary>The members that an author can add to a class or struct, and those of a record with behaviour.</summary>
    private static IEnumerable<ISymbol> AuthoredMembers(INamedTypeSymbol type, AnalyzerOptions options) =>
        type.IsRecord
            ? new AuthoredBehaviour(type, options)
            : type.GetMembers()
                .Where(member =>
                    member is IMethodSymbol { MethodKind: MethodKind.Ordinary } or IPropertySymbol or IFieldSymbol or IEventSymbol
                );
}
