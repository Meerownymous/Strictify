using Microsoft.CodeAnalysis;
using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class ShortNameRuleTests
{
    [Theory]
    [InlineData("public class PostgresInvoicesByCustomerQuery { }")]
    [InlineData("public interface IPostgresInvoicesByCustomerQuery { }")]
    [InlineData("public class Shop { private const int MAX_SHOP_ORDERS_PER_PAGE = 4; }")]
    [InlineData("public class Shop { private readonly int ordersOfEveryPayingCustomer = 4; }")]
    [InlineData("public class Shop { public void Draw(int ordersOfEveryPayingCustomer) { } }")]
    [InlineData("public class Shop { public int Draw() { var ordersOfEveryPayingCustomer = 4; return ordersOfEveryPayingCustomer; } }")]
    [InlineData("public class Shop { public System.Func<int, int> Draw() => ordersOfEveryPayingCustomer => ordersOfEveryPayingCustomer; }")]
    [InlineData("public class Shop { public void DrawLatestOrdersByCustomer() { } }")]
    [InlineData("public class SQLInvoicesByCustomerQueryTests { [Xunit.Fact] public void Draws() { } }")]
    [InlineData("public class Shop<TOrderOfPayingCustomer> { }")]
    [InlineData("public enum Shop { LatestOrdersByPayingCustomer }")]
    [InlineData("public abstract class Shop { public abstract void DrawLatestOrdersByCustomer(); }")]
    public void Rule_ReportsANameOfMoreThanFourWords(string snippet) =>
        Assert.Equal(
            ["STRICT4009"],
            new ReportedIds(new ShortNameRule(), snippet)
        );

    [Theory]
    [InlineData("public class PostgresInvoicesQuery { }")]
    [InlineData("public class PostgresLatestInvoicesQuery { }")]
    [InlineData("public interface IPostgresLatestInvoicesQuery { }")]
    [InlineData("public class SQLIOInvoicesQuery { }")]
    [InlineData("public class Utf8JsonInvoicesQuery2 { }")]
    [InlineData("public class Shop { private const int MAX_SHOP_ORDERS = 4; }")]
    [InlineData("public class Shop { private readonly int _latestShopOrders = 4; }")]
    [InlineData("public class PostgresLatestInvoicesQueryTests { [Xunit.Fact] public void Draws() { } }")]
    [InlineData("public class Shop { [Xunit.Fact] public void Draw_ReportsTheLatestOrders_OfEveryCustomer() { } }")]
    [InlineData("public class Shop { [Xunit.Theory, Xunit.InlineData(1)] public void Draw_ReportsTheLatestOrders_OfEveryCustomer(int orders) { } }")]
    public void Rule_PassesANameOfFourWordsAtMost(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ShortNameRule(), snippet)
        );

    [Theory]
    [InlineData("public abstract class Shop { public abstract void DrawLatestOrdersByCustomer(); } public class PostgresShop : Shop { public override void DrawLatestOrdersByCustomer() { } }")]
    [InlineData("public interface IShop { void Draw(int ordersOfEveryPayingCustomer); } public class PostgresShop : IShop { public void Draw(int ordersOfEveryPayingCustomer) { } }")]
    [InlineData("public interface IShop { void DrawLatestOrdersByCustomer(); } public class PostgresShop : IShop { void IShop.DrawLatestOrdersByCustomer() { } }")]
    [InlineData("public interface IShop { event System.Action OrderOfPayingCustomerDrawn; } public class PostgresShop : IShop { public event System.Action OrderOfPayingCustomerDrawn { add { } remove { } } }")]
    [InlineData("public partial class PostgresInvoicesByCustomerQuery { } public partial class PostgresInvoicesByCustomerQuery { }")]
    public void Rule_ReportsAnImposedNameOnlyWhereItWasChosen(string snippet) =>
        Assert.Single(
            new ReportedIds(new ShortNameRule(), snippet)
        );

    [Fact]
    public void Rule_NamesTheKindAndTheNumberOfWords() =>
        Assert.StartsWith(
            "The parameter 'ordersOfEveryPayingCustomer' holds 5 words.",
            new ReportedDiagnostics(
                new ShortNameRule(),
                "public class Shop { public void Draw(int ordersOfEveryPayingCustomer) { } }"
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_WarnsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Warning,
            new ShortNameRule().SupportedDiagnostics[0].DefaultSeverity
        );
}
