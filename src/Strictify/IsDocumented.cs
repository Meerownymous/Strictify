using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify;

/// <summary>Whether the symbol carries a doc comment of any kind, an inheritdoc included.</summary>
public sealed class IsDocumented(ISymbol symbol) : IFact
{
    public bool Holds() =>
        // GetDocumentationCommentXml is empty in a project that writes no documentation file, so the text is read.
        symbol.DeclaringSyntaxReferences
            .SelectMany(part =>
                part.GetSyntax()
                    .AncestorsAndSelf()
                    .OfType<MemberDeclarationSyntax>()
                    .Take(1)
            ).SelectMany(declaration => declaration.GetLeadingTrivia())
            .Any(trivia => trivia.IsDocComment());
}
