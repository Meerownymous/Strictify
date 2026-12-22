using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>Facts about a symbol: where its author declared it, and what it is.</summary>
public static class SymbolSmarts
{
    /// <summary>The first place where an author declared the symbol, its parts in generated files passed over.</summary>
    public static Location AuthoredLocation(this ISymbol symbol, AnalyzerOptions options) =>
        new AuthoredLocation(symbol, options)
            .Value();

    /// <summary>Whether the symbol is a method that xunit runs as a test.</summary>
    public static bool IsTest(this ISymbol member) =>
        new IsTest(member)
            .Holds();

    /// <summary>Whether the class declares a test.</summary>
    public static bool HoldsTests(this INamedTypeSymbol type) =>
        new HoldsTests(type)
            .Holds();

    /// <summary>Whether xunit finds tests in the class: its own, inherited ones, or those of a class nested in it.</summary>
    public static bool IsTestClass(this INamedTypeSymbol type) =>
        new IsTestClass(type)
            .Holds();

    /// <summary>Whether the symbol is public, and everything around it too.</summary>
    public static bool IsPubliclyVisible(this ISymbol symbol) =>
        new IsPubliclyVisible(symbol)
            .Holds();

    /// <summary>Whether the symbol carries a doc comment of any kind, an inheritdoc included.</summary>
    public static bool IsDocumented(this ISymbol symbol) =>
        new IsDocumented(symbol)
            .Holds();

    /// <summary>Whether the assembly is a project of the code: a package and the SDK deliver every other one.</summary>
    public static bool IsOfTheCode(this IAssemblySymbol assembly, Compilation compilation, AnalyzerOptions options) =>
        new IsOfTheCode(assembly, compilation, options)
            .Holds();
}
