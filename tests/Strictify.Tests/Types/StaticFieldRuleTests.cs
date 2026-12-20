using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class StaticFieldRuleTests
{
    [Theory]
    [InlineData("private static int count;")]
    [InlineData("private static readonly int[] sizes = { 4 };")]
    [InlineData("private static int Count { get; set; }")]
    public void Rule_ReportsWhatEveryInstanceShares(string member) =>
        Assert.Equal(
            ["STRICT1012"],
            new ReportedIds(
                new StaticFieldRule(),
                $$"""public class Orders { {{member}} }"""
            )
        );

    [Fact]
    public void Rule_NamesThePropertyInPlaceOfItsField() =>
        Assert.StartsWith(
            "Every instance shares 'Count'.",
            new ReportedDiagnostics(
                new StaticFieldRule(),
                "public class Orders { private static int Count { get; set; } }"
            ).Single()
                .GetMessage()
        );

    [Theory]
    [InlineData("public class Orders { private const int MAX_BYTES = 4; }")]
    [InlineData("public class Orders { private readonly int[] sizes = { 4 }; }")]
    [InlineData("public class Orders { private static int Bytes() => 4; }")]
    [InlineData("public class Orders { private static int Bytes => 4; }")]
    [InlineData("public enum Payment { Open, Paid }")]
    public void Rule_PassesConstantsAndWhatOneInstanceHolds(string snippet) =>
        Assert.Empty(
            new ReportedIds(new StaticFieldRule(), snippet)
        );

    [Fact]
    public void Rule_PassesWhatAGeneratedFileAddsToAClass() =>
        Assert.Empty(
            new ReportedIds(
                new StaticFieldRule(),
                [
                    CSharpSyntaxTree.ParseText("public partial class Orders { }", path: "Orders.cs"),
                    CSharpSyntaxTree.ParseText("public partial class Orders { private static int count; }", path: "Orders.g.cs")
                ]
            )
        );
}
