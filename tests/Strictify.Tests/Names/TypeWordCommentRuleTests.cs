using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class TypeWordCommentRuleTests
{
    [Theory]
    [InlineData("/// <summary>A draft of one entity type.</summary>")]
    [InlineData("/// <summary>The invoices of type T.</summary>")]
    [InlineData("/// <summary>Types, each with its id.</summary>")]
    [InlineData("/// <typeparam name=\"T\">The type of the invoice.</typeparam>")]
    [InlineData("/** <summary>The invoices of type T.</summary> */")]
    public void Rule_ReportsADocCommentThatTakesTheCompilersView(string comment) =>
        Assert.Equal(
            ["STRICT4003"],
            new ReportedIds(new TypeWordCommentRule(), $"{comment}\npublic class Plan<T> {{ }}")
        );

    [Theory]
    [InlineData("/// <summary>A draft of one invoice.</summary>")]
    [InlineData("/// <summary>The media type of the picture.</summary>")]
    [InlineData("/// <summary>The MIME type of the picture.</summary>")]
    [InlineData("/// <summary>The media\n/// type of the picture.</summary>")]
    [InlineData("/// <summary>The content type of the picture, as Content-Type gives it.</summary>")]
    [InlineData("/// <summary>What is typed into the field.</summary>")]
    [InlineData("/// <summary>What <see cref=\"System.Type\"/> and <c>type.Name</c> say.</summary>")]
    [InlineData("/// <summary>Steps.<list type=\"bullet\"><item>One</item></list></summary>")]
    [InlineData("/// <example><code>\n/// var type = 1;\n/// </code></example>")]
    [InlineData("// The compiler infers the type.")]
    [InlineData("//// The type of the invoice.")]
    public void Rule_PassesADocCommentThatSpeaksOfTheThing(string comment) =>
        Assert.Empty(
            new ReportedIds(new TypeWordCommentRule(), $"{comment}\npublic class Plan {{ }}")
        );

    [Theory]
    [InlineData("/// <summary>\n/// The invoices of type T.\n/// </summary>\npublic class Plan { }", 1)]
    [InlineData("/** <summary>The invoices of type T.</summary> */\npublic class Plan { }", 1)]
    [InlineData("public class Plan\n{\n    /// <summary>The type.</summary>\n    public int Id() => 1;\n\n    /// <summary>The type.</summary>\n    public int Size() => 1;\n}", 2)]
    [InlineData("/// <summary>The media\n/// type of the picture.</summary>\npublic class Plan { }", 0)]
    public void Rule_ReadsACommentAsOne_InAProjectWithoutDocumentationFile(string snippet, int count) =>
        Assert.Equal(
            count,
            new ReportedIds(
                new TypeWordCommentRule(),
                [
                    CSharpSyntaxTree.ParseText(
                        snippet,
                        new CSharpParseOptions(documentationMode: DocumentationMode.None)
                    )
                ]
            ).Count()
        );
}
