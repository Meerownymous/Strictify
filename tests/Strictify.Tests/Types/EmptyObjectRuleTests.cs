using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class EmptyObjectRuleTests
{
    [Theory]
    [InlineData("public readonly record struct Paid;")]
    [InlineData("public sealed record Paid;")]
    [InlineData("public sealed class Paid { }")]
    [InlineData("public sealed class Paid { public Paid() { } }")]
    [InlineData("public interface IOutcome { } public sealed class Paid : IOutcome { }")]
    public void Rule_ReportsAClassWithoutMembers(string snippet) =>
        Assert.Equal(
            ["STRICT1008"],
            new ReportedIds(new EmptyObjectRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed record Paid(string InvoiceId);")]
    [InlineData("public sealed class Order { private int total = 1; public override string ToString() => $\"{total}\"; }")]
    public void Rule_PassesAClassWithData(string snippet) =>
        Assert.Empty(
            new ReportedIds(new EmptyObjectRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class Order { public string Number() => \"7\"; }")]
    [InlineData("public sealed class Order : System.IDisposable { void System.IDisposable.Dispose() { } }")]
    public void Rule_PassesAClassWithBehaviour(string snippet) =>
        Assert.Empty(
            new ReportedIds(new EmptyObjectRule(), snippet)
        );

    [Fact]
    public void Rule_PassesAClassThatInheritsFromABase() =>
        Assert.Empty(
            new ReportedIds(new EmptyObjectRule(), "public sealed class PaymentDeclinedException : System.Exception;")
        );

    [Theory]
    [InlineData("", "STRICT1008")]
    [InlineData("strictify.empty_types = Filter", "")]
    [InlineData("strictify.empty_types = Nothing, Filter", "")]
    [InlineData("strictify.empty_types = filter", "STRICT1008")]
    public void Rule_PassesWhatTheEditorConfigLists(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                '|',
                new ReportedIds(
                    new EmptyObjectRule(),
                    "public sealed class OrderCount { public int Count() => 0; public sealed record Filter; }",
                    editorConfig
                )
            )
        );

    [Fact]
    public void Rule_PassesAClassThatAPackageAsksFor() =>
        Assert.Empty(
            new ReportedIds(
                new EmptyObjectRule(),
                """
                public sealed class OrderFile { public int Count() => 0; }
                public sealed class OrderFileCollection : Xunit.ICollectionFixture<OrderFile> { }
                """
            )
        );

    [Theory]
    [InlineData("public sealed class OrderTests { public sealed class Paid { [Xunit.Fact] public void Total_IsZero() { } } }")]
    [InlineData("public sealed class OrderTests { public sealed class Paid { public sealed class Late { [Xunit.Fact] public void Total_IsZero() { } } } }")]
    public void Rule_PassesAClassThatNestsTestClasses(string snippet) =>
        Assert.Empty(
            new ReportedIds(new EmptyObjectRule(), snippet)
        );

    [Fact]
    public void Rule_PassesAClassThatAGeneratedFileFills() =>
        Assert.Empty(
            new ReportedIds(
                new EmptyObjectRule(),
                [
                    CSharpSyntaxTree.ParseText("public partial class Order { }", path: "Order.cs"),
                    CSharpSyntaxTree.ParseText("public partial class Order { public int Total() => 1; }", path: "Order.g.cs")
                ]
            )
        );

    [Theory]
    [InlineData("System.Console.WriteLine();")]
    [InlineData("System.Console.WriteLine(); public partial class Program { }")]
    public void Rule_PassesTopLevelStatements(string snippet) =>
        Assert.DoesNotContain(
            "STRICT1008",
            new ReportedIds(new EmptyObjectRule(), snippet)
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new EmptyObjectRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
