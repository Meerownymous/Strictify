using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class DefaultImplementationRuleTests
{
    [Theory]
    [InlineData("string Number() => \"7\";")]
    [InlineData("private string Digits() { return \"7\"; }")]
    [InlineData("string Number => \"7\";")]
    [InlineData("static IInvoice operator +(IInvoice left, IInvoice right) => left;")]
    [InlineData("event System.Action Paid { add { } remove { } }")]
    public void Rule_ReportsAMemberWithBody(string member) =>
        Assert.Equal(
            ["STRICT1005"],
            new ReportedIds(
                new DefaultImplementationRule(),
                $$"""public interface IInvoice { {{member}} }"""
            )
        );

    [Theory]
    [InlineData("string Number(); static abstract IInvoice Blank();")]
    [InlineData("string Number { get; set; }")]
    [InlineData("event System.Action Paid;")]
    [InlineData("const int DUE_DAYS = 14;")]
    [InlineData("public sealed record Line(string Product);")]
    public void Rule_PassesAnInterfaceOfDeclarations(string members) =>
        Assert.Empty(
            new ReportedIds(
                new DefaultImplementationRule(),
                $$"""public interface IInvoice { {{members}} }"""
            )
        );

    [Fact]
    public void Rule_PassesAClass() =>
        Assert.Empty(
            new ReportedIds(
                new DefaultImplementationRule(),
                "public sealed class Invoice { public string Number() => \"7\"; }"
            )
        );
}
