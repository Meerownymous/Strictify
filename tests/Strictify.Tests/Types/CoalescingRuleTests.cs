using Microsoft.CodeAnalysis;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class CoalescingRuleTests
{
    [Theory]
    [InlineData("string Text(string post) => post ?? \"none\";", "Drop the '??',")]
    [InlineData("string Text(string post) => post ?? throw new System.ArgumentException();", "Drop the '??',")]
    [InlineData("void Keep(ref string post) { post ??= \"none\"; }", "Drop the '??=',")]
    public void Rule_ReportsCoalescingByItsSign(string member, string message) =>
        Assert.StartsWith(
            message,
            new ReportedDiagnostics(new CoalescingRule(), $"class Posts {{ {member} }}")
                .Single()
                .GetMessage()
        );

    [Theory]
    [InlineData("string Text(string post) => post;")]
    [InlineData("string Text(bool draft) => draft ? \"draft\" : \"post\";")]
    [InlineData("int? Length(string post) => post?.Length;")]
    [InlineData("string Text() => \"??\";")]
    public void Rule_PassesCodeWithoutCoalescing(string member) =>
        Assert.Empty(
            new ReportedIds(new CoalescingRule(), $"class Posts {{ {member} }}")
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new CoalescingRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
