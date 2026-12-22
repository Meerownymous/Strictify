using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>What happens when a piece of code is evaluated.</summary>
public static class EvaluationSmarts
{
    /// <summary>The node and all it holds, the bodies of nested callables left out.</summary>
    public static IEnumerable<SyntaxNode> Evaluated(this SyntaxNode node) => new EvaluatedNodes(node);

    /// <summary>Whether the node is a lambda, an anonymous method or a local function.</summary>
    public static bool IsNestedCallable(this SyntaxNode node) =>
        new IsNestedCallable(node)
            .Holds();

    /// <summary>Whether the node awaits anywhere in it.</summary>
    public static bool Awaits(this SyntaxNode node) =>
        new Awaits(node)
            .Holds();

    /// <summary>Whether the node calls, constructs, awaits or assigns something.</summary>
    public static bool Acts(this SyntaxNode node) =>
        new Acts(node)
            .Holds();

    /// <summary>Whether the node assigns a variable or a member anywhere in it.</summary>
    public static bool Assigns(this SyntaxNode node) =>
        new Assigns(node)
            .Holds();

    /// <summary>Whether the node reads an element, or a property or field that could change.</summary>
    public static bool ReadsState(this SyntaxNode node, SemanticModel model) =>
        new ReadsState(node, model)
            .Holds();

    /// <summary>Whether the code behind the declaration could pass over the node, as over an arm of a conditional.</summary>
    public static bool IsSkippable(this SyntaxNode node, StatementSyntax declaration) =>
        new IsSkippable(node, declaration)
            .Holds();
}
