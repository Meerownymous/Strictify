using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class EchoingMethodRuleTests
{
    [Theory]
    [InlineData("public interface IPosts { } public interface IModeration { IPosts Posts(IPosts inner); }")]
    [InlineData("public interface IPosts { } public interface IModeration { IPosts Posts<T>(int size, IPosts inner); }")]
    [InlineData("public interface IPosts { } public interface IModeration { System.Threading.Tasks.Task<IPosts> Posts(IPosts inner); }")]
    [InlineData("public interface IPosts { } public interface IModeration { System.Threading.Tasks.ValueTask<IPosts> Posts(IPosts inner); }")]
    [InlineData("public class Cart { } public static class CartSmarts { public static Cart Cart(this Cart cart) => cart; }")]
    [InlineData("public interface IPosts { } public interface IModeration { IPosts Posts(IPosts inner); } public class FileModeration : IModeration { public IPosts Posts(IPosts inner) => inner; }")]
    public void Rule_ReportsAMethodThatRepeatsWhatItIsHanded(string snippet) =>
        Assert.Equal(
            ["STRICT4006"],
            new ReportedIds(new EchoingMethodRule(), snippet)
        );

    [Theory]
    [InlineData("public interface IPosts { } public interface IModeration { IPosts Moderated(IPosts posts); }")]
    [InlineData("public interface IInvoices { } public interface ICustomer { IInvoices Invoices(); }")]
    [InlineData("public interface IPosts { } public interface IArchive { IPosts Posts(string directory); }")]
    public void Rule_PassesAMethodThatNamesTheChangeOrWhatItHandsOut(string snippet) =>
        Assert.Empty(
            new ReportedIds(new EchoingMethodRule(), snippet)
        );

    [Theory]
    [InlineData("strictify.echoing_methods = Posts, Orders", "")]
    [InlineData("strictify.echoing_methods = Posts", "STRICT4006")]
    public void Rule_PassesTheMethodsThatTheEditorConfigLists(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ",",
                new ReportedIds(
                    new EchoingMethodRule(),
                    """
                    public interface IPosts { }
                    public interface IOrders { }
                    public interface IModeration { IPosts Posts(IPosts inner); IOrders Orders(IOrders inner); }
                    """,
                    editorConfig
                )
            )
        );
}
