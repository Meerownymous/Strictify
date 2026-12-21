using Microsoft.CodeAnalysis;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class TypeTestRuleTests
{
    [Theory]
    [InlineData("bool Is(object post) => post is string;")]
    [InlineData("bool Is(object post) => post is not string;")]
    [InlineData("bool Is(object post) => post is Posts;")]
    [InlineData("bool Is(object post) => post is not Posts;")]
    [InlineData("int Length(object post) => post is string text ? text.Length : 0;")]
    [InlineData("bool Is(object post) => post is string _;")]
    [InlineData("string Named(object post) => post switch { string => \"text\", _ => \"other\" };")]
    [InlineData("string Named(object post) => post switch { Posts => \"posts\", _ => \"other\" };")]
    [InlineData("string Named(object post) { switch (post) { case string: return \"text\"; default: return \"other\"; } }")]
    [InlineData("string Named(object post) { switch (post) { case Posts: return \"posts\"; default: return \"other\"; } }")]
    [InlineData("bool Blank(object post) => post is System.Exception { Message: \"\" };")]
    [InlineData("bool Blank(object post) => post is string { Length: 0 };")]
    public void Rule_ReportsATypeTestAndAPatternWithAType(string member) =>
        Assert.Equal(
            ["STRICT1022"],
            new ReportedIds(new TypeTestRule(), $"class Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("string Named(object post) => post.GetType().Name;")]
    [InlineData("string Named(System.Exception fault) => fault.GetType().Name;")]
    [InlineData("System.Type Named() => GetType();")]
    [InlineData("System.Type Named(string post) => System.Type.GetType(post);")]
    public void Rule_ReportsACallOfGetType(string member) =>
        Assert.Equal(
            ["STRICT1022"],
            new ReportedIds(new TypeTestRule(), $"class Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("bool Absent(string post) => post is null;")]
    [InlineData("bool Present(string post) => post is { };")]
    [InlineData("bool Denied(bool read) => read is false;")]
    [InlineData("bool Blank(string post) => post is { Length: 0 };")]
    [InlineData("bool Blank(string post) => post is { Length: var length } && length == 0;")]
    [InlineData("bool Any(string post) => post is var text;")]
    [InlineData("bool Is(System.DayOfWeek day) => day is System.DayOfWeek.Monday;")]
    [InlineData("bool Is(System.DayOfWeek day) => day is not System.DayOfWeek.Monday;")]
    [InlineData("const int LIMIT = 3; bool Is(int likes) => likes is LIMIT;")]
    [InlineData("bool Is(int likes) => likes is > 3 and < 9;")]
    [InlineData("bool Is(int[] likes) => likes is [1, .., var last];")]
    [InlineData("bool Is((int, int) likes) => likes is (1, _);")]
    [InlineData("string Named(System.DayOfWeek day) => day switch { System.DayOfWeek.Monday => \"first\", _ => \"other\" };")]
    public void Rule_PassesAPatternOnAValue(string member) =>
        Assert.Empty(
            new ReportedIds(new TypeTestRule(), $"class Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("string Named() => nameof(Posts);")]
    [InlineData("System.Type Named() => typeof(Posts);")]
    [InlineData("object Named(System.Reflection.Assembly posts) => posts.GetType(\"Posts\");")]
    [InlineData("bool Same(object post) => post.Equals(this);")]
    [InlineData("string GetType(int likes) => \"own\"; string Named() => GetType(3);")]
    public void Rule_PassesWhatTheCompilerKnows(string member) =>
        Assert.Empty(
            new ReportedIds(new TypeTestRule(), $"class Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("bool Stale(OneOf.OneOf<string, int> outcome) => outcome is { Value: string };")]
    [InlineData("int Length(OneOf.OneOf<string, int> outcome) => outcome is { Value: string text } ? text.Length : 0;")]
    [InlineData("bool Young(OneOf.OneOf<string, System.Exception> outcome) => outcome is { Value: System.Exception { Message: \"\" } };")]
    [InlineData("bool Stale(OneOf.OneOf<string, int> outcome) => outcome.Value is string;")]
    [InlineData("bool Fresh(OneOf.OneOf<string, int> outcome) => outcome.Value is not string;")]
    [InlineData("int Length(OneOf.OneOf<string, int> outcome) => outcome.Value is string text ? text.Length : 0;")]
    [InlineData("string Named(OneOf.OneOf<string, int> outcome) => outcome.Value switch { string => \"text\", int number => \"number\", _ => \"other\" };")]
    [InlineData("string Named(OneOf.OneOf<string, int> outcome) { switch (outcome.Value) { case string: return \"text\"; case int number: return \"number\"; default: return \"other\"; } }")]
    [InlineData("bool Known(OneOf.OneOf<string, int, bool> outcome) => outcome is { Value: string or int };")]
    [InlineData("bool Stale(OneOf.OneOfBase<string, int> outcome) => outcome is { Value: string };")]
    public void Rule_PassesATypePatternOnTheValueOfAOneOf(string member) =>
        Assert.Empty(
            new UnionReadIds(new TypeTestRule(), $"class Posts {{ {member} }}")
        );

    [Fact]
    public void Rule_PassesATypePatternOnTheValueOfAClassOfOneOfBase() =>
        Assert.Empty(
            new UnionReadIds(
                new TypeTestRule(),
                """
                public class Found(int id) : OneOf.OneOfBase<int, string>(id);
                class Posts { bool Missing(Found found) => found is { Value: string }; }
                """
            )
        );

    [Theory]
    [InlineData("public sealed class Box { public object Value => 1; } class Posts { bool Is(Box box) => box is { Value: string }; }")]
    [InlineData("public sealed class Box { public object Value => 1; } class Posts { bool Is(Box box) => box.Value is string; }")]
    [InlineData("namespace Results { public readonly struct OneOf<T0, T1> { public object Value => 1; } } class Posts { bool Is(Results.OneOf<string, int> outcome) => outcome.Value is string; }")]
    [InlineData("class Posts { bool Is(OneOf.IOneOf outcome) => outcome.Value is string; }")]
    [InlineData("public sealed class Box { public object Value => 1; } class Posts { bool Is(OneOf.OneOf<Box, int> outcome) => outcome is { Value: Box { Value: string } }; }")]
    [InlineData("class Posts { bool Is(object outcome) => outcome is OneOf.OneOf<string, int>; }")]
    [InlineData("class Posts { string Named(OneOf.OneOf<string, int> outcome) => outcome.Value.GetType().Name; }")]
    [InlineData("public interface IPayment { } public sealed class CardPayment : IPayment { } class Posts { decimal Fee(IPayment payment) => payment is CardPayment ? 0.3m : 0m; }")]
    public void Rule_ReportsATypeTestOnAnythingButTheValueOfAOneOf(string snippet) =>
        Assert.Equal(
            ["STRICT1022"],
            new UnionReadIds(new TypeTestRule(), snippet)
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new TypeTestRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
