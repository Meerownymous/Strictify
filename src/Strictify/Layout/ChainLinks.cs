using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ChainLink = (Microsoft.CodeAnalysis.SyntaxToken Sign, Microsoft.CodeAnalysis.CSharp.Syntax.ExpressionSyntax Start, bool IsLaterCall);

namespace Strictify.Layout;

/// <summary>
/// Each "." or "?." of the chain that ends in this expression, from its start on: none where the expression is part of a
/// longer chain.
/// </summary>
public sealed class ChainLinks(ExpressionSyntax end) : IEnumerable<ChainLink>
{
    public IEnumerator<ChainLink> GetEnumerator() =>
        Links()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<ChainLink> Links() =>
        end.IsLink() && !IsPart(end)
            ? Linked(
                Parts(end)
                    .Reverse()
                    .ToList()
            )
            : [];

    /// <summary>The links of the parts, the first of which is the start of the chain.</summary>
    private static IEnumerable<ChainLink> Linked(IReadOnlyList<ExpressionSyntax> parts)
    {
        var called = !IsName(parts[0]) && !parts[0].IsWrittenDown();
        foreach (var part in parts)
            foreach (var sign in Signs(part))
            {
                yield return (sign, parts[0], called && part.IsCalled());
                called |= part.IsCalled();
            }
    }

    /// <summary>The sign that leads to the part, where one does.</summary>
    private static IEnumerable<SyntaxToken> Signs(ExpressionSyntax part) =>
        part switch
        {
            MemberAccessExpressionSyntax access => [access.OperatorToken],
            MemberBindingExpressionSyntax or ElementBindingExpressionSyntax => [part.BoundAccess().OperatorToken],
            _ => []
        };

    /// <summary>The expression and each one it is built on, down to the start of the chain.</summary>
    private static IEnumerable<ExpressionSyntax> Parts(ExpressionSyntax part)
    {
        for (; part.IsLink(); part = part.Receiver())
            yield return part;
        yield return part;
    }

    private static bool IsPart(ExpressionSyntax part) =>
        part.Parent is ConditionalAccessExpressionSyntax ||
        part.Parent is ExpressionSyntax whole && whole.IsLink() && whole.Receiver() == part;

    /// <summary>Whether the start only names something, so that the first call joins it on its line.</summary>
    private static bool IsName(ExpressionSyntax start) =>
        start is SimpleNameSyntax or InstanceExpressionSyntax or PredefinedTypeSyntax or AliasQualifiedNameSyntax &&
        !start.IsCalled();
}
