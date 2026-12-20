using System;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Strictify;

/// <summary>A rule with a page of its own, which leaves out generated code.</summary>
public abstract class RuleEnvelope(DiagnosticDescriptor descriptor, Action<AnalysisContext, DiagnosticDescriptor> registration)
    : DiagnosticAnalyzer
{
    public RuleEnvelope(
        string id,
        string title,
        string message,
        DiagnosticSeverity harshSeverity,
        Action<AnalysisContext, DiagnosticDescriptor> registration
    ) : this(
        new DiagnosticDescriptor(
            id,
            title,
            message,
            "Strictify",
            harshSeverity,
            isEnabledByDefault: true,
            helpLinkUri: $"https://github.com/Meerownymous/Strictify/blob/main/docs/rules/{id}.md"
        ),
        registration
    )
    { }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        registration(context, descriptor);
    }
}
