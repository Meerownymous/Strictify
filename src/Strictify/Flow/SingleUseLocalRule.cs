using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Flow;

/// <summary>A rule that reports a local that is read once, where its value could be written in its place.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class SingleUseLocalRule() : RuleEnvelope(
    "STRICT3002",
    "A local that is read once is written where it is read",
    "'{0}' is read once. Write its value where it is read.",
    DiagnosticSeverity.Warning,
    (context, descriptor) => context.RegisterSyntaxNodeAction(
        node => Report(node, (LocalDeclarationStatementSyntax)node.Node, descriptor),
        SyntaxKind.LocalDeclarationStatement
    )
)
{
    private static void Report(SyntaxNodeAnalysisContext context, LocalDeclarationStatementSyntax statement, DiagnosticDescriptor descriptor)
    {
        if (!statement.IsConst && statement.UsingKeyword.IsKind(SyntaxKind.None))
            foreach (var local in statement.Declaration.Variables.Where(local => IsReplaceable(context.SemanticModel, statement, local)))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        local.GetLocation(),
                        local.Identifier.ValueText
                    )
                );
    }

    /// <summary>Whether the local is given a value and read once, at a place where the value could stand.</summary>
    private static bool IsReplaceable(SemanticModel model, LocalDeclarationStatementSyntax statement, VariableDeclaratorSyntax local) =>
        local.Initializer is { Value: { } value } &&
        KeepsItsType(model, value) &&
        !IsInDisabledCode(statement, local) &&
        Reads(model, statement, local) is { Count: 1 } reads &&
        IsReached(statement, value, reads[0]) &&
        !IsVariable(model, value, reads[0]) &&
        FitsThePlace(value, reads[0]) &&
        IsStill(model, statement, local, value, reads[0]);

    /// <summary>Whether the value has the type of the local by itself, as a lambda or a converted number has not.</summary>
    private static bool KeepsItsType(SemanticModel model, ExpressionSyntax value) =>
        model.GetTypeInfo(value) is { Type: { } own } typing &&
        SymbolEqualityComparer.Default.Equals(own, typing.ConvertedType);

    /// <summary>Whether code that another build compiles, in an #if, names the local too.</summary>
    private static bool IsInDisabledCode(LocalDeclarationStatementSyntax statement, VariableDeclaratorSyntax local) =>
        Scope(statement)
            .DescendantTrivia()
            .Any(trivia =>
                trivia.IsKind(SyntaxKind.DisabledTextTrivia) &&
                trivia.ToString()
                    .Contains(local.Identifier.ValueText)
            );

    /// <summary>The places that name the local.</summary>
    private static IReadOnlyList<IdentifierNameSyntax> Reads(SemanticModel model, LocalDeclarationStatementSyntax statement, VariableDeclaratorSyntax local) =>
        Scope(statement)
            .DescendantNodes()
            .OfType<IdentifierNameSyntax>()
            .Where(name =>
                name.Identifier.ValueText == local.Identifier.ValueText &&
                SymbolEqualityComparer.Default.Equals(
                    model.GetSymbolInfo(name)
                        .Symbol,
                    model.GetDeclaredSymbol(local)
                )
            ).ToList();

    /// <summary>The code that sees the local: all sections of a switch, where one of them declares it.</summary>
    private static SyntaxNode Scope(LocalDeclarationStatementSyntax statement) =>
        statement.Ancestors()
            .First(node => node is not SwitchSectionSyntax);

    /// <summary>Whether the place is reached once, with nothing but declarations between, and shares no await with the value.</summary>
    private static bool IsReached(LocalDeclarationStatementSyntax statement, ExpressionSyntax value, IdentifierNameSyntax read) =>
        Following(statement, read) is { Count: > 0 } following &&
        following.Take(following.Count - 1)
            .All(IsAwaitlessDeclaration) &&
        !read.Ancestors()
            .TakeWhile(node => node != statement.Parent)
            .Any(node => IsRepeating(node, read) || node is BlockSyntax or TryStatementSyntax or LockStatementSyntax) &&
        !(value.Awaits() && following[following.Count - 1].Awaits());

    /// <summary>The statements behind the declaration, up to the one that holds the place.</summary>
    private static IReadOnlyList<StatementSyntax> Following(LocalDeclarationStatementSyntax statement, IdentifierNameSyntax read) =>
        statement.Ancestors()
            .First()
            .ChildNodes()
            .OfType<StatementSyntax>()
            .Where(sibling => sibling.SpanStart > statement.SpanStart && sibling.SpanStart <= read.SpanStart)
            .ToList();

    private static bool IsAwaitlessDeclaration(StatementSyntax statement) =>
        statement is LocalDeclarationStatementSyntax declaration &&
        declaration.UsingKeyword.IsKind(SyntaxKind.None) &&
        !declaration.Awaits();

    /// <summary>Whether the node runs what it holds at the place more than once, or later.</summary>
    private static bool IsRepeating(SyntaxNode node, IdentifierNameSyntax read) =>
        node.IsNestedCallable() ||
        node is WhileStatementSyntax or DoStatementSyntax or ForStatementSyntax or QueryExpressionSyntax ||
        node is CommonForEachStatementSyntax loop && !loop.Expression.Span.Contains(read.Span);

    /// <summary>Whether the place needs a variable: it assigns, refers to or names the local, or changes the struct in it.</summary>
    private static bool IsVariable(SemanticModel model, ExpressionSyntax value, IdentifierNameSyntax read) =>
        read.Parent is AssignmentExpressionSyntax assignment && assignment.Left == read ||
        read.Parent is PrefixUnaryExpressionSyntax or PostfixUnaryExpressionSyntax or RefExpressionSyntax ||
        read.Parent is ArgumentSyntax argument && !argument.RefKindKeyword.IsKind(SyntaxKind.None) ||
        read.Ancestors()
            .OfType<InvocationExpressionSyntax>()
            .Any(call => call.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" }) ||
        model.GetTypeInfo(value).Type is { IsValueType: true, IsReadOnly: false } && IsChanged(read);

    /// <summary>Whether a member of the local is called or assigned.</summary>
    private static bool IsChanged(IdentifierNameSyntax read) =>
        read.Parent is MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax } access && access.Expression == read ||
        read.Ancestors()
            .OfType<AssignmentExpressionSyntax>()
            .Any(assignment => assignment.Left.Span.Contains(read.Span));

    /// <summary>Whether the language lets the value stand at the place.</summary>
    private static bool FitsThePlace(ExpressionSyntax value, IdentifierNameSyntax read) =>
        !value.DescendantNodes()
            .Any(node => node is SingleVariableDesignationSyntax) &&
        !(
            read.Ancestors()
                .Any(node => node is InterpolationSyntax) &&
            value.ToString()
                .Any(sign => sign is '"' or '\'' or '\n')
        );

    /// <summary>Whether the value is the same at the place, and the code around runs as before: no call changes its turn.</summary>
    private static bool IsStill(
        SemanticModel model,
        LocalDeclarationStatementSyntax statement,
        VariableDeclaratorSyntax local,
        ExpressionSyntax value,
        IdentifierNameSyntax read
    )
    {
        var between = Between(statement, local, read)
            .ToList();
        return !between.Any(node => node.Assigns()) &&
            !(between.Any(node => node.Acts()) && (value.Acts() || value.ReadsState(model))) &&
            !(value.Acts() && read.IsSkippable(statement)) &&
            // A compound assignment reads its target ahead of the value.
            !(value.Awaits() && IsInCompoundAssignment(read));
    }

    /// <summary>What is evaluated after the value and ahead of the place.</summary>
    private static IEnumerable<SyntaxNode> Between(LocalDeclarationStatementSyntax statement, VariableDeclaratorSyntax local, IdentifierNameSyntax read) =>
        statement.Declaration.Variables
            .SkipWhile(other => other != local)
            .Skip(1)
            .Concat(
                Following(statement, read)
                    .SelectMany(following => following.Evaluated())
                    .Where(node => node.Span.End <= read.SpanStart)
            );

    /// <summary>Whether the place lies in a compound assignment such as +=.</summary>
    private static bool IsInCompoundAssignment(IdentifierNameSyntax read) =>
        read.Ancestors()
            .Any(node => node is AssignmentExpressionSyntax && !node.IsKind(SyntaxKind.SimpleAssignmentExpression));
}
