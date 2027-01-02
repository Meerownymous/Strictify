using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Snippers.Types;

/// <summary>Whether the code asks an exception for its class, or checks a third-party object for a third-party class.</summary>
public sealed class IsForeignQuestion(ITypeSymbol declared, ITypeSymbol asked, Compilation compilation, AnalyzerOptions options)
    : FactEnvelope(() =>
        declared is INamedTypeSymbol given &&
        asked is INamedTypeSymbol wanted &&
        (IsFailure(given) || TellsApartByClass(given) && !IsOwn(given, compilation, options) && !IsOwn(wanted, compilation, options))
    )
{
    private static bool IsOwn(INamedTypeSymbol symbol, Compilation compilation, AnalyzerOptions options) =>
        new IsOfTheCode(symbol.ContainingAssembly, compilation, options)
            .Holds();

    private static bool IsFailure(INamedTypeSymbol symbol) =>
        new IsException(symbol)
            .Holds();

    private static bool TellsApartByClass(INamedTypeSymbol symbol) => IsExpression(symbol) || !IsOfDotNet(symbol);

    private static bool IsExpression(INamedTypeSymbol symbol) =>
        symbol.ContainingNamespace.ToDisplayString() == "System.Linq.Expressions";

    private static bool IsOfDotNet(INamedTypeSymbol symbol) =>
        new IsDotNetSigned(symbol.ContainingAssembly)
            .Holds();
}
