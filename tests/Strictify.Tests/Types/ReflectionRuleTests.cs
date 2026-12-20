using Microsoft.CodeAnalysis;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class ReflectionRuleTests
{
    [Theory]
    [InlineData("public class Post { public object Like() => typeof(Post).GetMethod(\"Like\")!.Invoke(new Post(), new object[0]); }")]
    [InlineData("public class Post { public string Text { get; } public object Read(Post post) => typeof(Post).GetProperty(\"Text\")!.GetValue(post); }")]
    [InlineData("public class Post { public string Text { get; set; } public void Write(Post post) => typeof(Post).GetProperty(\"Text\")!.SetValue(post, \"Hello\"); }")]
    [InlineData("public class Post { public int Likes; public object Read(Post post) => typeof(Post).GetField(\"Likes\")!.GetValue(post); }")]
    [InlineData("public class Post { public int Likes; public void Write(Post post) => typeof(Post).GetField(\"Likes\")!.SetValue(post, 36); }")]
    [InlineData("public class Post { public object Made() => System.Activator.CreateInstance(typeof(Post)); }")]
    [InlineData("public class Post { public Post Made() => System.Activator.CreateInstance<Post>(); }")]
    [InlineData("public class Post { public object Made() => typeof(Post).Assembly.CreateInstance(\"Post\"); }")]
    [InlineData("public class Post { public object Made() => typeof(Post).GetConstructor(System.Type.EmptyTypes)!.Invoke(new object[0]); }")]
    [InlineData("public class Post { public void Like() { } public object Of() => typeof(Post).GetMethod(\"Like\")!.CreateDelegate(typeof(System.Action), new Post()); }")]
    [InlineData("public class Post { public object Of() => System.Delegate.CreateDelegate(typeof(System.Action), new Post(), \"Like\"); }")]
    [InlineData("public class Post { public void Like<T>() { } public object Of() => typeof(Post).GetMethod(\"Like\")!.MakeGenericMethod(typeof(int)); }")]
    [InlineData("public class Post { public object Call(System.Delegate like) => like.DynamicInvoke(); }")]
    [InlineData("public class Post { public object Made() => typeof(Post).InvokeMember(\"Like\", System.Reflection.BindingFlags.InvokeMethod, null, new Post(), new object[0]); }")]
    public void Rule_ReportsWhatActsOnAnInstance(string snippet) =>
        Assert.Equal(
            ["STRICT1018"],
            new ReportedIds(new ReflectionRule(), snippet)
        );

    [Theory]
    [InlineData("public class Post { public int Count() => typeof(Post).GetMethods().Length; }")]
    [InlineData("public class Post { public object Names() => typeof(Post).GetProperties(); }")]
    [InlineData("public class Post { public bool Is(System.Type other) => other.IsAssignableFrom(typeof(Post)); }")]
    [InlineData("public class Post { public object Of() => typeof(System.Collections.Generic.List<>).MakeGenericType(typeof(int)); }")]
    [InlineData("public class Post { public object Marks() => typeof(Post).GetCustomAttributes(false); }")]
    [InlineData("public class Post { public int Call(System.Func<int> likes) => likes.Invoke(); }")]
    [InlineData("public class Post { public object Read(System.Threading.ThreadLocal<int> likes) => likes.Value; }")]
    public void Rule_PassesTheInspectionOfAType(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ReflectionRule(), snippet)
        );

    [Fact]
    public void Rule_FailsWithHarsh() =>
        Assert.Equal(
            DiagnosticSeverity.Error,
            new ReflectionRule()
                .SupportedDiagnostics[0]
                .DefaultSeverity
        );
}
