using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>What happens when a piece of code is evaluated.</summary>
public static class EvaluationSmarts
{
    /// <summary>The node and all it holds, the bodies of nested callables left out.</summary>
    public static IEnumerable<SyntaxNode> Evaluated(this SyntaxNode node) =>
        node.DescendantNodesAndSelf(part => !part.IsNestedCallable());

    /// <summary>Whether the node is a lambda, an anonymous method or a local function.</summary>
    public static bool IsNestedCallable(this SyntaxNode node) =>
        node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax;

    /// <summary>Whether it awaits anywhere in it.</summary>
    public static bool Awaits(this SyntaxNode node) =>
        node.DescendantNodesAndSelf()
            .Any(part => part is AwaitExpressionSyntax);

    /// <summary>Whether it calls, constructs, awaits or assigns something, which another piece of code could notice.</summary>
    public static bool Acts(this SyntaxNode node) =>
        node.Evaluated()
            .Any(part =>
                part is InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax or AwaitExpressionSyntax ||
                part.IsAssigning()
            );

    /// <summary>Whether it assigns a variable or a member anywhere in it.</summary>
    public static bool Assigns(this SyntaxNode node) =>
        node.Evaluated()
            .Any(IsAssigning);

    /// <summary>Whether it reads an element, or a property or field that could change.</summary>
    public static bool ReadsState(this SyntaxNode node, SemanticModel model) =>
        node.Evaluated()
            .Any(part =>
                part is ElementAccessExpressionSyntax ||
                part is SimpleNameSyntax && model.GetSymbolInfo(part).Symbol is
                    IPropertySymbol or IFieldSymbol { IsConst: false, IsReadOnly: false }
            );

    /// <summary>Whether the code behind the declaration could pass over the node, as over an arm of a conditional.</summary>
    public static bool IsSkippable(this SyntaxNode node, StatementSyntax declaration) =>
        node.AncestorsAndSelf()
            .TakeWhile(part => part.Parent != declaration.Parent)
            .Any(part =>
                part.Parent switch
                {
                    ConditionalExpressionSyntax conditional => part != conditional.Condition,
                    ConditionalAccessExpressionSyntax access => part != access.Expression,
                    BinaryExpressionSyntax binary => part == binary.Right && IsShortCut(binary.Kind()),
                    AssignmentExpressionSyntax assignment => assignment.IsKind(SyntaxKind.CoalesceAssignmentExpression),
                    IfStatementSyntax choice => part != choice.Condition,
                    ElseClauseSyntax or SwitchSectionSyntax or SwitchExpressionArmSyntax => true,
                    _ => false
                }
            );

    private static bool IsAssigning(this SyntaxNode node) =>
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

    private static bool IsShortCut(SyntaxKind binaryKind) =>
        binaryKind is SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression or SyntaxKind.CoalesceExpression;
}
