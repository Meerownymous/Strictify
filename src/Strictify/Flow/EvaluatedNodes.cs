using System.Collections;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace Strictify.Flow;

/// <summary>The node and all it holds, the bodies of nested callables left out.</summary>
public sealed class EvaluatedNodes(SyntaxNode node) : IEnumerable<SyntaxNode>
{
    public IEnumerator<SyntaxNode> GetEnumerator() =>
        node.DescendantNodesAndSelf(part => !part.IsNestedCallable())
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
