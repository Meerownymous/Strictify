using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>Whether the node assigns a variable or a member anywhere in it.</summary>
public sealed class Assigns(SyntaxNode node) : IFact
{
    public bool Holds() =>
        node.Evaluated()
            .Any(IsAssigning);

    private static bool IsAssigning(SyntaxNode node) =>
        node is AssignmentExpressionSyntax ||
        node is ArgumentListSyntax list && list.Arguments.Any(HandsOverAVariable) ||
        node.IsKind(SyntaxKind.PreIncrementExpression) ||
        node.IsKind(SyntaxKind.PreDecrementExpression) ||
        node.IsKind(SyntaxKind.PostIncrementExpression) ||
        node.IsKind(SyntaxKind.PostDecrementExpression);

    /// <summary>Whether the call may change a variable that was there before it, through ref or out.</summary>
    private static bool HandsOverAVariable(ArgumentSyntax argument) =>
        argument.RefKindKeyword.Kind() is SyntaxKind.RefKeyword or SyntaxKind.OutKeyword &&
        argument.Expression is not DeclarationExpressionSyntax;
}
