using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Flow;

/// <summary>Whether the code behind the declaration could pass over the node, as over an arm of a conditional.</summary>
public sealed class IsSkippable(SyntaxNode node, StatementSyntax declaration) : IFact
{
    public bool Holds() =>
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

    private static bool IsShortCut(SyntaxKind binaryKind) =>
        binaryKind is SyntaxKind.LogicalAndExpression or SyntaxKind.LogicalOrExpression or SyntaxKind.CoalesceExpression;
}
