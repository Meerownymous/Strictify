using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class InterfaceRequiredRuleTests
{
    [Theory]
    [InlineData("public sealed class Invoice { public string Number() => \"7\"; }")]
    [InlineData("public readonly struct Invoice { public string Number() => \"7\"; }")]
    public void Rule_ReportsAClassWithoutInterface(string snippet) =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );

    [Theory]
    [InlineData("public string Label() => Number;")]
    [InlineData("public string Label => Number.ToUpper();")]
    [InlineData("public static Invoice operator +(Invoice left, Invoice right) => left;")]
    public void Rule_ReportsARecordWithBehaviourAndWithoutInterface(string member) =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                $$"""public sealed record Invoice(string Number) { {{member}} }"""
            )
        );

    [Fact]
    public void Rule_ReportsADerivedRecordWithBehaviourAndWithoutInterface() =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                """
                public record Numbered(string Number);
                public sealed record Invoice(string Number) : Numbered(Number) { public string Label() => Number; }
                """
            )
        );

    [Theory]
    [InlineData("System.IEquatable<Invoice>", "public bool Equals(Invoice other) => true;")]
    [InlineData("System.IComparable<Invoice>", "public int CompareTo(Invoice other) => 0;")]
    [InlineData("System.IDisposable, System.IEquatable<Invoice>", "public void Dispose() { } public bool Equals(Invoice other) => true;")]
    public void Rule_ReportsAClassWithNothingButAContractOfDotNet(string contract, string member) =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                $$"""public sealed class Invoice : {{contract}} { {{member}} }"""
            )
        );

    [Theory]
    [InlineData("System.IDisposable", "public void Dispose() { }")]
    [InlineData("System.IAsyncDisposable", "public System.Threading.Tasks.ValueTask DisposeAsync() => default;")]
    [InlineData(
        "System.IDisposable, System.IAsyncDisposable",
        "public void Dispose() { } public System.Threading.Tasks.ValueTask DisposeAsync() => default;"
    )]
    public void Rule_PassesAClassThatIsDisposableAlone(string contract, string member) =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceRequiredRule(),
                $$"""public sealed class Lease : {{contract}} { {{member}} }"""
            )
        );

    [Theory]
    [InlineData("public readonly struct Lease : System.IDisposable { public void Dispose() { } }")]
    [InlineData(
        """
        public abstract class LeaseEnvelope : System.IDisposable { public void Dispose() { } }
        public sealed class Lease : LeaseEnvelope { }
        """
    )]
    public void Rule_PassesAStructAndAClassOfOurBaseClassThatAreDisposableAlone(string snippet) =>
        Assert.Empty(
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );

    [Fact]
    public void Rule_PassesADisposableClassWithInterface() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceRequiredRule(),
                """
                public interface INumber { string Number(); }
                public sealed class InvoiceNumber : INumber, System.IDisposable
                {
                    public string Number() => "7";
                    public void Dispose() { }
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAClassWithInterface() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceRequiredRule(),
                """
                public interface INumber { string Number(); }
                public sealed class InvoiceNumber : INumber { public string Number() => "7"; }
                """
            )
        );

    [Theory]
    [InlineData(
        """
        public sealed class Titles : IEnumerable<string>
        {
            public IEnumerator<string> GetEnumerator() => Enumerable.Empty<string>().GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
        """
    )]
    [InlineData(
        """
        public sealed class Variables : IReadOnlyDictionary<string, string>
        {
            public string this[string key] => key;
            public IEnumerable<string> Keys => Enumerable.Empty<string>();
            public IEnumerable<string> Values => Enumerable.Empty<string>();
            public int Count => 0;
            public bool ContainsKey(string key) => false;
            public bool TryGetValue(string key, out string value) { value = key; return false; }
            public IEnumerator<KeyValuePair<string, string>> GetEnumerator() =>
                Enumerable.Empty<KeyValuePair<string, string>>().GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
        """
    )]
    public void Rule_PassesAClassWhoseInterfaceIsACollectionOfDotNet(string snippet) =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceRequiredRule(),
                $"using System.Collections; using System.Collections.Generic; using System.Linq; {snippet}"
            )
        );

    [Fact]
    public void Rule_NamesTheInterfaceToTake() =>
        Assert.Equal(
            "'Invoice' implements no interface that names its role. Take one that stands and tells it apart, such as IEnumerable<T> for a list of things. Else a new one names a concept with room for two more forms, and an envelope is no such form.",
            new ReportedDiagnostics(
                new InterfaceRequiredRule(),
                "public sealed class Invoice { public string Number() => \"7\"; }"
            ).Single()
                .GetMessage()
        );

    [Fact]
    public void Rule_PassesAClassWithTheInterfaceOfItsBaseClass() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceRequiredRule(),
                "public sealed class PaymentDeclinedException : System.Exception { }"
            )
        );

    [Fact]
    public void Rule_ReportsAClassWhoseBaseClassHasNoInterface() =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                "public sealed class InvoiceArguments : System.EventArgs { }"
            )
        );

    [Theory]
    [InlineData(
        """
        public sealed class InvoiceRule : Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
        {
            public override System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics => [];
            public override void Initialize(Microsoft.CodeAnalysis.Diagnostics.AnalysisContext context) { }
        }
        """
    )]
    [InlineData(
        """
        public abstract class InvoiceRuleEnvelope : Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer
        {
            public override System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.DiagnosticDescriptor> SupportedDiagnostics => [];
            public override void Initialize(Microsoft.CodeAnalysis.Diagnostics.AnalysisContext context) { }
        }
        public sealed class InvoiceRule : InvoiceRuleEnvelope { }
        """
    )]
    [InlineData(
        """
        public sealed class InvoiceSuppressor : Microsoft.CodeAnalysis.Diagnostics.DiagnosticSuppressor
        {
            public override System.Collections.Immutable.ImmutableArray<Microsoft.CodeAnalysis.SuppressionDescriptor> SupportedSuppressions => [];
            public override void ReportSuppressions(Microsoft.CodeAnalysis.Diagnostics.SuppressionAnalysisContext context) { }
        }
        """
    )]
    public void Rule_PassesAnAnalyzer(string snippet) =>
        Assert.Empty(
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsAClassWithAnotherBaseClassOfTheCompiler() =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                """
                public sealed class InvoiceOptions : Microsoft.CodeAnalysis.Diagnostics.AnalyzerConfigOptions
                {
                    public override bool TryGetValue(string key, out string value) { value = key; return true; }
                }
                """
            )
        );

    [Theory]
    [InlineData("public sealed class Renamer : System.Linq.Expressions.ExpressionVisitor { }")]
    [InlineData(
        """
        public sealed class CentsConverter : System.Text.Json.Serialization.JsonConverter<int>
        {
            public override int Read(ref System.Text.Json.Utf8JsonReader reader, System.Type type, System.Text.Json.JsonSerializerOptions options) => reader.GetInt32();
            public override void Write(System.Text.Json.Utf8JsonWriter writer, int value, System.Text.Json.JsonSerializerOptions options) => writer.WriteNumberValue(value);
        }
        """
    )]
    [InlineData(
        """
        public abstract class InvoiceVisitorEnvelope : System.Linq.Expressions.ExpressionVisitor { }
        public sealed class Renamer : InvoiceVisitorEnvelope { }
        """
    )]
    public void Rule_PassesAClassOfAnAbstractClassOfDotNet(string snippet) =>
        Assert.Empty(
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );

    [Theory]
    [InlineData("Shop", "namespace Shop; public abstract class Converter { }", "Shop.Converter")]
    [InlineData("System.IO.Piping", "namespace System.IO; public abstract class Pipe { }", "System.IO.Pipe")]
    [InlineData(
        "Microsoft.AspNetCore.SignalR.Core",
        "namespace Microsoft.AspNetCore.SignalR; public abstract class Hub : System.IDisposable { public void Dispose() { } }",
        "Microsoft.AspNetCore.SignalR.Hub"
    )]
    public void Rule_ReportsAClassOfAnAbstractClassOfAnotherProject(string project, string baseSnippet, string baseClass) =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                [
                    CSharpSyntaxTree.ParseText($"public sealed class Invoice : {baseClass} {{ }}")
                ],
                "",
                CSharpCompilation.Create(
                    project,
                    [
                        CSharpSyntaxTree.ParseText(baseSnippet)
                    ],
                    new PlatformReferences(),
                    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                ).ToMetadataReference()
            )
        );

    [Fact]
    public void Rule_ReportsAClassOfAnAbstractClassInTheNamespaceSystem() =>
        Assert.Equal(
            ["STRICT1003", "STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                """
                namespace System.IO { public abstract class Pipe { } }
                public sealed class FilePipe : System.IO.Pipe { }
                """
            )
        );

    [Theory]
    [InlineData("public sealed class Notes : System.IO.MemoryStream { }")]
    [InlineData(
        """
        public class Renamer : System.Linq.Expressions.ExpressionVisitor { }
        public sealed class TitleRenamer : Renamer { }
        """
    )]
    [InlineData(
        """
        public class Log : System.IO.Stream
        {
            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => false;
            public override long Length => 0;
            public override long Position { get => 0; set { } }
            public override void Flush() { }
            public override int Read(byte[] buffer, int offset, int count) => 0;
            public override long Seek(long offset, System.IO.SeekOrigin origin) => 0;
            public override void SetLength(long value) { }
            public override void Write(byte[] buffer, int offset, int count) { }
        }
        public sealed class FileLog : Log { }
        """
    )]
    public void Rule_ReportsAClassBelowAConcreteClass(string snippet) =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );

    [Fact]
    public void Rule_ReportsAClassOfAnAbstractClassOfRoslyn() =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                "public sealed class TitleWalker : Microsoft.CodeAnalysis.CSharp.CSharpSyntaxWalker { }"
            )
        );

    [Fact]
    public void Rule_ReportsAClassOfAConcreteClassOfDotNet() =>
        Assert.Equal(
            ["STRICT1003"],
            new ReportedIds(
                new InterfaceRequiredRule(),
                "public sealed class Dice : System.Random { }"
            )
        );

    [Theory]
    [InlineData("public sealed record Invoice(string Number, int Total);")]
    [InlineData("public readonly record struct Invoice(string Number, int Total);")]
    [InlineData("public sealed record Invoice { public required string Number { get; init; } }")]
    public void Rule_PassesARecordThatCarriesValues(string snippet) =>
        Assert.Empty(
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );

    [Fact]
    public void Rule_PassesARecordWithGeneratedBehaviour() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceRequiredRule(),
                [
                    CSharpSyntaxTree.ParseText("public sealed partial record Invoice(string Number);", path: "Invoice.cs"),
                    CSharpSyntaxTree.ParseText(
                        "public sealed partial record Invoice { public string AsJson() => Number; }",
                        path: "Invoice.g.cs"
                    )
                ]
            )
        );

    [Fact]
    public void Rule_PassesATestClass() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceRequiredRule(),
                """
                public sealed class InvoiceTests
                {
                    [Xunit.Fact]
                    public void Invoice_IsNumbered() => Xunit.Assert.True(true);
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesATestClassThatInheritsItsTests() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceRequiredRule(),
                """
                public abstract class InvoicesTests { [Xunit.Fact] public void Invoice_IsNumbered() { } }
                public sealed class FileInvoicesTests : InvoicesTests { }
                """
            )
        );

    [Theory]
    [InlineData("public sealed class InvoicesTests { public sealed class Paid { [Xunit.Fact] public void Invoice_IsNumbered() { } } }")]
    [InlineData("public sealed class InvoicesTests { public sealed class Paid { public sealed class Late { [Xunit.Fact] public void Invoice_IsNumbered() { } } } }")]
    public void Rule_PassesAClassThatNestsTestClasses(string snippet) =>
        Assert.Empty(
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );

    [Theory]
    [InlineData("public sealed class InvoicedAttribute : System.Attribute { }")]
    [InlineData("public ref struct Digits { public System.Span<char> Signs; }")]
    [InlineData("public class Program { private static void Main() { } }")]
    [InlineData("public static class TitleSmarts { public static string Shouted(this string title) => title.ToUpper(); }")]
    [InlineData("public enum Payment { Open, Paid }")]
    [InlineData("public delegate int Total(int net);")]
    public void Rule_PassesWhatTheLanguageGivesNoInterface(string snippet) =>
        Assert.Empty(
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );

    [Theory]
    [InlineData("System.Console.WriteLine();")]
    [InlineData("System.Console.WriteLine(); public partial class Program { }")]
    public void Rule_PassesTopLevelStatements(string snippet) =>
        Assert.DoesNotContain(
            "STRICT1003",
            new ReportedIds(new InterfaceRequiredRule(), snippet)
        );
}
