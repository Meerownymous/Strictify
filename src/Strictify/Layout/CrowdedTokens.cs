using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>Each token under this node that begins a step and shares its line with what is before it.</summary>
public sealed class CrowdedTokens(SyntaxNode root) : IEnumerable<SyntaxToken>
{
    public IEnumerator<SyntaxToken> GetEnumerator() =>
        root.DescendantNodesAndSelf(node => !IsOnePiece(node))
            .SelectMany(Starts)
            .Where(token => !token.BeginsLine())
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>Whether the node is written as one piece, whatever it calls.</summary>
    private static bool IsOnePiece(SyntaxNode node) =>
        node is InterpolatedStringExpressionSyntax or AttributeListSyntax;

    /// <summary>The tokens that the node wants at the beginning of a line.</summary>
    private static IEnumerable<SyntaxToken> Starts(SyntaxNode node) =>
        node switch
        {
            ArgumentListSyntax list => Items(list.Arguments),
            CollectionExpressionSyntax collection => Items(collection.Elements),
            LambdaExpressionSyntax { ExpressionBody: { } body } => Body(body),
            ArrowExpressionClauseSyntax arrow => Body(arrow.Expression),
            ForEachStatementSyntax loop => Body(loop.Expression),
            ForEachVariableStatementSyntax loop => Body(loop.Expression),
            ExpressionSyntax end => LaterCalls(end),
            _ => []
        };

    /// <summary>Every item of a list that holds a step, apart from a lambda that is alone in it.</summary>
    private static IEnumerable<SyntaxToken> Items(IReadOnlyList<SyntaxNode> items) =>
        items.Any(item => item.StepDepth() > 0) && !IsLoneLambda(items)
            ? items.Select(item => item.GetFirstToken())
            : [];

    private static bool IsLoneLambda(IReadOnlyList<SyntaxNode> items) =>
        items.Count == 1 && items[0] is ArgumentSyntax { Expression: AnonymousFunctionExpressionSyntax };

    /// <summary>The start of a body that holds more than one step: behind its await, unless that one begins a line.</summary>
    private static IEnumerable<SyntaxToken> Body(ExpressionSyntax body) =>
        body.StepDepth() > 1 || body.Steps() > 1
            ?
            [
                body is AwaitExpressionSyntax wait && !wait.AwaitKeyword.BeginsLine()
                    ? wait.Expression.GetFirstToken()
                    : body.GetFirstToken()
            ]
            : [];

    /// <summary>
    /// The sign of every call behind the first step of the chain that follows no closing line: none where the chain starts
    /// at a value written down.
    /// </summary>
    private static IEnumerable<SyntaxToken> LaterCalls(ExpressionSyntax end) =>
        new ChainLinks(end)
            .Where(link => link.IsLaterCall && !link.Start.IsWrittenDown() && !link.Sign.FollowsClosingLine())
            .Select(link => link.Sign);
}
