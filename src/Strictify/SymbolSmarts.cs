using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>Facts about a symbol: where its author wrote it, and what it is.</summary>
public static class SymbolSmarts
{
    /// <summary>The first place where an author wrote the symbol, its parts in generated files passed over.</summary>
    public static Location AuthoredLocation(this ISymbol symbol, AnalyzerOptions options) =>
        // The compiler drops a report that lies in a generated file.
        symbol.Locations
            .Where(location => location.SourceTree is { } file && !file.IsGenerated(options))
            .DefaultIfEmpty(symbol.Locations[0])
            .First();

    /// <summary>Whether the symbol is a method that xunit runs as a test.</summary>
    public static bool IsTest(this ISymbol member) =>
        member.GetAttributes()
            .Select(attribute => attribute.AttributeClass)
            .OfType<INamedTypeSymbol>()
            .Any(attribute =>
                new Lineage(attribute)
                    .Any(ancestor => ancestor.ToDisplayString() == "Xunit.FactAttribute")
            );

    /// <summary>Whether the class declares a test.</summary>
    public static bool HoldsTests(this INamedTypeSymbol type) =>
        type.GetMembers()
            .Any(member => member.IsTest());

    /// <summary>Whether xunit finds tests in the class: its own, inherited ones, or those of a class nested in it.</summary>
    public static bool IsTestClass(this INamedTypeSymbol type) =>
        new Lineage(type)
            .Any(ancestor => ancestor.HoldsTests())
        || type.GetTypeMembers()
            .Any(IsTestClass);

    /// <summary>Whether the symbol is public, and everything around it too.</summary>
    public static bool IsPubliclyVisible(this ISymbol symbol) =>
        symbol.DeclaredAccessibility == Accessibility.Public &&
        (symbol.ContainingType is not { } surrounding || surrounding.IsPubliclyVisible());

    /// <summary>Whether the symbol carries a doc comment of any kind, an inheritdoc included.</summary>
    public static bool IsDocumented(this ISymbol symbol) =>
        // GetDocumentationCommentXml is empty in a project that writes no documentation file, so the text is read.
        symbol.DeclaringSyntaxReferences
            .SelectMany(part =>
                part.GetSyntax()
                    .AncestorsAndSelf()
                    .OfType<MemberDeclarationSyntax>()
                    .Take(1)
            ).SelectMany(declaration => declaration.GetLeadingTrivia())
            .Any(trivia => trivia.IsDocComment());

    /// <summary>Whether the assembly is a project of the code: a package and the SDK deliver every other one.</summary>
    public static bool IsOfTheCode(this IAssemblySymbol assembly, Compilation compilation, AnalyzerOptions options) =>
        SymbolEqualityComparer.Default.Equals(assembly, compilation.Assembly) ||
        // Strictify.targets names the projects that this one references.
        new ListedNames(
            options.AnalyzerConfigOptionsProvider.GlobalOptions,
            "build_property.StrictifyProjects"
        ).Contains(assembly.Name);
}
