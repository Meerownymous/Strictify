using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class InterfaceNounRuleTests
{
    [Theory]
    [InlineData("IInvoice", "Invoice")]
    [InlineData("IInvoices", "Invoice<T>")]
    [InlineData("IInvoice", "FileInvoices")]
    [InlineData("IInvoices", "FileInvoice")]
    [InlineData("IOrders", "FileVault")]
    [InlineData("IOrders", "Reorders")]
    [InlineData("IHTTP", "PlainWeb")]
    [InlineData("IRule", "IsOverdue")]
    public void Rule_ReportsAClassWithoutAWordOfItsOwnOrTheNoun(string contract, string className) =>
        Assert.Equal(
            ["STRICT4001"],
            new ReportedIds(
                new InterfaceNounRule(),
                $$"""
                public interface {{contract}} { string Name(); }
                public sealed class {{className}} : {{contract}} { public string Name() => "Ada"; }
                """
            )
        );

    [Fact]
    public void Rule_ReportsTheWearerOfAnEnvelope() =>
        Assert.Equal(
            ["STRICT4001"],
            new ReportedIds(
                new InterfaceNounRule(),
                """
                public interface IOrders { string Name(); }
                public abstract class OrdersEnvelope : IOrders { public string Name() => "Ada"; }
                public sealed class Shelf : OrdersEnvelope;
                """
            )
        );

    [Fact]
    public void Rule_ReportsAnInheritorOfAClassWithoutTheNoun() =>
        Assert.Equal(
            ["STRICT4001", "STRICT4001"],
            new ReportedIds(
                new InterfaceNounRule(),
                """
                public interface IOrders { string Name(); }
                public abstract class Vault : IOrders { public string Name() => "Ada"; }
                public sealed class FileVault : Vault;
                """
            )
        );

    [Theory]
    [InlineData("OrdersEnvelope", "public sealed class Shelf : OrdersEnvelope;")]
    [InlineData("Envelope", "public sealed class Shelf : Envelope;")]
    [InlineData("OrdersBase", "public sealed class Shelf : OrdersBase, IOrders;")]
    [InlineData("Controller", "public sealed class Shelf : Controller, IOrders;")]
    public void Rule_ReportsTheNounThatAnEnvelopeOfAPackageBringsOrTheClassChose(string packagedBase, string snippet) =>
        Assert.Equal(
            ["STRICT4001"],
            new ReportedIds(
                new InterfaceNounRule(),
                [
                    CSharpSyntaxTree.ParseText(snippet)
                ],
                "",
                CSharpCompilation.Create(
                    "Package",
                    [
                        CSharpSyntaxTree.ParseText(
                            $$"""
                            public interface IOrders { string Name(); }
                            public abstract class {{packagedBase}} : IOrders { public string Name() => "Ada"; }
                            """
                        )
                    ],
                    new PlatformReferences(),
                    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                ).ToMetadataReference()
            )
        );

    [Theory]
    [InlineData("Controller", "public sealed class Shop : Controller;")]
    [InlineData("Controller", "public class Shop : Controller; public sealed class Admin : Shop;")]
    [InlineData("OrdersBase", "public sealed class Shop : OrdersBase;")]
    [InlineData("OrdersBase", "public class Shop : OrdersBase; public sealed class Admin : Shop;")]
    [InlineData("FileOrders", "public sealed class Shop : FileOrders;")]
    public void Rule_PassesAnInterfaceThatABaseClassOfAPackageBrings(string packagedBase, string snippet) =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceNounRule(),
                [
                    CSharpSyntaxTree.ParseText(snippet)
                ],
                "",
                CSharpCompilation.Create(
                    "Package",
                    [
                        CSharpSyntaxTree.ParseText(
                            $$"""
                            public interface IOrders { string Name(); }
                            public abstract class {{packagedBase}} : IOrders { public string Name() => "Ada"; }
                            """
                        )
                    ],
                    new PlatformReferences(),
                    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                ).ToMetadataReference()
            )
        );

    [Theory]
    [InlineData("IInvoice", "PaidInvoice")]
    [InlineData("IInvoice", "InvoiceEnvelope")]
    [InlineData("IInvoices", "PaidInvoices")]
    [InlineData("IInvoices", "InvoicesWith")]
    [InlineData("IAllInvoices", "AllStoredInvoices")]
    [InlineData("IPostsDB", "FilePostsDB")]
    [InlineData("Invoices", "PaidInvoices")]
    public void Rule_PassesAClassCarryingTheNoun(string contract, string className) =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceNounRule(),
                $$"""
                public interface {{contract}} { string Name(); }
                public class {{className}} : {{contract}} { public string Name() => "Ada"; }
                """
            )
        );

    [Theory]
    [InlineData("IPayable", "Invoice")]
    [InlineData("IPostHandler", "OrderShipping")]
    [InlineData("IPostService", "OrderShipping")]
    [InlineData("注文", "FileOrders")]
    public void Rule_PassesAnInterfaceThatGivesNoNoun(string contract, string className) =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceNounRule(),
                $$"""
                public interface {{contract}} { string Name(); }
                public sealed class {{className}} : {{contract}} { public string Name() => "Ada"; }
                """
            )
        );

    [Theory]
    [InlineData("strictify.interfaces_without_noun = IRule, IDeed", "")]
    [InlineData("strictify.interfaces_without_noun = IRule", "STRICT4001")]
    [InlineData("", "STRICT4001,STRICT4001")]
    public void Rule_PassesTheInterfacesThatTheEditorConfigLists(string editorConfig, string ids) =>
        Assert.Equal(
            ids,
            string.Join(
                ",",
                new ReportedIds(
                    new InterfaceNounRule(),
                    """
                    public interface IRule { string Name(); }
                    public interface IDeed { string Name(); }
                    public sealed class IsOverdue : IRule { public string Name() => "Ada"; }
                    public sealed class OrderShipping : IDeed { public string Name() => "Ada"; }
                    """,
                    editorConfig
                )
            )
        );

    [Theory]
    [InlineData("public sealed class Lease : System.IDisposable { public void Dispose() { } }")]
    [InlineData("public sealed class ClockTests : Xunit.IClassFixture<object> { }")]
    public void Rule_PassesAnInterfaceOfTheSystemAndOfXunit(string snippet) =>
        Assert.Empty(
            new ReportedIds(new InterfaceNounRule(), snippet)
        );

    [Fact]
    public void Rule_LeavesAnInterfaceThatNobodyDeclaresToTheCompiler() =>
        Assert.Equal(
            ["CS0246"],
            new ReportedIds(new InterfaceNounRule(), "public sealed class Shelf : object, IOrders { }")
        );

    [Theory]
    [InlineData("")]
    [InlineData("strictify.interfaces_without_noun = IOrders")]
    public void Rule_AsksOnceForANounThatTwoInterfacesShare(string editorConfig) =>
        Assert.Equal(
            ["STRICT4001"],
            new ReportedIds(
                new InterfaceNounRule(),
                """
                public interface IOrders { string Name(); }
                public interface IPaidOrders { string Name(); }
                public sealed class Shelf : IOrders, IPaidOrders { public string Name() => "Ada"; }
                """,
                editorConfig
            )
        );

    [Fact]
    public void Rule_AsksForTheOuterOfTwoInterfacesAlone() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceNounRule(),
                """
                public interface IOrders { string Name(); }
                public interface ICart : IOrders { }
                public sealed class FileCart : ICart { public string Name() => "Ada"; }
                """
            )
        );

    [Fact]
    public void Rule_NamesTheNoun() =>
        Assert.StartsWith(
            "'Shelf' implements IOrders. Give its name the word 'Orders'",
            new ReportedDiagnostics(
                new InterfaceNounRule(),
                """
                public interface IOrders { string Name(); }
                public sealed class Shelf : IOrders { public string Name() => "Ada"; }
                """
            ).Single()
                .GetMessage()
        );
}
