using Microsoft.CodeAnalysis;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class InterfaceMethodCountRuleTests
{
    [Theory]
    [InlineData("void A(); void B(); void C(); void D(); void E(); void F();")]
    [InlineData("void A<T>(); void B<T>(); void C<T>(); void D<T>(); void E<T>(); void F<T>();")]
    [InlineData("void A(); void A(int a); void A(string a); void A(bool a); void A(long a); void A(char a);")]
    public void Rule_ReportsAnInterfaceWithSixMethods(string methods) =>
        Assert.Equal(
            ["STRICT1013"],
            new ReportedIds(
                new InterfaceMethodCountRule(),
                $$"""public interface IOrder { {{methods}} }"""
            )
        );

    [Theory]
    [InlineData("void A();")]
    [InlineData("void A(); void B(); void C(); void D(); void E();")]
    [InlineData("void A(); void B(); void C(); int D { get; set; } int E { get; set; } event System.Action F;")]
    public void Rule_PassesAnInterfaceWithFiveMethods(string members) =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceMethodCountRule(),
                $$"""public interface IOrder { {{members}} }"""
            )
        );

    [Fact]
    public void Rule_PassesAClassWithSixMethods() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceMethodCountRule(),
                "public sealed class Order { void A() { } void B() { } void C() { } void D() { } void E() { } void F() { } }"
            )
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new InterfaceMethodCountRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
