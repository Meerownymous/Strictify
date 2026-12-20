using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class ClassArgumentRuleTests
{
    [Theory]
    [InlineData("public interface IPost { int Size(); } public sealed class RamPost : IPost { public int Size() => 0; } public sealed class Posts { public System.Collections.Generic.List<RamPost> All() => new(); }")]
    [InlineData("public abstract class PostEnvelope { public int Size() => 0; } public sealed class Posts { public System.Collections.Generic.List<PostEnvelope> All() => new(); }")]
    [InlineData("public sealed class RamPost { } public sealed class Posts { public System.Collections.Generic.List<System.Collections.Generic.List<RamPost>> All() => new(); }")]
    [InlineData("public sealed class RamPost { } public sealed class Posts { public object All() => System.Array.Empty<RamPost>(); }")]
    [InlineData("public sealed class RamPost { } public sealed class Likes : System.IEquatable<RamPost> { public bool Equals(RamPost other) => true; }")]
    public void Rule_ReportsAClassAsTypeArgument(string snippet) =>
        Assert.Equal(
            ["STRICT1019"],
            new ReportedIds(new ClassArgumentRule(), snippet)
        );

    [Theory]
    [InlineData("public interface IPost { int Size(); } public sealed class Posts { public System.Collections.Generic.List<IPost> All() => new(); }")]
    [InlineData("public sealed record Post(string Text); public sealed class Posts { public System.Collections.Generic.List<Post> All() => new(); }")]
    [InlineData("public struct Post { } public sealed class Posts { public System.Collections.Generic.List<Post> All() => new(); }")]
    [InlineData("public enum Mood { Glad } public sealed class Posts { public System.Collections.Generic.List<Mood> All() => new(); }")]
    [InlineData("public sealed class Posts { public System.Collections.Generic.List<string> All() => new(); }")]
    [InlineData("public sealed class Posts<T> where T : class { public System.Collections.Generic.List<T> All() => new(); }")]
    public void Rule_PassesWhatIsNoClassOfTheCode(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ClassArgumentRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class Price : System.IEquatable<Price> { public bool Equals(Price other) => true; }")]
    [InlineData("public sealed class Price : System.IEquatable<Price> { bool System.IEquatable<Price>.Equals(Price other) => true; }")]
    [InlineData("public sealed class Price<T> : System.IComparable<Price<T>> { public int CompareTo(Price<T> other) => 0; }")]
    public void Rule_PassesAClassThatNamesItselfInItsContract(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ClassArgumentRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class PaymentDeclinedException : System.Exception { } public sealed class Payments { public object All() => Xunit.Record.Exception(() => Xunit.Assert.Throws<PaymentDeclinedException>(() => { })); }")]
    [InlineData("public sealed class DraftAttribute : System.Attribute { } public sealed class Posts { public object Mark(System.Reflection.MemberInfo post) => System.Reflection.CustomAttributeExtensions.GetCustomAttribute<DraftAttribute>(post); }")]
    public void Rule_PassesAnExceptionAndAnAttribute(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ClassArgumentRule(), snippet)
        );

    [Fact]
    public void Rule_PassesAClassInADocComment() =>
        Assert.Empty(
            new ReportedIds(
                new ClassArgumentRule(),
                """
                public sealed class RamPost { }
                /// <summary>Like <see cref="System.Collections.Generic.List{RamPost}"/> and <see cref="Posts.With(System.Collections.Generic.List{RamPost})"/>.</summary>
                public sealed class Posts { public object With(object posts) => posts; }
                """
            )
        );

    [Theory]
    [InlineData("build_property.StrictifyProjects = Shop", "STRICT1019")]
    [InlineData("", "")]
    public void Rule_TellsAProjectOfTheCodeFromAPackage(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ",",
                new ReportedIds(
                    new ClassArgumentRule(),
                    [
                        CSharpSyntaxTree.ParseText("public sealed class Orders { public System.Collections.Generic.List<CartOrder> All() => new(); }")
                    ],
                    editorConfig,
                    CSharpCompilation.Create(
                        "Shop",
                        [
                            CSharpSyntaxTree.ParseText("public sealed class CartOrder { }")
                        ],
                        new PlatformReferences(),
                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                    ).ToMetadataReference()
                )
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new ClassArgumentRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
