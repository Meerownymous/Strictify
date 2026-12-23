using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class EnvelopeNameRuleTests
{
    [Theory]
    [InlineData("public abstract class OrderRowsEnvelope { }")]
    [InlineData("public abstract class OrderRowsEnvelope : System.Collections.Generic.List<string> { }")]
    [InlineData("public abstract class OrderRowsEnvelope : IOrders { public int Count() => 0; }")]
    [InlineData("public abstract class OrderEnvelope : IOrders { public int Count() => 0; }")]
    [InlineData("public abstract class Envelope : IOrders { public int Count() => 0; }")]
    [InlineData("public abstract class TextsEnvelope : System.Collections.Generic.IEnumerable<string> { public abstract System.Collections.Generic.IEnumerator<string> GetEnumerator(); System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator(); }")]
    [InlineData("public static class Shop { public abstract class OrderRowsEnvelope { } }")]
    [InlineData("public abstract class StreamEnvelope : System.IO.Stream { }")]
    public void Rule_ReportsAnEnvelopeWithoutTheInterfaceOfItsName(string envelope) =>
        Assert.Equal(
            ["STRICT4010"],
            new ReportedIds(
                new EnvelopeNameRule(),
                $$"""
                public interface IOrders { int Count(); }
                {{envelope}}
                """
            )
        );

    [Theory]
    [InlineData("System.Collections.Generic.List<string>")]
    [InlineData("PaidOrdersEnvelope")]
    public void Rule_ReportsABaseClassBesideTheInterface(string baseClass) =>
        Assert.Equal(
            ["STRICT4010"],
            new ReportedIds(
                new EnvelopeNameRule(),
                $$"""
                public interface IOrders { int Count(); }
                public interface IPaidOrders { int Paid(); }
                public abstract class PaidOrdersEnvelope : IPaidOrders { public int Paid() => 0; }
                public abstract class OrdersEnvelope : {{baseClass}}, IOrders { int IOrders.Count() => 0; }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAnEnvelopeThatInheritsFromAnother() =>
        Assert.Equal(
            ["STRICT4010"],
            new ReportedIds(
                new EnvelopeNameRule(),
                """
                public interface IOrders { int Count(); }
                public abstract class OrdersEnvelope(IOrders inner) : IOrders { public int Count() => inner.Count(); }
                public abstract class PaidOrdersEnvelope(IOrders inner) : OrdersEnvelope(inner);
                """
            )
        );

    [Theory]
    [InlineData("public abstract class OrdersEnvelope(IOrders inner) : IOrders { public int Count() => inner.Count(); }")]
    [InlineData("public abstract class ShelfEnvelope<T>(IShelf<T> inner) : IShelf<T> { public T First() => inner.First(); }")]
    [InlineData("public abstract class ShelfEnvelope(IShelf<int> inner) : IShelf<int> { public int First() => inner.First(); }")]
    [InlineData("public abstract class EnumerableEnvelope<T>(System.Collections.Generic.IEnumerable<T> inner) : System.Collections.Generic.IEnumerable<T> { public System.Collections.Generic.IEnumerator<T> GetEnumerator() => inner.GetEnumerator(); System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator(); }")]
    public void Rule_PassesAnEnvelopeOfItsInterface(string envelope) =>
        Assert.Empty(
            new ReportedIds(
                new EnvelopeNameRule(),
                $$"""
                public interface IOrders { int Count(); }
                public interface IShelf<T> { T First(); }
                {{envelope}}
                """
            )
        );

    [Theory]
    [InlineData("public sealed record PaperEnvelope(string Address);")]
    [InlineData("public abstract record MessageEnvelope(string Address);")]
    [InlineData("public interface IEnvelope { string Address(); }")]
    [InlineData("public abstract class OrderRows { }")]
    public void Rule_PassesWhatIsNoEnvelopeOfCode(string snippet) =>
        Assert.Empty(
            new ReportedIds(new EnvelopeNameRule(), snippet)
        );

    [Fact]
    public void Rule_LeavesAnInterfaceThatNobodyDeclaresToTheCompiler() =>
        Assert.Equal(
            ["CS0246"],
            new ReportedIds(new EnvelopeNameRule(), "public abstract class OrdersEnvelope : IOrders { }")
        );

    [Fact]
    public void Rule_NamesTheMissingInterface() =>
        Assert.StartsWith(
            "'OrderRowsEnvelope' is called an envelope, so it implements IOrderRows by itself and has no base class.",
            new ReportedDiagnostics(
                new EnvelopeNameRule(),
                "public abstract class OrderRowsEnvelope { }"
            ).Single()
                .GetMessage()
        );
}
