using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class TypeDocumentationRuleTests
{
    [Theory]
    [InlineData("public sealed class RamPosts : System.IDisposable { public void Dispose() { } }")]
    [InlineData("public interface IPosts { int Count(); }")]
    [InlineData("public sealed record Post(string Text);")]
    [InlineData("public struct Price { }")]
    [InlineData("public enum Currency { Euro }")]
    [InlineData("public delegate int Priced(string order);")]
    [InlineData("public static partial class Program { }")]
    public void Rule_ReportsAPublicTypeWithoutDocComment(string snippet) =>
        Assert.Equal(
            ["STRICT1014"],
            new ReportedIds(new TypeDocumentationRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsAPublicTypeNestedInADocumentedType() =>
        Assert.Equal(
            ["STRICT1014"],
            new ReportedIds(
                new TypeDocumentationRule(),
                """
                /// <summary>The posts of a blog.</summary>
                public sealed class BlogPosts
                {
                    public sealed record Draft(string Text);
                }
                """
            )
        );

    [Theory]
    [InlineData("/// <summary>A post.</summary>\npublic sealed record Post(string Text);")]
    [InlineData("/// <inheritdoc/>\npublic sealed record Post(string Text);")]
    [InlineData("/// <summary>A post.</summary>\npublic partial class Post { }\npublic partial class Post { }")]
    [InlineData("sealed class RamPosts { }")]
    [InlineData("file class RamPosts { }")]
    public void Rule_PassesADocumentedTypeAndAHiddenOne(string snippet) =>
        Assert.Empty(
            new ReportedIds(new TypeDocumentationRule(), snippet)
        );

    [Fact]
    public void Rule_PassesADocCommentInAProjectWithoutDocumentationFile() =>
        Assert.Empty(
            new ReportedIds(
                new TypeDocumentationRule(),
                [
                    CSharpSyntaxTree.ParseText(
                        "/// <summary>A post.</summary>\npublic sealed record Post(string Text);",
                        new CSharpParseOptions(documentationMode: DocumentationMode.None)
                    )
                ]
            )
        );

    [Theory]
    [InlineData("public sealed class PostTests { [Xunit.Fact] public void Counts() { } }")]
    [InlineData("public sealed class PostTests { public class WhenEmpty { [Xunit.Fact] public void Counts() { } } }")]
    public void Rule_PassesATestClass(string snippet) =>
        Assert.Empty(
            new ReportedIds(new TypeDocumentationRule(), snippet)
        );

    [Fact]
    public void Rule_PassesATestClassThatInheritsItsTests() =>
        Assert.Empty(
            new ReportedIds(
                new TypeDocumentationRule(),
                """
                public abstract class PostsTests { [Xunit.Fact] public void Counts() { } }
                public sealed class RamPostsTests : PostsTests { }
                """
            )
        );

    [Fact]
    public void Rule_PassesAPublicTypeNestedInAPrivateType() =>
        Assert.Empty(
            new ReportedIds(
                new TypeDocumentationRule(),
                """
                /// <summary>The posts of a blog.</summary>
                public sealed class BlogPosts
                {
                    private sealed class Draft { public sealed class Text { } }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesTheProgramThatAGeneratedFileMakesPublic() =>
        Assert.DoesNotContain(
            "STRICT1014",
            new ReportedIds(
                new TypeDocumentationRule(),
                [
                    CSharpSyntaxTree.ParseText("System.Console.WriteLine();", path: "Program.cs"),
                    CSharpSyntaxTree.ParseText("public partial class Program { }", path: "Program.g.cs")
                ]
            )
        );

    [Fact]
    public void Rule_ReportsAtTheAuthoredPartOfAType() =>
        Assert.Equal(
            ["Post.cs"],
            new ReportedDiagnostics(
                new TypeDocumentationRule(),
                [
                    CSharpSyntaxTree.ParseText("public partial class Post { }", path: "Post.g.cs"),
                    CSharpSyntaxTree.ParseText("public partial class Post { }", path: "Post.cs")
                ]
            ).Select(diagnostic => $"{diagnostic.Location.SourceTree?.FilePath}")
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new TypeDocumentationRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
