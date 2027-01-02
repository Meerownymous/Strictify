using Microsoft.CodeAnalysis;
using Snippers.Types;
using Xunit;

namespace Snippers.Tests.Types;

public sealed class ClassQuestionRuleTests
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
    public void Rule_ReportsAQuestionForAClass(string member) =>
        Assert.Equal(
            ["SNIP1022_ClassQuestion"],
            new ReportedIds(new ClassQuestionRule(), $"class Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("string Named(object post) => post.GetType().Name;")]
    [InlineData("System.Type Named() => GetType();")]
    [InlineData("System.Type Named(string post) => System.Type.GetType(post);")]
    [InlineData("string Named(System.Exception fault) => ((object)fault).GetType().Name;")]
    [InlineData("string Named(System.Exception fault) { object failed = fault; return failed.GetType().Name; }")]
    [InlineData("string Named(System.Exception fault) => fault.Data is { } data ? data.GetType().Name : \"\";")]
    [InlineData("string Named<T>(T post) => post.GetType().Name;")]
    [InlineData("string Named(System.Exception fault) => this?.GetType().Name;")]
    [InlineData("string Named(System.Exception fault) => fault.GetType().GetType().Name;")]
    public void Rule_ReportsACallThatAsksForTheClass(string member) =>
        Assert.Equal(
            ["SNIP1022_ClassQuestion"],
            new ReportedIds(new ClassQuestionRule(), $"class Posts {{ {member} }}")
        );

    [Theory]
    [InlineData("string Named(System.Exception fault) => fault.GetType().Name;")]
    [InlineData("string Named(System.IO.IOException fault) => fault.GetType().Name;")]
    [InlineData("string Named(System.Exception fault) => fault?.GetType().Name;")]
    [InlineData("string Named(System.Exception fault) => fault.InnerException?.GetType().Name;")]
    [InlineData("string Named<T>(T fault) where T : System.Exception => fault.GetType().Name;")]
    [InlineData("string Named<T, TFault>(T fault) where T : TFault where TFault : System.IO.IOException => fault.GetType().Name;")]
    [InlineData("class Late : System.Exception { } string Named(Late fault) => fault.GetType().Name;")]
    [InlineData("class Late : System.Exception { string Name => GetType().Name; }")]
    [InlineData("\n#nullable enable\nstring Named(System.Exception? fault) => fault?.GetType().Name ?? \"\";\n")]
    [InlineData("\n#nullable enable\nstring Named(System.Exception? fault) => fault!.GetType().Name;\n")]
    public void Rule_PassesACallThatAsksAnExceptionForItsClass(string member) =>
        Assert.Empty(new ReportedIds(new ClassQuestionRule(), $"class Posts {{ {member} }}"));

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
        Assert.Empty(new ReportedIds(new ClassQuestionRule(), $"class Posts {{ {member} }}"));

    [Fact]
    public void Rule_PassesAnExtendedPropertyPatternOnAValue() =>
        Assert.Empty(
            new ReportedIds(
                new ClassQuestionRule(),
                "class Posts { string Title => \"\"; bool Blank(Posts posts) => posts is { Title.Length: 0 }; }"
            )
        );

    [Fact]
    public void Rule_ReportsAClassInAnExtendedPropertyPattern() =>
        Assert.Equal(
            ["SNIP1022_ClassQuestion"],
            new ReportedIds(
                new ClassQuestionRule(),
                "class Posts { Posts Next => this; object Title => \"\"; bool Is(Posts posts) => posts is { Next.Title: string }; }"
            )
        );

    [Theory]
    [InlineData("string Named() => nameof(Posts);")]
    [InlineData("System.Type Named() => typeof(Posts);")]
    [InlineData("object Named(System.Reflection.Assembly posts) => posts.GetType(\"Posts\");")]
    [InlineData("bool Same(object post) => post.Equals(this);")]
    [InlineData("string GetType(int likes) => \"own\"; string Named() => GetType(3);")]
    public void Rule_PassesWhatTheCompilerKnows(string member) =>
        Assert.Empty(new ReportedIds(new ClassQuestionRule(), $"class Posts {{ {member} }}"));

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
    [InlineData("OneOf.OneOf<string, int> Outcome => \"\"; bool Stale(Posts posts) => posts is { Outcome.Value: string };")]
    [InlineData("public interface IPayment { } bool Is(OneOf.OneOf<IPayment, string> outcome) => outcome.Value is IPayment;")]
    public void Rule_PassesAClassPatternOnTheValueOfAOneOf(string member) =>
        Assert.Empty(new UnionReadIds(new ClassQuestionRule(), $"class Posts {{ {member} }}"));

    [Fact]
    public void Rule_PassesAClassPatternOnTheValueOfAClassOfOneOfBase() =>
        Assert.Empty(
            new UnionReadIds(
                new ClassQuestionRule(),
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
    [InlineData("public interface IPayment { } public sealed class CardPayment : IPayment { } class Posts { bool Is(OneOf.OneOf<IPayment, string> outcome) => outcome.Value is CardPayment; }")]
    [InlineData("public interface IPayment { } public sealed class CardPayment : IPayment { } class Posts { bool Is(OneOf.OneOf<IPayment, string> outcome) => outcome is { Value: CardPayment }; }")]
    [InlineData("public interface IPayment { } public sealed class CardPayment : IPayment { } class Posts { int Fee(OneOf.OneOf<IPayment, string> outcome) => outcome.Value switch { CardPayment => 1, _ => 0 }; }")]
    [InlineData("class Posts { bool Is(OneOf.OneOf<System.Exception, int> outcome) => outcome.Value is System.IO.IOException; }")]
    [InlineData("class Posts { OneOf.OneOf<string, int> Outcome => \"\"; bool Is(Posts posts) => posts is { Outcome.Value: bool }; }")]
    [InlineData("class Posts { bool Is(OneOf.OneOf<string, int> first, OneOf.OneOf<string, int> second) => (first.Value, second.Value) is (string, _); }")]
    public void Rule_ReportsAQuestionOnAnythingButTheValueOfAOneOf(string snippet) =>
        Assert.Equal(
            ["SNIP1022_ClassQuestion"],
            new UnionReadIds(new ClassQuestionRule(), snippet)
        );

    [Theory]
    [InlineData("bool Is(object post) => new[] { post }.OfType<string>().Any();")]
    [InlineData("bool Is(object post) => new object[] { post }.OfType<string>().Any();")]
    [InlineData("bool Is(object post) => (new[] { post }).OfType<string>().Any();")]
    [InlineData("bool Is(object post) => new List<object> { post }.OfType<string>().Any();")]
    [InlineData("bool Is(object post) => Enumerable.OfType<string>(new[] { post }).Any();")]
    [InlineData("bool Is(string post) => new object[] { post }.OfType<Posts>().Any();")]
    [InlineData("string Text(object post) => new[] { post }.Cast<string>().First();")]
    [InlineData("bool Is(object post) => ((object[])[post]).OfType<string>().Any();")]
    public void Rule_ReportsAFilterOfOneObjectByItsClass(string member) =>
        Assert.Equal(
            ["SNIP1022_ClassQuestion"],
            new ReportedIds(
                new ClassQuestionRule(),
                $"using System.Collections.Generic; using System.Linq; class Posts {{ {member} }}"
            )
        );

    [Theory]
    [InlineData("int Texts(IEnumerable<object> posts) => posts.OfType<string>().Count();")]
    [InlineData("int Texts(object first, object second) => new[] { first, second }.OfType<string>().Count();")]
    [InlineData("int Present(string post) => new[] { post }.OfType<string>().Count();")]
    [InlineData("IEnumerable<object> Boxed(string post) => new[] { post }.Cast<object>();")]
    [InlineData("int Texts(object[] posts) => new List<object>(posts).OfType<string>().Count();")]
    [InlineData("int OfType<T>(object[] posts) => 0; int Own(object post) => OfType<string>(new[] { post });")]
    public void Rule_PassesAFilterOfManyAndOneThatLeavesNullOut(string member) =>
        Assert.Empty(
            new ReportedIds(
                new ClassQuestionRule(),
                $"using System.Collections.Generic; using System.Linq; class Posts {{ {member} }}"
            )
        );

    [Theory]
    [InlineData("bool Is(System.Linq.Expressions.Expression asked) => asked is System.Linq.Expressions.MemberExpression;")]
    [InlineData("bool Is(System.Linq.Expressions.Expression asked) => asked is System.Linq.Expressions.MemberExpression { Member.Name: \"Title\" };")]
    [InlineData("string Named(System.Exception fault) => fault switch { System.IO.IOException => \"disk\", _ => \"other\" };")]
    [InlineData("bool Is(System.Exception fault) => fault is System.IO.IOException broken && broken.HResult > 0;")]
    [InlineData("bool Is(System.Exception fault) => fault is { InnerException: System.IO.IOException };")]
    [InlineData("class Late : System.Exception { } bool Is(System.Exception fault) => fault is Late;")]
    [InlineData("bool Is(Xunit.Abstractions.IMessageSinkMessage message) => message is Xunit.Abstractions.IDiagnosticMessage;")]
    public void Rule_PassesAQuestionToAThirdPartyApi(string member) =>
        Assert.Empty(new ReportedIds(new ClassQuestionRule(), $"class Posts {{ {member} }}"));

    [Theory]
    [InlineData("bool Is(object fault) => fault is System.IO.IOException;")]
    [InlineData("bool Is(System.Collections.Generic.IEnumerable<int> likes) => likes is System.Collections.Generic.List<int>;")]
    [InlineData("bool Is(System.IO.Stream content) => content is System.IO.MemoryStream;")]
    public void Rule_ReportsAQuestionThatNoThirdPartyApiPoses(string member) =>
        Assert.Equal(
            ["SNIP1022_ClassQuestion"],
            new ReportedIds(new ClassQuestionRule(), $"class Posts {{ {member} }}")
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new ClassQuestionRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
