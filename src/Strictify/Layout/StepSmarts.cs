using System;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>The steps of an expression: the calls and constructions it takes.</summary>
public static class StepSmarts
{
    /// <summary>Whether the expression is built on another one ahead of it, as a call on its receiver.</summary>
    public static bool IsLink(this ExpressionSyntax expression) =>
        expression is InvocationExpressionSyntax call && !call.IsNameOf() ||
        expression is MemberAccessExpressionSyntax or ElementAccessExpressionSyntax or ConditionalAccessExpressionSyntax or
            MemberBindingExpressionSyntax or ElementBindingExpressionSyntax ||
        expression.IsKind(SyntaxKind.SuppressNullableWarningExpression);

    /// <summary>The expression that a link is built on.</summary>
    public static ExpressionSyntax Receiver(this ExpressionSyntax link) =>
        link switch
        {
            InvocationExpressionSyntax call => call.Expression,
            MemberAccessExpressionSyntax access => access.Expression,
            ElementAccessExpressionSyntax element => element.Expression,
            ConditionalAccessExpressionSyntax access => access.WhenNotNull,
            PostfixUnaryExpressionSyntax postfix => postfix.Operand,
            _ => link.BoundAccess().Expression
        };

    /// <summary>The conditional access whose "?" is ahead of the member or the element.</summary>
    public static ConditionalAccessExpressionSyntax BoundAccess(this ExpressionSyntax binding) =>
        binding.Ancestors()
            .OfType<ConditionalAccessExpressionSyntax>()
            .First(access => access.WhenNotNull.Span.Contains(binding.Span));

    /// <summary>Whether the expression is called by the one around it.</summary>
    public static bool IsCalled(this ExpressionSyntax expression) =>
        expression.Parent is InvocationExpressionSyntax call && call.Expression == expression;

    /// <summary>Whether the expression gives a name as text, which the compiler settles.</summary>
    public static bool IsNameOf(this InvocationExpressionSyntax call) =>
        call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" };

    /// <summary>Whether the expression is a value written down, which is no step of its own.</summary>
    public static bool IsWrittenDown(this ExpressionSyntax expression) =>
        expression is LiteralExpressionSyntax or InterpolatedStringExpressionSyntax or TypeOfExpressionSyntax or
            SizeOfExpressionSyntax or DefaultExpressionSyntax ||
        expression is InvocationExpressionSyntax call && call.IsNameOf() ||
        expression is ParenthesizedExpressionSyntax && expression.StepDepth() == 0 && expression.Steps() == 0;

    /// <summary>How many calls and constructions the chain that ends here takes, one after the other.</summary>
    public static int Steps(this ExpressionSyntax end) =>
        end switch
        {
            AwaitExpressionSyntax wait => wait.Expression.Steps(),
            ParenthesizedExpressionSyntax group => group.Expression.Steps(),
            PostfixUnaryExpressionSyntax postfix => postfix.Operand.Steps(),
            BaseObjectCreationExpressionSyntax => 1,
            InvocationExpressionSyntax call when call.IsNameOf() => 0,
            InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax or MemberBindingExpressionSyntax } call =>
                call.Expression.Steps() + 1,
            InvocationExpressionSyntax => 1,
            _ => end.IsLink()
                ? end.Receiver()
                    .Steps()
                : 0
        };

    /// <summary>
    /// How deep steps with arguments lie inside each other: a lambda takes one level off its body, and a target-typed
    /// construction is a value.
    /// </summary>
    public static int StepDepth(this SyntaxNode node) =>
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
            .Select(StepDepth)
            .DefaultIfEmpty(0)
            .Max();
}
