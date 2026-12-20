using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>Whether the node reads an element, or a property or field that could change.</summary>
public sealed class ReadsState(SyntaxNode node, SemanticModel model) : IFact
{
    public bool Holds() =>
        node.Evaluated()
            .Any(part =>
                part is ElementAccessExpressionSyntax ||
                part is SimpleNameSyntax && model.GetSymbolInfo(part).Symbol is
                    IPropertySymbol or IFieldSymbol { IsConst: false, IsReadOnly: false }
            );
}
