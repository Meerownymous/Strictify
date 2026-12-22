using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class FunctionNameRuleTests
{
    [Theory]
    [InlineData("public class Plan(System.Func<int, string> plain) { }")]
    [InlineData("public record Plan(System.Func<int, string> Plain);")]
    [InlineData("public class Plan { public void Draw(System.Func<int, string> drawn) { } }")]
    [InlineData("public class Plan { public void Draw(System.Func<int, System.Threading.Tasks.Task<string>> drawn) { } }")]
    [InlineData("public class Plan { private readonly System.Func<int, string> drawn = number => \"\"; }")]
    [InlineData("public class Plan { public System.Func<int, string> DrawnAsText { get; set; } public void Draw(System.Func<int, string> drawn) { } }")]
    [InlineData("public interface IPlan { void Draw(System.Func<int, string> drawn); } public class FilePlan : IPlan { public void Draw(System.Func<int, string> drawn) { } }")]
    [InlineData("public partial class Plan { partial void Draw(System.Func<int, string> drawn); partial void Draw(System.Func<int, string> drawn) { } }")]
    public void Rule_ReportsAFunctionWhoseNameLeavesOutWhatItMakesOfWhat(string snippet) =>
        Assert.Equal(
            ["STRICT4005"],
            new ReportedIds(new FunctionNameRule(), snippet)
        );

    [Theory]
    [InlineData("System.Func<int, string> numberAsText")]
    [InlineData("System.Func<string> now")]
    [InlineData("System.Func<int, bool> holds")]
    [InlineData("System.Func<int, System.Threading.Tasks.Task<bool>> holds")]
    [InlineData("System.Func<int, System.Threading.Tasks.ValueTask<bool>> holds")]
    [InlineData("System.Func<int, string, string> answer")]
    [InlineData("System.Func<int, System.Threading.Tasks.Task> kept")]
    [InlineData("System.Func<int, System.Threading.Tasks.ValueTask> kept")]
    [InlineData("System.Func<int, T> first")]
    [InlineData("System.Func<int, System.Threading.Tasks.Task<T>> first")]
    [InlineData("System.Action<int> kept")]
    public void Rule_PassesAFunctionNamedForBothAndOneThatMakesNothing(string parameter) =>
        Assert.Empty(
            new ReportedIds(new FunctionNameRule(), $$"""public class Plan { public void Draw<T>({{parameter}}) { } }""")
        );
}
