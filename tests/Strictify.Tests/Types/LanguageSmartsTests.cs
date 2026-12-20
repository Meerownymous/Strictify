using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class LanguageSmartsTests
{
    [Theory]
    [InlineData("public class Program { private static void Main() { } }", true)]
    [InlineData("System.Console.WriteLine();", true)]
    [InlineData("public class Invoice { public void Main() { } }", false)]
    [InlineData("public class Invoice { private static void Pay() { } }", false)]
    public void HoldsEntryPoint_IsTrueWhereTheProgramStarts(string snippet, bool starting) =>
        Assert.Equal(
            starting,
            new SnippetDeclarations(snippet)
                .Single()
                .HoldsEntryPoint()
        );

    [Theory]
    [InlineData("public class InvoicedAttribute : System.ComponentModel.DisplayNameAttribute { }", true)]
    [InlineData("public class InvoicedAttribute { }", false)]
    public void IsAttribute_AsksForTheBaseClass(string snippet, bool attribute) =>
        Assert.Equal(
            attribute,
            new SnippetDeclarations(snippet)
                .Single()
                .IsAttribute()
        );
}
