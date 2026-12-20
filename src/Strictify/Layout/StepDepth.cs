using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>
/// How deep steps with arguments lie inside each other: a lambda takes one level off its body, and a target-typed
/// construction is a value.
/// </summary>
public sealed class StepDepth(SyntaxNode node) : IScalar<int>
{
    public int Value() =>
        node switch
        {
            InterpolatedStringExpressionSyntax => 0,
            AnonymousFunctionExpressionSyntax function => Math.Max(
                0,
                DepthWithin(function) - 1
            ),
            ImplicitObjectCreationExpressionSyntax creation => DepthWithin(creation),
            ObjectCreationExpressionSyntax creation => Math.Max(
                DepthOfCall(creation.ArgumentList),
                creation.Initializer is { } initializer ? DepthWithin(initializer) : 0
            ),
            InvocationExpressionSyntax call when call.IsNameOf() => 0,
            InvocationExpressionSyntax call => new[]
            {
                DepthOfCall(call.ArgumentList),
                call.Expression.StepDepth(),
                call.Steps() > 1 ? 1 : 0
            }.Max(),
            _ => DepthWithin(node)
        };

    /// <summary>The depth of a step with these arguments: none where it takes none.</summary>
    private static int DepthOfCall(ArgumentListSyntax? list) =>
        list is { Arguments.Count: > 0 }
            ? 1 + list.Arguments.Max(argument => argument.StepDepth())
            : 0;

    private static int DepthWithin(SyntaxNode node) =>
        node.ChildNodes()
            .Select(child => child.StepDepth())
            .DefaultIfEmpty(0)
            .Max();
}
