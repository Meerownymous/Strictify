using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>The methods, operators and properties with a body that an author wrote into a class.</summary>
public sealed class AuthoredBehaviour(INamedTypeSymbol type, AnalyzerOptions options) : IEnumerable<ISymbol>
{
    public IEnumerator<ISymbol> GetEnumerator() =>
        type.GetMembers()
            .Where(member => !member.IsImplicitlyDeclared && Behaves(member) && IsAuthored(member))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Whether an author wrote the member, and no tool that adds to the class.</summary>
    private bool IsAuthored(ISymbol member) =>
        member.DeclaringSyntaxReferences.Any(part => !part.SyntaxTree.IsGenerated(options));

    private static bool Behaves(ISymbol member) =>
        member switch
        {
            IMethodSymbol method => method.MethodKind is MethodKind.Ordinary
                or MethodKind.UserDefinedOperator
                or MethodKind.Conversion
                or MethodKind.ExplicitInterfaceImplementation,
            IPropertySymbol property => property.DeclaringSyntaxReferences
                .Select(part => part.GetSyntax())
                .OfType<PropertyDeclarationSyntax>()
                .Any(HasBody),
            _ => false
        };

    private static bool HasBody(PropertyDeclarationSyntax property) =>
        property.ExpressionBody is not null ||
        property.AccessorList is { } list &&
        list.Accessors.Any(accessor => accessor.Body is not null || accessor.ExpressionBody is not null);
}
