using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports a static class without an extension method, apart from one that starts the program or holds
/// tests.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class StaticClassRule() : RuleEnvelope(
    "STRICT1001",
    "A static class holds extension methods",
    "'{0}' is static and holds no extension method. Move its behaviour into a class with an interface, and a constant into the class that reads it.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, (INamedTypeSymbol)symbol.Symbol, descriptor),
        SymbolKind.NamedType
    )
)
{
    /// <summary>The kind of a block `extension(…)` of C# 14.</summary>
    private const TypeKind EXTENSION_BLOCK =
        // The compiler of these rules does not name that kind yet.
        (TypeKind)14;

    private static void Report(SymbolAnalysisContext context, INamedTypeSymbol type, DiagnosticDescriptor descriptor)
    {
        if (
            type.TypeKind == TypeKind.Class && type.IsStatic &&
            !HoldsExtensions(type) && !type.HoldsEntryPoint() && !type.HoldsTests()
        )
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    type.AuthoredLocation(context.Options),
                    type.Name
                )
            );
    }

    private static bool HoldsExtensions(INamedTypeSymbol type) =>
        type.GetMembers()
            .Any(member =>
                member is IMethodSymbol { IsExtensionMethod: true } or INamedTypeSymbol { TypeKind: EXTENSION_BLOCK }
            );
}
