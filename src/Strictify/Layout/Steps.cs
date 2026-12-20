using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Strictify.Layout;

/// <summary>How many calls and constructions the chain that ends here takes, one after the other.</summary>
public sealed class Steps(ExpressionSyntax end) : IScalar<int>
{
    public int Value() =>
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
}
