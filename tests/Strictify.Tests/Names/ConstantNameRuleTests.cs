using Strictify.Names;
using Xunit;

namespace Strictify.Tests.Names;

public sealed class ConstantNameRuleTests
{
    [Theory]
    [InlineData("private const int MaxBytes = 4;")]
    [InlineData("private const int max = 4;")]
    [InlineData("private static readonly int[] SIZES = { 4 };")]
    [InlineData("private readonly int BYTES = 4;")]
    [InlineData("private static int BYTES() => 4;")]
    [InlineData("private int MAX_BYTES => 4;")]
    public void Rule_ReportsAConstantInSmallLetters_AndAnotherMemberInCapitals(string member) =>
        Assert.Equal(
            ["STRICT4002"],
            new ReportedIds(new ConstantNameRule(), $$"""public class Log { {{member}} }""")
        );

    [Theory]
    [InlineData("private const int MAX_BYTES = 4;")]
    [InlineData("private const double E = 2.7;")]
    [InlineData("private const int _1 = 4;")]
    [InlineData("private static readonly int[] sizes = { 4 };")]
    [InlineData("private readonly int bytes = 4;")]
    [InlineData("private static int Bytes() => 4;")]
    [InlineData("public int X => 4;")]
    [InlineData("private int _1 = 4;")]
    public void Rule_PassesAConstantInCapitals_AndAnotherMemberInSmallLetters(string member) =>
        Assert.Empty(
            new ReportedIds(new ConstantNameRule(), $$"""public class Log { {{member}} }""")
        );

    [Theory]
    [InlineData("public enum Size { SMALL, Large }")]
    [InlineData("public record Point(int X, int Y);")]
    public void Rule_PassesAnEnumerationAndARecordOfSingleLetters(string snippet) =>
        Assert.Empty(
            new ReportedIds(new ConstantNameRule(), snippet)
        );

    [Theory]
    [InlineData("public abstract class Log { public abstract string SQL(); } public class FileLog : Log { public override string SQL() => \"\"; }")]
    [InlineData("public interface ILog { string SQL(); } public class FileLog : ILog { public string SQL() => \"\"; }")]
    public void Rule_ReportsAnImposedNameOnlyWhereItWasChosen(string snippet) =>
        Assert.Single(
            new ReportedIds(new ConstantNameRule(), snippet)
        );

    [Theory]
    [InlineData("private const int MaxBytes = 4;", "'MaxBytes' is a const. Write it in capitals, such as MAX_BODY_BYTES.")]
    [InlineData("private int BYTES = 4;", "'BYTES' is no const. Write it with small letters, for capitals say that a value never changes.")]
    public void Rule_SaysHowToWriteTheName(string member, string message) =>
        Assert.Equal(
            message,
            new ReportedDiagnostics(new ConstantNameRule(), $$"""public class Log { {{member}} }""")
                .Single()
                .GetMessage()
        );
}
