using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>Whether the node calls, constructs, awaits or assigns something.</summary>
public sealed class Acts(SyntaxNode node) : IFact
{
    public bool Holds() =>
        // Another piece of code could notice each of these.
        node.Evaluated()
            .Any(part => part is InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax or AwaitExpressionSyntax)
        || node.Assigns();
}
