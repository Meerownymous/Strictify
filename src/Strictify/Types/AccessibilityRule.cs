using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>
/// A rule that reports what is neither public nor private, apart from an override, a finalizer and a primary
/// constructor.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class AccessibilityRule() : RuleEnvelope(
    "STRICT1007",
    "Everything is public or private",
    "'{0}' is {1}. Make it public or private, and let an interface declare what other classes call.",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        symbol => Report(symbol, descriptor),
        SymbolKind.NamedType,
        SymbolKind.Method,
        SymbolKind.Property,
        SymbolKind.Field,
        SymbolKind.Event
    )
)
{
    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        if (IsChosen(context.Symbol))
            foreach (var keyword in
                Keywords(context.Symbol)
                    .Take(1)
            )
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        context.Symbol.AuthoredLocation(context.Options),
                        context.Symbol.Name,
                        keyword
                    )
                );
    }

    /// <summary>Whether the author chose the accessibility of the symbol, where the language often sets it.</summary>
    private static bool IsChosen(ISymbol symbol) =>
        !symbol.IsImplicitlyDeclared && !symbol.IsOverride &&
        symbol is not IMethodSymbol { AssociatedSymbol: not null } and not IMethodSymbol { MethodKind: MethodKind.Destructor } &&
        !IsPrimaryConstructor(symbol) && !IsTopLevelProgram(symbol);

    /// <summary>Whether the symbol is a primary constructor, which is protected in an abstract class.</summary>
    private static bool IsPrimaryConstructor(ISymbol symbol) =>
        symbol is IMethodSymbol { MethodKind: MethodKind.Constructor } &&
        symbol.DeclaringSyntaxReferences.Any(part => part.GetSyntax() is TypeDeclarationSyntax);

    /// <summary>Whether the symbol is the class that the compiler makes of top-level statements.</summary>
    private static bool IsTopLevelProgram(ISymbol symbol) =>
        symbol.DeclaringSyntaxReferences.All(part => part.GetSyntax() is CompilationUnitSyntax);

    /// <summary>The keywords beside public and private that the symbol and its accessors stand under.</summary>
    private static IEnumerable<string> Keywords(ISymbol symbol) =>
        (symbol is IPropertySymbol property ? new ISymbol?[] { property, property.GetMethod, property.SetMethod } : new[] { symbol })
            .OfType<ISymbol>()
            .Select(Keyword)
            .Where(keyword => keyword.Length > 0);

    private static string Keyword(ISymbol symbol) =>
        symbol is INamedTypeSymbol { IsFileLocal: true }
            ? "file"
            : symbol.DeclaredAccessibility switch
            {
                Accessibility.Internal => "internal",
                Accessibility.Protected => "protected",
                Accessibility.ProtectedOrInternal => "protected internal",
                Accessibility.ProtectedAndInternal => "private protected",
                _ => string.Empty
            };
}
