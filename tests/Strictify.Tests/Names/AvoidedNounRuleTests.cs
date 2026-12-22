using Microsoft.CodeAnalysis;
using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class AvoidedNounRuleTests
{
    [Theory]
    [InlineData("public class PostHandler { }")]
    [InlineData("public class PostProducer { }")]
    [InlineData("public class PostFactory { }")]
    [InlineData("public interface IPostFactory { }")]
    [InlineData("public record PostHandler(int Id);")]
    [InlineData("public struct PostHandler { }")]
    [InlineData("public class Factory { }")]
    [InlineData("public delegate void PostHandler(int id);")]
    [InlineData("public class PostEventHandler { }")]
    public void Rule_ReportsWhatEndsInAnAvoidedNoun(string snippet) =>
        Assert.Equal(
            ["STRICT4007"],
            new ReportedIds(new AvoidedNounRule(), snippet)
        );

    [Theory]
    [InlineData("public class OrderShipping { }")]
    [InlineData("public class HandlerPosts { }")]
    [InlineData("public class Handling { }")]
    [InlineData("public class Factorial { }")]
    [InlineData("public class Post { public void Handler() { } }")]
    [InlineData("public delegate void PostedEventHandler(object sender, int id);")]
    public void Rule_PassesWhatEndsInAnotherWord(string snippet) =>
        Assert.Empty(
            new ReportedIds(new AvoidedNounRule(), snippet)
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new AvoidedNounRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
