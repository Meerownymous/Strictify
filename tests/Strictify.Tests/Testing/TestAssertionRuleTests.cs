using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Testing;
using Xunit;

namespace Strictify.Tests.Testing;

public sealed class TestAssertionRuleTests
{
    [Theory]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Xunit.Assert.True(true); Xunit.Assert.False(false); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Xunit.Assert.Multiple(() => Xunit.Assert.True(true)); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Xunit.Assert.Throws<System.Exception>(() => Xunit.Assert.True(true)); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { var failure = Xunit.Assert.Throws<System.Exception>(Failing); Xunit.Assert.Equal(\"Failed\", failure.Message); } private static void Failing() { throw new System.Exception(\"Failed\"); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Xunit.Assert.True(true); Asserted(); } private static void Asserted() => Xunit.Assert.True(true); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Asserted(); Asserted(); } private static void Asserted() => Xunit.Assert.True(true); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Asserted(); Asserted(); void Asserted() => Xunit.Assert.True(true); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Asserted(); Xunit.Assert.True(true); } private static void Asserted() { Deeper(); } private static void Deeper() => Xunit.Assert.True(true); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Theory, Xunit.InlineData(1)] public void Greets(int age) { Xunit.Assert.True(true); Xunit.Assert.False(false); } }")]
    [InlineData("namespace Microsoft.CodeAnalysis.Testing { public static class AnalyzerVerifier { public static void VerifyAnalyzer() { } } } public sealed class PersonTests { [Xunit.Fact] public void Greets() { Microsoft.CodeAnalysis.Testing.AnalyzerVerifier.VerifyAnalyzer(); Xunit.Assert.True(true); } }")]
    public void Rule_ReportsATestThatAssertsMoreThanOnce(string snippet) =>
        Assert.Equal(
            ["STRICT5002"],
            new ReportedIds(new TestAssertionRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() => Xunit.Assert.True(true); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { var ada = 1; Xunit.Assert.Equal(1, ada); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() => Asserted(); private static void Asserted() => Xunit.Assert.True(true); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Asserted(); void Asserted() => Xunit.Assert.True(true); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Xunit.Assert.True(true); Looped(2); } private static void Looped(int rounds) { Looped(rounds - 1); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() { Xunit.Assert.True(true); Looped(2); } private static void Looped<T>(T round) { Looped(new[] { round }); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() => Xunit.Assert.Throws<System.Exception>(Failing); private static void Failing() { throw new System.Exception(); } }")]
    [InlineData("namespace Microsoft.CodeAnalysis.Testing { public static class AnalyzerVerifier { public static void VerifyAnalyzer() { } } } public sealed class PersonTests { [Xunit.Fact] public void Greets() => Microsoft.CodeAnalysis.Testing.AnalyzerVerifier.VerifyAnalyzer(); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() => Xunit.Assert.Equal(\"Failed\", Xunit.Assert.Throws<System.Exception>(Failing).Message); private static void Failing() { throw new System.Exception(\"Failed\"); } }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() => Xunit.Assert.Equal(1, Xunit.Assert.Single(new[] { 1 })); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() => Xunit.Assert.All(new[] { 1, 2 }, age => Xunit.Assert.True(age > 0)); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public System.Threading.Tasks.Task Greets() => Xunit.Assert.AllAsync(new[] { 1, 2 }, async age => Xunit.Assert.True(age > await System.Threading.Tasks.Task.FromResult(0))); }")]
    [InlineData("public sealed class PersonTests { [Xunit.Fact] public void Greets() => Xunit.Assert.Collection(new[] { 1, 2 }, first => Xunit.Assert.Equal(1, first), second => Xunit.Assert.Equal(2, second)); }")]
    [InlineData("namespace Xunit { public static class Assert { public static void SkipWhen(bool condition, string reason) { } } } public sealed class PersonTests { [Xunit.Fact] public void Greets() { Xunit.Assert.SkipWhen(true, \"Late\"); Xunit.Assert.SkipWhen(false, \"Early\"); } }")]
    [InlineData("public sealed class Person { public void Greet() { Xunit.Assert.True(true); Xunit.Assert.False(false); } }")]
    public void Rule_PassesATestThatAssertsOnce(string snippet) =>
        Assert.Empty(
            new ReportedIds(new TestAssertionRule(), snippet)
        );

    [Fact]
    public void Rule_PassesATestThatCallsAnotherProjectOpenInTheEditor() =>
        Assert.Empty(
            new ReportedIds(
                new TestAssertionRule(),
                [
                    CSharpSyntaxTree.ParseText(
                        "public sealed class PersonTests { [Xunit.Fact] public void Greets() { Person.Greet(); Xunit.Assert.True(true); } }"
                    )
                ],
                "",
                // An editor hands the other project over with its code.
                CSharpCompilation.Create(
                    "Project",
                    [
                        CSharpSyntaxTree.ParseText("public static class Person { public static void Greet() => System.Console.WriteLine(); }")
                    ],
                    new PlatformReferences(),
                    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                ).ToMetadataReference()
            )
        );

    [Fact]
    public void Rule_NamesTheNumberOfAssertions() =>
        Assert.StartsWith(
            "'Greets' asserts 2 times.",
            new ReportedDiagnostics(
                new TestAssertionRule(),
                "public sealed class PersonTests { [Xunit.Fact] public void Greets() { Xunit.Assert.True(true); Xunit.Assert.False(false); } }"
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new TestAssertionRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
