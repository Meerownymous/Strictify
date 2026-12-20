using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Xunit;

namespace Strictify.Tests;

public sealed class ListedNamesTests
{
    [Theory]
    [InlineData("strictify.empty_types = Nothing,Marker", "Nothing|Marker")]
    [InlineData("strictify.empty_types =  Nothing ,  Marker , ", "Nothing|Marker")]
    [InlineData("strictify.empty_types = Nothing # an order without lines", "Nothing")]
    [InlineData("strictify.empty_types =", "")]
    [InlineData("strictify.echoing_methods = Nothing", "")]
    [InlineData("strictify.empty_types = Nothing\n[Other.cs]\nstrictify.empty_types = Other", "Nothing")]
    public void Names_AreThoseThatTheEditorConfigListsForTheFile(string editorConfig, string names) =>
        Assert.Equal(
            names,
            string.Join(
                "|",
                new ListedNames(
                    new AnalyzerOptions(
                        [],
                        new EditorConfigOptions(editorConfig)
                    ),
                    Location.Create(
                        CSharpSyntaxTree.ParseText("public class Person { }", path: "Person.cs"),
                        new TextSpan(0, 6)
                    ),
                    "strictify.empty_types"
                )
            )
        );

    [Fact]
    public void Names_OfAPlaceOutsideTheCode_AreNone() =>
        Assert.Empty(
            new ListedNames(
                new AnalyzerOptions(
                    [],
                    new EditorConfigOptions("strictify.empty_types = Nothing")
                ),
                Location.None,
                "strictify.empty_types"
            )
        );
}
