using Microsoft.CodeAnalysis;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class NullLiteralRuleTests
{
    [Theory]
    [InlineData("public class Post { public string Title() => null; }")]
    [InlineData("public class Post { public bool Untitled(string title) => title is null; }")]
    [InlineData("public class Post { public bool Untitled(string title) => title == null; }")]
    [InlineData("public class Post { public bool Titled(string title) => title is not null; }")]
    [InlineData("public class Post { public bool Titled(string title) => title != null; }")]
    [InlineData("public class Post { private readonly string title = null; public string Title() => title; }")]
    [InlineData("public class Post { public string Titled(string title = null) => title; }")]
    [InlineData("public class Post { public int? Likes() => null; }")]
    public void Rule_ReportsTheNullLiteral(string snippet) =>
        Assert.Equal(
            ["STRICT1016"],
            new ReportedIds(new NullLiteralRule(), snippet)
        );

    [Theory]
    [InlineData("public class Post { public string Title(string title) => title ?? string.Empty; }")]
    [InlineData("public class Post { public int? Likes() => default; }")]
    [InlineData("public class Post { public string Title() => \"null\"; }")]
    [InlineData("/// <summary>Never <see langword=\"null\"/>.</summary>\npublic class Post { }")]
    [InlineData("#nullable enable\npublic class Post { public string? Title(string? title) => title; }")]
    public void Rule_PassesWhatIsNoNullLiteral(string snippet) =>
        Assert.Empty(
            new ReportedIds(new NullLiteralRule(), snippet)
        );

    [Fact]
    public void Rule_PassesTheBorderOfAThirdPartyApiMarkedByAPragma() =>
        Assert.Empty(
            new ReportedIds(
                new NullLiteralRule(),
                """
                public class Post
                {
                    // System.Text.Json marks a property without a getter with null.
                    #pragma warning disable STRICT1016
                    public bool Readable(System.Text.Json.Serialization.Metadata.JsonPropertyInfo member) => member.Get is not null;
                    #pragma warning restore STRICT1016
                }
                """
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new NullLiteralRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );

    [Fact]
    public void Rule_NamesThePragmaThatMarksTheBorder() =>
        Assert.Contains(
            "#pragma warning disable STRICT1016",
            new NullLiteralRule()
                .SupportedDiagnostics[0]
                .MessageFormat
                .ToString()
        );
}
