using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Types;

/// <summary>The abstract classes of the code that are named an envelope, those of packages and of the SDK left out.</summary>
public sealed class AuthoredEnvelopes(Compilation compilation, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        compilation.SourceModule
            .ReferencedAssemblySymbols
            .Append(compilation.Assembly)
            .Where(assembly => assembly.IsOfTheCode(compilation, options))
            .SelectMany(assembly => Envelopes(assembly.GlobalNamespace))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IEnumerable<INamedTypeSymbol> Envelopes(INamespaceSymbol space) =>
        space.GetTypeMembers()
            .Where(type =>
                type.TypeKind == TypeKind.Class
                && type.IsAbstract
                && type.Name.EndsWith("Envelope", StringComparison.Ordinal)
            ).Concat(
                space.GetNamespaceMembers()
                    .SelectMany(Envelopes)
            );
}
