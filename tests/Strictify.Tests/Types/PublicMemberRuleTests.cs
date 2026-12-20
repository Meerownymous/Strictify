using Microsoft.CodeAnalysis;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class PublicMemberRuleTests
{
    [Theory]
    [InlineData("public sealed class Invoice(string number) { public string Number { get; } = number; }")]
    [InlineData("public sealed class Invoice { public string Number { get; set; } = \"7\"; }")]
    [InlineData("public sealed class Invoice { public int Total; }")]
    [InlineData("public sealed class Invoice { public const int DUE_DAYS = 14; }")]
    [InlineData("public sealed class Invoice { public event System.Action Paid { add { } remove { } } }")]
    public void Rule_ReportsWhatShowsTheInsides(string snippet) =>
        Assert.Equal(
            ["STRICT1010"],
            new ReportedIds(new PublicMemberRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class Invoice : System.IDisposable { public void Dispose() { } public void Pay() { } }")]
    [InlineData("public sealed class Invoice { public static string Greeting() => \"Hello\"; }")]
    [InlineData("public static class TitleSmarts { public static int Length(this string title) => 0; public static string Greeting() => \"Hello\"; }")]
    public void Rule_ReportsAMethodNoInterfaceDefines(string snippet) =>
        Assert.Equal(
            ["STRICT1010"],
            new ReportedIds(new PublicMemberRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsAPropertyOfAnInterface() =>
        Assert.Equal(
            ["STRICT1010"],
            new ReportedIds(new PublicMemberRule(), "public interface INumbered { string Number { get; } }")
        );

    [Theory]
    [InlineData("public int Gross => Net * 2;")]
    [InlineData("public int Gross() => Net * 2;")]
    public void Rule_ReportsTheBehaviourOfARecord(string member) =>
        Assert.Equal(
            ["STRICT1010"],
            new ReportedIds(
                new PublicMemberRule(),
                $$"""public sealed record Total(int Net) { {{member}} }"""
            )
        );

    [Theory]
    [InlineData("public interface INumbered { string Number { get; } }", "'INumbered.Number' is a property of an interface.")]
    [InlineData("public sealed class Invoice { public string Number { get; } = \"7\"; }", "'Invoice.Number' shows what its object holds.")]
    [InlineData("public sealed class Invoice { public void Pay() { } }", "'Invoice.Pay' is public, and no interface defines it.")]
    [InlineData("public sealed record Total(int Net) { public int Gross => Net * 2; }", "'Total.Gross' gives a record public behaviour.")]
    public void Rule_NamesTheMemberAndItsBreach(string snippet, string message) =>
        Assert.StartsWith(
            message,
            new ReportedDiagnostics(new PublicMemberRule(), snippet)
                .Single()
                .GetMessage()
        );

    [Theory]
    [InlineData("public sealed class Invoice(System.IDisposable inner) : System.IDisposable { public void Dispose() => inner.Dispose(); }")]
    [InlineData("public interface INumber { string Number(); } public sealed class Invoice : INumber { string INumber.Number() => \"7\"; }")]
    [InlineData("public interface INumber { string Number(); } public abstract class Invoice : INumber { public abstract string Number(); }")]
    [InlineData("public interface INumber<T> { T Number(T first); } public sealed class Invoice<T> : INumber<T> { public T Number(T first) => first; }")]
    public void Rule_PassesWhatAnInterfaceDefines(string snippet) =>
        Assert.Empty(
            new ReportedIds(new PublicMemberRule(), snippet)
        );

    [Fact]
    public void Rule_PassesAPropertyThatAnInterfaceOfAPackageDefines() =>
        Assert.Empty(
            new ReportedIds(
                new PublicMemberRule(),
                """
                using System.Collections;
                using System.Collections.Generic;
                using System.Linq;
                public sealed class Totals : IReadOnlyCollection<int>
                {
                    public int Count => 0;
                    public IEnumerator<int> GetEnumerator() => Enumerable.Empty<int>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """
            )
        );

    [Theory]
    [InlineData("public sealed class Invoice { public override string ToString() => \"7\"; }")]
    [InlineData("public sealed class Invoice { private int total = 7; private int Total() => total; }")]
    [InlineData("public enum Payment { Open, Paid }")]
    public void Rule_PassesAnOverrideAndWhatIsPrivate(string snippet) =>
        Assert.Empty(
            new ReportedIds(new PublicMemberRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed record Invoice(string Number);")]
    [InlineData("public sealed record Invoice { public required string Number { get; init; } }")]
    public void Rule_PassesTheValuesOfARecord(string snippet) =>
        Assert.Empty(
            new ReportedIds(new PublicMemberRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class InvoiceTests { [Xunit.Fact] public void Invoice_IsDue() { } }")]
    [InlineData("public sealed class InvoiceTests { [Xunit.Theory] [Xunit.InlineData(1)] public void Invoice_IsDue(int day) { } }")]
    public void Rule_PassesATest(string snippet) =>
        Assert.Empty(
            new ReportedIds(new PublicMemberRule(), snippet)
        );

    [Fact]
    public void Rule_PassesAnExtensionMethod() =>
        Assert.Empty(
            new ReportedIds(new PublicMemberRule(), "public static class TitleSmarts { public static int Length(this string title) => 0; }")
        );

    [Theory]
    [InlineData("public sealed class InvoicedAttribute : System.Attribute { public string Currency { get; set; } = \"EUR\"; public int Days; }")]
    [InlineData("public ref struct Digits { public int Length() => 0; }")]
    [InlineData("public static class Program { public static void Main() { } }")]
    public void Rule_PassesWhatTheLanguageAsksFor(string snippet) =>
        Assert.Empty(
            new ReportedIds(new PublicMemberRule(), snippet)
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new PublicMemberRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
