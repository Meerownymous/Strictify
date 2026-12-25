using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class OneSentenceCommentRuleTests
{
    [Theory]
    [InlineData("/// <summary>A cart. It holds orders.</summary>")]
    [InlineData("/// <summary>\n/// A cart.\n/// It holds orders.\n/// </summary>")]
    [InlineData("/** <summary>\n * A cart.\n * It holds orders.\n * </summary> */")]
    [InlineData("/// <summary>The given cart with the given orders.</summary>")]
    [InlineData(
        "/// <summary>A cart one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty twentyone twentytwo twentythree twentyfour.</summary>"
    )]
    [InlineData("/// <summary>A cart.</summary>\n/// <remarks>It holds orders. It throws.</remarks>")]
    [InlineData("/// <summary>A cart of orders; the newest one is first.</summary>")]
    [InlineData("/// <summary>\n/// Finds an order;\n/// throws <c>Missing</c>.\n/// </summary>")]
    [InlineData("/// <summary>Throws <c>Missing</c>; an order stays.</summary>")]
    [InlineData("/// <remarks>It holds orders; it throws.</remarks>")]
    public void Rule_ReportsADocCommentBeyondOneShortSentence(string comment) =>
        Assert.Equal(
            ["STRICT4008"],
            new ReportedIds(new OneSentenceCommentRule(), $"{comment}\npublic class Cart {{ }}")
        );

    [Theory]
    [InlineData("/// <summary>A cart of orders.</summary>")]
    [InlineData("/// <summary>The given cart, or <see cref=\"Cart\"/> where it has no orders.</summary>")]
    [InlineData("/// <summary>Tells of a text: <c>post.Content.IsStorable()</c>.</summary>")]
    [InlineData("/// <summary>A cart of things, e.g. Books, beside those of the U.S. Dollar.</summary>")]
    [InlineData("/// <summary>A cart.</summary>\n/// <remarks>It holds orders.</remarks>")]
    [InlineData(
        "/// <summary>A cart one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty twentyone twentytwo - twentythree.</summary>"
    )]
    [InlineData(
        "/// <summary>A List&lt;T&gt; one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty twentyone twentytwo.</summary>"
    )]
    [InlineData("/// <remarks>A cart.<code>\n/// cart.Add(1); // One. Two. Three. a b c d e f g h i j k l m n o p q r s t u v w x y z\n/// </code></remarks>")]
    [InlineData("// A cart. It holds orders.")]
    [InlineData("/// <summary>Pays as in <c>cart.Add(1); cart.Pay(); // None where it fails</c>.</summary>")]
    [InlineData("/// <summary>The words between each \";\" of a List&lt;T&gt; &amp; more.</summary>")]
    [InlineData("/// <summary>The names, joined by \"; \".</summary>")]
    [InlineData("/// <summary>A cart as <see cref=\"Cart\"/> of <see href=\"x\">Wait; stop. Go</see>.</summary>")]
    public void Rule_PassesADocCommentOfOneShortSentence(string comment) =>
        Assert.Empty(
            new ReportedIds(new OneSentenceCommentRule(), $"{comment}\npublic class Cart {{ }}")
        );

    [Theory]
    [InlineData("The order, or None where there is none.", 1)]
    [InlineData("The order, or null\n/// where there is none.", 1)]
    [InlineData("None where no order has it.", 1)]
    [InlineData("The orders: none where the cart is new.", 1)]
    [InlineData("Pays the cart, false where it is new.", 1)]
    [InlineData("The order, or None if there is none.", 0)]
    [InlineData("The path where the orders are written.", 0)]
    [InlineData("The given cart, where every order waits for its turn.", 0)]
    [InlineData("Reports a null where an object is required.", 0)]
    [InlineData("Whether the shelf is empty where the cursor is.", 0)]
    public void Rule_ReportsWhereForACondition(string summary, int count) =>
        Assert.Equal(
            count,
            new ReportedIds(
                new OneSentenceCommentRule(),
                $"/// <summary>{summary}</summary>\npublic class Cart {{ }}"
            ).Count()
        );

    [Theory]
    [InlineData("/// <summary>\n/// A cart.\n/// It holds orders.\n/// </summary>", 1)]
    [InlineData("/// <summary>A cart. It holds orders.</summary>\n/// <remarks>It pays. It throws.</remarks>", 2)]
    [InlineData("/// <summary>\n/// A cart\n/// of orders.\n/// </summary>", 0)]
    public void Rule_ReadsACommentAsOne_InAProjectWithoutDocumentationFile(string comment, int count) =>
        Assert.Equal(
            count,
            new ReportedIds(
                new OneSentenceCommentRule(),
                [
                    CSharpSyntaxTree.ParseText(
                        $"{comment}\npublic class Cart {{ }}",
                        new CSharpParseOptions(documentationMode: DocumentationMode.None)
                    )
                ]
            ).Count()
        );

    [Theory]
    [InlineData("/// <summary>A cart.</summary>\n/// <remarks>It holds orders. It throws.</remarks>\n[System.Obsolete]\npublic interface ICart { }", 0)]
    [InlineData("/// <summary>A cart. It throws.</summary>\n/// <remarks>It holds orders. It throws.</remarks>\npublic interface ICart { }", 1)]
    [InlineData("public interface ICart {\n/// <summary>A cart.</summary>\n/// <remarks>It holds orders. It throws.</remarks>\nvoid Pay(); }", 1)]
    [InlineData("/// <summary>A cart.</summary>\n/// <remarks>It holds orders. It throws.</remarks>\npublic interface IOrders { }", 1)]
    [InlineData("/// <summary>A cart.</summary>\n/// <remarks>It holds orders. It throws.</remarks>\npublic class ICart { }", 1)]
    public void Rule_PassesLongerRemarksOfTheInterfacesThatTheEditorConfigLists(string snippet, int count) =>
        Assert.Equal(
            count,
            new ReportedIds(
                new OneSentenceCommentRule(),
                snippet,
                "strictify.interfaces_with_remarks = ICart"
            ).Count()
        );

    [Theory]
    [InlineData("/// <summary>A cart. It holds orders.</summary>", "The doc comment has several sentences in its summary.")]
    [InlineData("/// <remarks>The given cart with the given orders.</remarks>", "The doc comment says \"the given\" more than once in its remarks.")]
    [InlineData(
        "/// <summary>A cart one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen twenty twentyone twentytwo twentythree twentyfour.</summary>",
        "The doc comment has 26 words in its summary."
    )]
    [InlineData("/// <summary>A cart; it holds orders.</summary>", "The doc comment joins two sentences with a semicolon in its summary.")]
    [InlineData("/// <summary>None where it is new.</summary>", "The doc comment says \"where\" for \"if\" in its summary.")]
    public void Rule_SaysWhatTheCommentBreaks(string comment, string message) =>
        Assert.StartsWith(
            message,
            new ReportedDiagnostics(new OneSentenceCommentRule(), $"{comment}\npublic class Cart {{ }}")
                .Single()
                .GetMessage()
        );
}
