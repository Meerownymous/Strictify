using Microsoft.CodeAnalysis;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class OneOfMatchRuleTests
{
    [Theory]
    [InlineData("public class Order { public bool Is(OneOf.OneOf<int, string> invoice) => invoice.IsT0; }")]
    [InlineData("public class Order { public int Read(OneOf.OneOf<int, string> invoice) => invoice.AsT0; }")]
    [InlineData("public class Order { public bool Picks(OneOf.OneOf<int, string> invoice) => invoice.TryPickT0(out var number, out var text); }")]
    [InlineData("public class Order { public bool Is(OneOf.OneOf<int, string> invoice) => invoice is { IsT0: true }; }")]
    [InlineData("public class Found(int id) : OneOf.OneOfBase<int, string>(id); public class Order { public bool Is(Found found) => found.IsT1; }")]
    public void Rule_ReportsAReadByPosition(string snippet) =>
        Assert.Equal(
            ["STRICT1017"],
            new UnionReadIds(new OneOfMatchRule(), snippet)
        );

    [Theory]
    [InlineData("public class Order { public bool Is(OneOf.OneOf<int, string> invoice) => invoice.Match(number => true, _ => false); }")]
    [InlineData("public class Order { public object Read(OneOf.OneOf<int, string> invoice) => invoice.Value; }")]
    [InlineData("public class Pair { public bool IsT0 => true; } public class Order { public bool Is(Pair pair) => pair.IsT0; }")]
    public void Rule_PassesEveryOtherRead(string snippet) =>
        Assert.Empty(
            new UnionReadIds(new OneOfMatchRule(), snippet)
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new OneOfMatchRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
