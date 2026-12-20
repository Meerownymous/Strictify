using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Strictify.Types;
using Xunit;

namespace Strictify.Tests.Types;

public sealed class InterfaceCountRuleTests
{
    [Theory]
    [InlineData("class")]
    [InlineData("struct")]
    [InlineData("record")]
    public void Rule_ReportsTwoInterfaces(string kind) =>
        Assert.Equal(
            ["STRICT1002"],
            new ReportedIds(
                new InterfaceCountRule(),
                $$"""
                public interface IName { string Name(); }
                public interface IAge { int Age(); }
                public {{kind}} Person : IName, IAge
                {
                    public string Name() => "Ada";
                    public int Age() => 36;
                }
                """
            )
        );

    [Fact]
    public void Rule_ReportsAClassAddingAnInterfaceToItsBaseClass() =>
        Assert.Equal(
            ["STRICT1002"],
            new ReportedIds(
                new InterfaceCountRule(),
                """
                public interface IName { string Name(); }
                public interface IAge { int Age(); }
                public abstract class Named : IName { public string Name() => "Ada"; }
                public sealed class Person : Named, IAge { public int Age() => 36; }
                """
            )
        );

    [Fact]
    public void Rule_LeavesOutTheInterfacesOfABaseClassInAnotherProject() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceCountRule(),
                [
                    CSharpSyntaxTree.ParseText("public sealed class Person : Named, System.ICloneable { public object Clone() => this; }")
                ],
                "",
                CSharpCompilation.Create(
                    "Project",
                    [
                        CSharpSyntaxTree.ParseText(
                            """
                            public interface IName { string Name(); }
                            public abstract class Named : IName { public string Name() => "Ada"; }
                            """
                        )
                    ],
                    new PlatformReferences(),
                    new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
                ).ToMetadataReference()
            )
        );

    [Fact]
    public void Rule_NamesTheClassAndItsNumberOfInterfaces() =>
        Assert.StartsWith(
            "'Person' implements 2 interfaces.",
            new ReportedDiagnostics(
                new InterfaceCountRule(),
                """
                public interface IName { string Name(); }
                public interface IAge { int Age(); }
                public sealed class Person : IName, IAge
                {
                    public string Name() => "Ada";
                    public int Age() => 36;
                }
                """
            ).Single()
                .GetMessage()
        );

    [Theory]
    [InlineData("System.IDisposable", "public void Dispose() { }")]
    [InlineData("System.IAsyncDisposable", "public System.Threading.Tasks.ValueTask DisposeAsync() => default;")]
    [InlineData("System.IEquatable<Person>", "public bool Equals(Person other) => true;")]
    [InlineData("System.IComparable<Person>", "public int CompareTo(Person other) => 0;")]
    public void Rule_LeavesOutAContractOfDotNet(string contract, string member) =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceCountRule(),
                $$"""
                public interface IName { string Name(); }
                public sealed class Person : IName, {{contract}}
                {
                    public string Name() => "Ada";
                    {{member}}
                }
                """
            )
        );

    [Fact]
    public void Rule_LeavesOutTheEnumerableBesideItsGenericTwin() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceCountRule(),
                """
                using System.Collections;
                using System.Collections.Generic;
                using System.Linq;
                public sealed class Names : IEnumerable<string>, IEnumerable
                {
                    public IEnumerator<string> GetEnumerator() => Enumerable.Empty<string>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """
            )
        );

    [Fact]
    public void Rule_LeavesOutTheEnumerableBesideACollection() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceCountRule(),
                """
                using System.Collections;
                using System.Collections.Generic;
                using System.Linq;
                public sealed class Ages : IReadOnlyCollection<int>, IEnumerable
                {
                    public int Count => 0;
                    public IEnumerator<int> GetEnumerator() => Enumerable.Empty<int>().GetEnumerator();
                    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
                }
                """
            )
        );

    [Fact]
    public void Rule_CountsTheEnumerableWithoutItsGenericTwin() =>
        Assert.Equal(
            ["STRICT1002"],
            new ReportedIds(
                new InterfaceCountRule(),
                """
                using System.Collections;
                public interface IName { string Name(); }
                public sealed class Names : IName, IEnumerable
                {
                    public string Name() => "Ada";
                    public IEnumerator GetEnumerator() => new string[0].GetEnumerator();
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesADerivedRecordWithOneInterface() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceCountRule(),
                """
                public interface IName { string Name(); }
                public record Named(string Given);
                public sealed record Person(string Given) : Named(Given), IName
                {
                    public string Name() => Given;
                }
                """
            )
        );

    [Fact]
    public void Rule_PassesAnInterfaceThatInheritsTwo() =>
        Assert.Empty(
            new ReportedIds(
                new InterfaceCountRule(),
                """
                public interface IName { string Name(); }
                public interface IAge { int Age(); }
                public interface IPerson : IName, IAge { }
                """
            )
        );
}
