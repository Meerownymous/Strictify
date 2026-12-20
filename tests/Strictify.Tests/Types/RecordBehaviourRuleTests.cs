using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class RecordBehaviourRuleTests
{
    [Theory]
    [InlineData("public string Label() => Number;")]
    [InlineData("public string Label => Number.ToUpper();")]
    [InlineData("public string Label { get { return Number; } }")]
    [InlineData("public override string ToString() => Number;")]
    [InlineData("public static Invoice operator +(Invoice left, Invoice right) => left;")]
    [InlineData("public static implicit operator string(Invoice invoice) => invoice.Number;")]
    public void Rule_ReportsARecordWithBehaviour(string member) =>
        Assert.Equal(
            ["STRICT1009"],
            new ReportedIds(
                new RecordBehaviourRule(),
                $$"""public sealed record Invoice(string Number) { {{member}} }"""
            )
        );

    [Fact]
    public void Rule_ReportsARecordThatAnswersAnInterface() =>
        Assert.Equal(
            ["STRICT1009"],
            new ReportedIds(
                new RecordBehaviourRule(),
                """
                public interface ILabel { string Label(); }
                public sealed record Invoice(string Number) : ILabel { string ILabel.Label() => Number; }
                """
            )
        );

    [Theory]
    [InlineData("public sealed record Invoice(string Number);")]
    [InlineData("public readonly record struct Invoice(string Number);")]
    [InlineData("public sealed record Invoice(string Number) { public int Total { get; init; } = 7; }")]
    [InlineData("public sealed record Invoice(string Number, int Total) { public Invoice(string number) : this(number, 0) { } }")]
    public void Rule_PassesARecordOfValues(string snippet) =>
        Assert.Empty(
            new ReportedIds(new RecordBehaviourRule(), snippet)
        );

    [Fact]
    public void Rule_PassesAClassWithBehaviour() =>
        Assert.Empty(
            new ReportedIds(new RecordBehaviourRule(), "public sealed class Invoice { public string Number() => \"7\"; }")
        );

    [Fact]
    public void Rule_PassesWhatAGeneratedFileAddsToARecord() =>
        Assert.Empty(
            new ReportedIds(
                new RecordBehaviourRule(),
                [
                    CSharpSyntaxTree.ParseText("public sealed partial record Invoice(string Number);", path: "Invoice.cs"),
                    CSharpSyntaxTree.ParseText(
                        "public sealed partial record Invoice { public string AsJson() => Number; }",
                        path: "Invoice.g.cs"
                    )
                ]
            )
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new RecordBehaviourRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
