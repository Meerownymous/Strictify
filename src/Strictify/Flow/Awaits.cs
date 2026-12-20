using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>Whether the node awaits anywhere in it.</summary>
public sealed class Awaits(SyntaxNode node) : IFact
{
    public bool Holds() =>
        node.DescendantNodesAndSelf()
            .Any(part => part is AwaitExpressionSyntax);
}
