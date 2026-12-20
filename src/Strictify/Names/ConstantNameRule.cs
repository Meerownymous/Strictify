using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>
/// A rule that reports a constant whose name holds a small letter, and any other member written in capitals.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ConstantNameRule() : RuleEnvelope(
    "STRICT4002",
    "Constants alone are written in capitals",
    "'{0}' is {1}",
    DiagnosticSeverity.Error,
    (context, descriptor) => context.RegisterSymbolAction(
        member => Report(member, descriptor),
        SymbolKind.Field,
        SymbolKind.Property,
        SymbolKind.Method
    )
)
{
    private static void Report(SymbolAnalysisContext context, DiagnosticDescriptor descriptor)
    {
        var member = context.Symbol;
        if (IsNamedHere(member) && Breaks(member))
            context.ReportDiagnostic(
                Diagnostic.Create(
                    descriptor,
                    member.AuthoredLocation(context.Options),
                    member.Name,
                    IsConstant(member)
                        ? "a const. Write it in capitals, such as MAX_BODY_BYTES."
                        : "no const. Write it with small letters, for capitals say that a value never changes."
                )
            );
    }

    /// <summary>Whether the member has a name that its author chose; the members of an enumeration are left out.</summary>
    private static bool IsNamedHere(ISymbol member) =>
        member.ContainingType.TypeKind != TypeKind.Enum
        && !member.IsImplicitlyDeclared
        && member.CanBeReferencedByName
        && !member.IsImposed();

    private static bool Breaks(ISymbol member) =>
        IsConstant(member)
            ? member.Name.Any(char.IsLower)
            : IsInCapitals(member.Name);

    private static bool IsConstant(ISymbol member) =>
        member is IFieldSymbol { IsConst: true };

    /// <summary>Whether the name is in capitals, which a single letter such as X does not tell.</summary>
    private static bool IsInCapitals(string name) =>
        name.Count(char.IsUpper) > 1 && !name.Any(char.IsLower);
}
