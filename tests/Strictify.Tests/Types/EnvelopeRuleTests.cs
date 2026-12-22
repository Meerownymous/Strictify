using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class EnvelopeRuleTests
{
    [Theory]
    [InlineData("public sealed class CardPayment : IPayment { public bool IsSettled() => true; }")]
    [InlineData("public sealed record CardPayment(bool Settled) : IPayment { public bool IsSettled() => Settled; }")]
    [InlineData("public struct CardPayment : IPayment { public bool IsSettled() => true; }")]
    [InlineData("public static class Payments { private sealed class CardPayment : IPayment { public bool IsSettled() => true; } }")]
    [InlineData("public sealed class LambdaPayment(System.Func<bool> settled) : IPayment { public bool IsSettled() => settled(); }")]
    [InlineData("public abstract class PaymentBase : IPayment { public bool IsSettled() => true; }")]
    public void Rule_ReportsAClassBesideTheEnvelope(string snippet) =>
        Assert.Equal(
            ["STRICT1020"],
            new ReportedIds(
                new EnvelopeRule(),
                $$"""
                public interface IPayment { bool IsSettled(); }
                public abstract class PaymentEnvelope(System.Func<bool> settled) : IPayment { public bool IsSettled() => settled(); }
                {{snippet}}
                """
            )
        );

    [Theory]
    [InlineData("public sealed class CardPayment() : PaymentEnvelope(() => true);")]
    [InlineData("public sealed class CardPayment() : PaymentEnvelope(() => true), IPayment;")]
    [InlineData("public interface IReceipt { string Text(); } public sealed class PaperReceipt : IReceipt { public string Text() => \"Paid\"; }")]
    [InlineData("public interface IRefund : IPayment { }")]
    public void Rule_PassesTheWearerAndAnInterfaceWithoutEnvelope(string snippet) =>
        Assert.Empty(
            new ReportedIds(
                new EnvelopeRule(),
                $$"""
                public interface IPayment { bool IsSettled(); }
                public abstract class PaymentEnvelope(System.Func<bool> settled) : IPayment { public bool IsSettled() => settled(); }
                {{snippet}}
                """
            )
        );

    [Theory]
    [InlineData("public sealed class TextArchives(string text) : IArchives { public T Archive<T>() => (T)(object)text; }")]
    [InlineData("namespace Own { public sealed class OwnArchives(System.Func<object> archive) : IArchives { public T Archive<T>() => (T)archive(); } }")]
    public void Rule_ReportsAClassBesideTheClassOfLambdas(string snippet) =>
        Assert.Equal(
            ["STRICT1020"],
            new ReportedIds(
                new EnvelopeRule(),
                $$"""
                public interface IArchives { T Archive<T>(); }
                public abstract class ArchivesEnvelope(IArchives inner) : IArchives { public T Archive<T>() => inner.Archive<T>(); }
                public sealed class LambdaArchives(System.Func<object> archive) : IArchives { public T Archive<T>() => (T)archive(); }
                {{snippet}}
                """
            )
        );

    [Theory]
    [InlineData("public sealed class LambdaArchives(System.Func<object> archive) : IArchives { public T Archive<T>() => (T)archive(); } public sealed class TextArchives(string text) : ArchivesEnvelope(new LambdaArchives(() => text));")]
    [InlineData("public sealed class EmptyArchives : IArchives { public T Archive<T>() => throw new System.InvalidOperationException(); }")]
    [InlineData("public sealed class CountingArchives(IArchives inner) : IArchives { public T Archive<T>() => inner.Archive<T>(); }")]
    public void Rule_PassesAClassThatAnswersAGenericMember(string snippet) =>
        Assert.Empty(
            new ReportedIds(
                new EnvelopeRule(),
                $$"""
                public interface IArchives { T Archive<T>(); }
                public abstract class ArchivesEnvelope(IArchives inner) : IArchives { public T Archive<T>() => inner.Archive<T>(); }
                {{snippet}}
                """
            )
        );

    [Fact]
    public void Rule_PassesTheGenericTwinOfAnInterfaceWithEnvelope() =>
        Assert.Empty(
            new ReportedIds(
                new EnvelopeRule(),
                """
                public interface IPayment { bool IsSettled(); }
                public interface IPayment<T> { T Settled(); }
                public abstract class PaymentEnvelope(System.Func<bool> settled) : IPayment { public bool IsSettled() => settled(); }
                public sealed class CardPayment : IPayment<int> { public int Settled() => 0; }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnInterfaceNamedWithoutAnI() =>
        Assert.Empty(
            new ReportedIds(
                new EnvelopeRule(),
                """
                public interface Payment { bool IsSettled(); }
                public interface I { bool IsSettled(); }
                public abstract class aymentEnvelope : Payment { public bool IsSettled() => true; }
                public sealed class CardPayment : Payment { public bool IsSettled() => true; }
                public sealed class Letter : I { public bool IsSettled() => true; }
                """
            )
        );

    [Theory]
    [InlineData("build_property.StrictifyProjects = Shop", "public", "STRICT1020")]
    [InlineData("build_property.StrictifyProjects = Shop", "internal", "")]
    [InlineData("", "public", "")]
    public void Rule_CountsTheEnvelopeOfAProjectThatTheClassCanReach(string editorConfig, string access, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ",",
                new ReportedIds(
                    new EnvelopeRule(),
                    [
                        CSharpSyntaxTree.ParseText("public sealed class CardPayment : IPayment { public bool IsSettled() => true; }")
                    ],
                    editorConfig,
                    CSharpCompilation.Create(
                        "Shop",
                        [
                            CSharpSyntaxTree.ParseText(
                                $$"""
                                public interface IPayment { bool IsSettled(); }
                                {{access}} abstract class PaymentEnvelope : IPayment { public bool IsSettled() => true; }
                                """
                            )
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
            new EnvelopeRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
