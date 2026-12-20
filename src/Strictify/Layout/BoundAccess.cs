using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>The conditional access whose "?" is ahead of the member or the element.</summary>
public sealed class BoundAccess(ExpressionSyntax binding) : IScalar<ConditionalAccessExpressionSyntax>
{
    public ConditionalAccessExpressionSyntax Value() =>
        binding.Ancestors()
            .OfType<ConditionalAccessExpressionSyntax>()
            .First(access => access.WhenNotNull.Span.Contains(binding.Span));
}
