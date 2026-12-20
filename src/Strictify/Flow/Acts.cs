using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>Whether it calls, constructs, awaits or assigns something, which another piece of code could notice.</summary>
public sealed class Acts(SyntaxNode node) : IFact
{
    public bool Holds() =>
        node.Evaluated()
            .Any(part => part is InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax or AwaitExpressionSyntax)
        || node.Assigns();
}
