using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class MarkerInterfaceRuleTests
{
    [Theory]
    [InlineData("public interface IEntity { }")]
    [InlineData("public interface IEntity { const int VERSION = 1; }")]
    [InlineData("public interface IEntity { static int version = 1; }")]
    [InlineData("public interface IEntity { public sealed record Key(string Text); }")]
    public void Rule_ReportsAnInterfaceWithoutMembers(string snippet) =>
        Assert.Equal(
            ["STRICT1006"],
            new ReportedIds(new MarkerInterfaceRule(), snippet)
        );

    [Theory]
    [InlineData("System.Guid Id();")]
    [InlineData("System.Guid Id { get; }")]
    [InlineData("event System.Action Saved;")]
    [InlineData("static abstract IEntity operator +(IEntity entity);")]
    public void Rule_PassesAnInterfaceWithMembers(string member) =>
        Assert.Empty(
            new ReportedIds(
                new MarkerInterfaceRule(),
                $$"""public interface IEntity { {{member}} }"""
            )
        );

    [Fact]
    public void Rule_PassesAnInterfaceWithGeneratedMembers() =>
        Assert.Empty(
            new ReportedIds(
                new MarkerInterfaceRule(),
                [
                    CSharpSyntaxTree.ParseText("public partial interface IOrders { }", path: "IOrders.cs"),
                    CSharpSyntaxTree.ParseText("public partial interface IOrders { int Count(); }", path: "IOrders.g.cs")
                ]
            )
        );
}
