using Xunit;

namespace Strictify.Tests;

public sealed class PackagedRulesTests
{
    [Fact]
    public void Rules_HaveAPageEach() =>
        Assert.Equal(
            Directory.GetFiles(
                Path.Combine(AppContext.BaseDirectory, "Pages")
            ).Select(page => Path.GetFileNameWithoutExtension(page))
                .Order(),
            new PackagedRules()
                .SelectMany(rule => rule.SupportedDiagnostics)
                .Select(descriptor => descriptor.Id)
                .Order()
        );

    [Fact]
    public void Rules_LinkToTheirPage() =>
        Assert.DoesNotContain(
            new PackagedRules()
                .SelectMany(rule => rule.SupportedDiagnostics),
            descriptor => !descriptor.HelpLinkUri.EndsWith($"/docs/rules/{descriptor.Id}.md")
        );
}
