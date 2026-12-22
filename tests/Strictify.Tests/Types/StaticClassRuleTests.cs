using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class StaticClassRuleTests
{
    [Theory]
    [InlineData("public static class InvoiceDays { public const int DUE_DAYS = 14; }")]
    [InlineData("public static class InvoiceSums { public static decimal Total(decimal net) => net * 1.19m; }")]
    public void Rule_ReportsAStaticClassWithoutExtensions(string snippet) =>
        Assert.Equal(
            ["STRICT1001"],
            new ReportedIds(new StaticClassRule(), snippet)
        );

    [Fact]
    public void Rule_PassesAStaticClassHoldingExtensions() =>
        Assert.Empty(
            new ReportedIds(
                new StaticClassRule(),
                "public static class TitleSmarts { public static string Shouted(this string title) => title.ToUpper(); }"
            )
        );

    [Theory]
    [InlineData("public static class Program { private static void Main(string[] args) { } }")]
    [InlineData("public static class Program { public static async System.Threading.Tasks.Task<int> Main() => await System.Threading.Tasks.Task.FromResult(0); }")]
    public void Rule_PassesTheClassThatStartsTheProgram(string snippet) =>
        Assert.Empty(
            new ReportedIds(new StaticClassRule(), snippet)
        );

    [Fact]
    public void Rule_PassesATestClass() =>
        Assert.Empty(
            new ReportedIds(
                new StaticClassRule(),
                "public static class InvoiceTests { [Xunit.Fact] public static void Invoice_IsDue() { } }"
            )
        );

    [Fact]
    public void Rule_PassesAClassThatIsNotStatic() =>
        Assert.Empty(
            new ReportedIds(new StaticClassRule(), "public sealed class Invoice { }")
        );
}
