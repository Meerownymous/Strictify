using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Testing;
using Xunit;

namespace Strictify.Tests.Testing;

public sealed class TestClassRuleTests
{
    [Theory]
    [InlineData("private int count;")]
    [InlineData("private static readonly int count = 1;")]
    [InlineData("private const int AGE_YEARS = 36;")]
    [InlineData("private string Name => \"Ada\";")]
    [InlineData("private event System.Action Greeted;")]
    [InlineData("private void Prepare() { }")]
    [InlineData("private static string Name() => \"Ada\";")]
    [InlineData("public static int Prepare() => 1;")]
    [InlineData("public void Dispose() { }")]
    [InlineData("public PersonTests() { }")]
    [InlineData("public sealed record Wish(int Id);")]
    [InlineData("private sealed record Wish(int Id);")]
    [InlineData("private enum Wish { Small }")]
    [InlineData("private delegate void Wish();")]
    public void Rule_ReportsAMemberThatIsNoTest(string member) =>
        Assert.Equal(
            ["STRICT5001"],
            new ReportedIds(
                new TestClassRule(),
                $$"""public sealed class PersonTests { [Xunit.Fact] public void Greets() { } {{member}} }"""
            )
        );

    [Fact]
    public void Rule_ReportsAPrimaryConstructor() =>
        Assert.Equal(
            ["STRICT5001"],
            new ReportedIds(
                new TestClassRule(),
                "public sealed class PersonTests(string name) { [Xunit.Fact] public void Greets() => Xunit.Assert.Empty(name); }"
            )
        );

    [Theory]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Theory, Xunit.InlineData(1)] public void Greets(int age) { } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { int Age() => 36; Age(); } }")]
    [InlineData("public sealed class PersonTests : System.IDisposable { [Xunit.Fact] public void Greets() { } void System.IDisposable.Dispose() { } }")]
    [InlineData("public sealed class Person { private const int AGE_YEARS = 36; private int age; private void Greet() { } private sealed record Wish(int Id); }")]
    public void Rule_PassesATestClassThatHoldsTests_AndAnyOtherClass(string snippet) =>
        Assert.Empty(
            new ReportedIds(new TestClassRule(), snippet)
        );

    [Fact]
    public void Rule_PassesTheGeneratedPartOfATestClass() =>
        Assert.Empty(
            new ReportedIds(
                new TestClassRule(),
                [
                    CSharpSyntaxTree.ParseText("public partial class PersonTests { [Xunit.Fact] public void Greets() { } }", path: "PersonTests.cs"),
                    CSharpSyntaxTree.ParseText("public partial class PersonTests { private int count; }", path: "PersonTests.g.cs")
                ]
            )
        );

    [Theory]
    [InlineData("private sealed record Wish(int Id);", "'PersonTests.Wish' is no test.")]
    [InlineData("public PersonTests() { }", "'PersonTests.PersonTests()' is no test.")]
    public void Rule_NamesTheMember(string member, string message) =>
        Assert.StartsWith(
            message,
            new ReportedDiagnostics(
                new TestClassRule(),
                $$"""public sealed class PersonTests { [Xunit.Fact] public void Greets() { } {{member}} }"""
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new TestClassRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
