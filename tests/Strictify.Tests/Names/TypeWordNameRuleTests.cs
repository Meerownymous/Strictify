using Microsoft.CodeAnalysis.CSharp;
using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class TypeWordNameRuleTests
{
    [Theory]
    [InlineData("public class Plan(string[] types) { }")]
    [InlineData("public class Plan { public void Draw(string type) { } }")]
    [InlineData("public class Plan { private readonly int entityType = 1; }")]
    [InlineData("public class Plan { private readonly int _type = 1; }")]
    [InlineData("public class Plan { private const int ROWS_PER_TYPE = 1; }")]
    [InlineData("public class Plan { private static string TypeName() => \"\"; }")]
    [InlineData("public class Plan { public void Draw_Fails_OnAnInvoiceType() { } }")]
    [InlineData("public class Plan { public event System.Action TypeDrawn { add { } remove { } } }")]
    [InlineData("public class Plan<TEntityType> { }")]
    [InlineData("public record Change(string EntityType);")]
    [InlineData("public class TypeLog { }")]
    [InlineData("public class Plan { public void Draw() { foreach (var type in new[] { 1 }) { } } }")]
    [InlineData("public class Plan { public System.Func<int, int> Draw() => type => type; }")]
    public void Rule_ReportsANameThatTakesTheCompilersView(string snippet) =>
        Assert.Equal(
            ["STRICT4004"],
            new ReportedIds(new TypeWordNameRule(), snippet)
        );

    [Theory]
    [InlineData("public class Plan(string[] invoices) { }")]
    [InlineData("public record Picture(string MediaType);")]
    [InlineData("public class Picture { private const string MEDIA_TYPE = \"\"; private const string CONTENT_TYPE = \"\"; }")]
    [InlineData("public class Plan { public void Draw(string typed, string contentType) { } }")]
    [InlineData("public class Plan { private const string MIME_TYPE = \"\"; public void Draw(string mimeType, string pictureMimeType) { } }")]
    [InlineData("public record Picture(string MimeType, string MIMEType);")]
    [InlineData("public class TypeScriptFiles { }")]
    [InlineData("public class Prototype { }")]
    [InlineData("public interface IPlan { } public class Plan : System.Attribute { public override object TypeId => 1; }")]
    [InlineData("public class Plan { public System.Type Draw() => typeof(int).DeclaringType!; }")]
    public void Rule_PassesANameOfTheThing(string snippet) =>
        Assert.Empty(
            new ReportedIds(new TypeWordNameRule(), snippet)
        );

    [Theory]
    [InlineData("public abstract class Plan { public abstract void Draw(string type); } public class FilePlan : Plan { public override void Draw(string type) { } }")]
    [InlineData("public interface IPlan { void Draw(string type); } public class FilePlan : IPlan { public void Draw(string type) { } }")]
    [InlineData("public interface IPlan { string DrawnType(); } public class FilePlan : IPlan { string IPlan.DrawnType() => \"\"; }")]
    [InlineData("public interface IPlan { string EntityType { get; } } public record FilePlan(string EntityType) : IPlan;")]
    [InlineData("public record Plan(string EntityType); public record FilePlan(string EntityType) : Plan(EntityType);")]
    [InlineData("public partial class Plan { public partial void DrawType(); public partial void DrawType() { } }")]
    [InlineData("public partial class TypePlan { } public partial class TypePlan { }")]
    public void Rule_ReportsAnImposedNameOnlyWhereItWasChosen(string snippet) =>
        Assert.Single(
            new ReportedIds(new TypeWordNameRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsAnAuthoredPartBehindAGeneratedOne() =>
        Assert.Equal(
            ["Plan.cs"],
            new ReportedDiagnostics(
                new TypeWordNameRule(),
                [
                    CSharpSyntaxTree.ParseText("public partial class TypePlan { }", path: "Plan.g.cs"),
                    CSharpSyntaxTree.ParseText("public partial class TypePlan { }", path: "Plan.cs")
                ]
            ).Select(diagnostic => $"{diagnostic.Location.SourceTree?.FilePath}")
        );
}
