using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify.Names;

/// <summary>A rule on each name that its declaration chose, which reports every fault found in it.</summary>
public abstract class NameRuleEnvelope(
    string id,
    string title,
    string message,
    DiagnosticSeverity harshSeverity,
    Func<ISymbol, IEnumerable<object[]>> nameAsFaults
) : RuleEnvelope(
    id,
    title,
    message,
    harshSeverity,
    (context, descriptor) => context.RegisterSyntaxNodeAction(
        declaration => Report(declaration, nameAsFaults, descriptor),
        SyntaxKind.ClassDeclaration,
        SyntaxKind.StructDeclaration,
        SyntaxKind.RecordDeclaration,
        SyntaxKind.RecordStructDeclaration,
        SyntaxKind.InterfaceDeclaration,
        SyntaxKind.EnumDeclaration,
        SyntaxKind.EnumMemberDeclaration,
        SyntaxKind.DelegateDeclaration,
        SyntaxKind.MethodDeclaration,
        SyntaxKind.LocalFunctionStatement,
        SyntaxKind.PropertyDeclaration,
        SyntaxKind.EventDeclaration,
        SyntaxKind.VariableDeclarator,
        SyntaxKind.SingleVariableDesignation,
        SyntaxKind.ForEachStatement,
        SyntaxKind.Parameter,
        SyntaxKind.TypeParameter
    )
)
{
    private static void Report(
        SyntaxNodeAnalysisContext context,
        Func<ISymbol, IEnumerable<object[]>> nameAsFaults,
        DiagnosticDescriptor descriptor
    )
    {
        if (context.SemanticModel.GetDeclaredSymbol(context.Node, context.CancellationToken) is { } symbol
            && IsFirstAuthored(symbol, context)
            && !symbol.IsImposed()
        )
            foreach (var fault in nameAsFaults(symbol))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        descriptor,
                        symbol.AuthoredLocation(context.Options),
                        fault
                    )
                );
    }

    /// <summary>Whether the declaration is the first written one, for each part of a partial class declares its name.</summary>
    private static bool IsFirstAuthored(ISymbol symbol, SyntaxNodeAnalysisContext context) =>
        context.Node.GetLocation() is var declaration
        && symbol.AuthoredLocation(context.Options) is var first
        && declaration.SourceTree == first.SourceTree
        && declaration.SourceSpan.Contains(first.SourceSpan);
}
