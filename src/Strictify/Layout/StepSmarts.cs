using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>The steps of an expression: the calls and constructions it takes.</summary>
public static class StepSmarts
{
    /// <summary>Whether the expression is built on another one ahead of it, as a call on its receiver.</summary>
    public static bool IsLink(this ExpressionSyntax expression) =>
        new IsLink(expression)
            .Holds();

    /// <summary>The expression that a link is built on.</summary>
    public static ExpressionSyntax Receiver(this ExpressionSyntax link) =>
        new Receiver(link)
            .Value();

    /// <summary>The conditional access whose "?" is ahead of the member or the element.</summary>
    public static ConditionalAccessExpressionSyntax BoundAccess(this ExpressionSyntax binding) =>
        new BoundAccess(binding)
            .Value();

    /// <summary>Whether the expression is called by the one around it.</summary>
    public static bool IsCalled(this ExpressionSyntax expression) =>
        new IsCalled(expression)
            .Holds();

    /// <summary>Whether the expression gives a name as text.</summary>
    public static bool IsNameOf(this InvocationExpressionSyntax call) =>
        new IsNameOf(call)
            .Holds();

    /// <summary>Whether the expression is a value the code spells out, such as a literal, a typeof or a nameof.</summary>
    public static bool IsSpelledOut(this ExpressionSyntax expression) =>
        new IsSpelledOut(expression)
            .Holds();

    /// <summary>How many calls and constructions the chain that ends here takes, one after the other.</summary>
    public static int Steps(this ExpressionSyntax end) =>
        new Steps(end)
            .Value();

    /// <summary>
    /// How deep steps with arguments lie inside each other: a lambda takes one level off its body, and a target-typed
    /// construction is a value.
    /// </summary>
    public static int StepDepth(this SyntaxNode node) =>
        new StepDepth(node)
            .Value();
}
