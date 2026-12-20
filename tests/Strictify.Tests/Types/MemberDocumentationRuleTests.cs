using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class MemberDocumentationRuleTests
{
    [Theory]
    [InlineData("int Count();")]
    [InlineData("int Count { get; }")]
    [InlineData("string this[int index] { get; }")]
    [InlineData("event System.Action Added;")]
    public void Rule_ReportsAnInterfaceMemberWithoutDocComment(string member) =>
        Assert.Equal(
            ["STRICT1015"],
            new ReportedIds(
                new MemberDocumentationRule(),
                $$"""
                /// <summary>The posts of a blog.</summary>
                public interface IPosts { {{member}} }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAnExtensionMethodWithoutDocComment() =>
        Assert.Equal(
            ["STRICT1015"],
            new ReportedIds(
                new MemberDocumentationRule(),
                """
                /// <summary>The smarts of a text.</summary>
                public static class TextSmarts { public static int Length(this string text) => text.Length; }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAPartialExtensionMethodOnce() =>
        Assert.Equal(
            ["STRICT1015"],
            new ReportedIds(
                new MemberDocumentationRule(),
                """
                /// <summary>The smarts of a text.</summary>
                public static partial class TextSmarts
                {
                    public static partial int Length(this string text);
                    public static partial int Length(this string text) => text.Length;
                }
                """
            )
        );

    [Theory]
    [InlineData("/// <summary>The number of letters.</summary>", "")]
    [InlineData("", "/// <summary>The number of letters.</summary>")]
    public void Rule_PassesAPartialExtensionMethodWithOneDocComment(string atDeclaration, string atBody) =>
        Assert.Empty(
            new ReportedIds(
                new MemberDocumentationRule(),
                $$"""
                /// <summary>The smarts of a text.</summary>
                public static partial class TextSmarts
                {
                    {{atDeclaration}}
                    public static partial int Length(this string text);
                    {{atBody}}
                    public static partial int Length(this string text) => text.Length;
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnInterfaceMethodWithADocComment() =>
        Assert.Empty(
            new ReportedIds(
                new MemberDocumentationRule(),
                """
                /// <summary>The posts of a blog.</summary>
                public interface IPosts
                {
                    /// <summary>The number of posts.</summary>
                    int Count();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesADocCommentInAProjectWithoutDocumentationFile() =>
        Assert.Empty(
            new ReportedIds(
                new MemberDocumentationRule(),
                [
                    CSharpSyntaxTree.ParseText(
                        """
                        public interface IPosts
                        {
                            /// <summary>The number of posts.</summary>
                            int Count();
                        }
                        """,
                        new CSharpParseOptions(documentationMode: DocumentationMode.None)
                    )
                ]
            )
        );

    [Fact]
    public void Rule_PassesAnExtensionMethodWithADocComment() =>
        Assert.Empty(
            new ReportedIds(
                new MemberDocumentationRule(),
                """
                /// <summary>The smarts of a text.</summary>
                public static class TextSmarts
                {
                    /// <summary>The number of letters.</summary>
                    public static int Length(this string text) => text.Length;
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAMemberItsInterfaceDocuments() =>
        Assert.Empty(
            new ReportedIds(
                new MemberDocumentationRule(),
                """
                /// <summary>The posts of a blog.</summary>
                public interface IPosts
                {
                    /// <summary>The number of posts.</summary>
                    int Count();
                }
                /// <summary>Posts in memory.</summary>
                public sealed class RamPosts : IPosts { public int Count() => 0; }
                """
            )
        );

    [Theory]
    [InlineData("public sealed class RamPosts { public override string ToString() => \"posts\"; }")]
    [InlineData("public sealed class RamPosts { private interface IDraft { int Words(); } }")]
    [InlineData("public static class TextSmarts { public static int Length(string text) => text.Length; }")]
    [InlineData("static class TextSmarts { public static int Length(this string text) => text.Length; }")]
    [InlineData("interface IPosts { int Count(); }")]
    [InlineData("public interface IPosts : System.IDisposable { void System.IDisposable.Dispose() { } }")]
    [InlineData("public sealed class PostTests { [Xunit.Fact] public void Counts() { } }")]
    public void Rule_PassesEveryOtherMember(string snippet) =>
        Assert.Empty(
            new ReportedIds(new MemberDocumentationRule(), snippet)
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new MemberDocumentationRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
