# STRICT1003: A class implements an interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

A caller that knows only the interface takes any class that implements it. If we want to keep posts in a database in
place of files, we hand over another class. A class without an interface can only be replaced by changing its callers.

```csharp
// Breaks the rule
public sealed class FilePosts(string folder)
{
    public string[] Titles() => Directory.GetFiles(folder);
}

// Follows it: a caller takes IPosts and never learns of the files
public sealed class FilePosts(string folder) : IPosts
{
    public string[] Titles() => Directory.GetFiles(folder);
}
```

The rule holds for a struct too, and for a record with a method, an operator or a property with a body.

## Contracts of .NET count for nothing

`IEquatable<T>` and `IComparable<T>` say nothing about a role. A class with one of these alone is reported.
[STRICT1002](STRICT1002.md) lists all such contracts.

## What passes

- A record that only carries values
- A class whose base class brings the interface, such as an exception
- A class with tests of xunit, its own or inherited ones, and a class that nests such classes
- An attribute, a `ref struct` and the class that starts the program, for the language sets their shape
- An analyzer and a suppressor of Roslyn, for the compiler knows them by the base class `DiagnosticAnalyzer` alone
- A class whose only interfaces are `IDisposable` and `IAsyncDisposable`, for its role is a stretch that a `using` ends
- A class that derives from an abstract class of .NET, such as `Stream`, `ExpressionVisitor` or `JsonConverter<T>`, for
  .NET knows it by that class

An abstract class of .NET lies in a library of the runtime, which Microsoft signs with a key it keeps for these
libraries. Our own abstract class has no such key, in a namespace `System` too. ASP.NET Core signs with a key of its
own, so a class that derives from one of its base classes stays reported: see below.

## A framework that asks for a base class

Some frameworks know a class by its base class or by a method of a certain name, and offer no interface:

- A controller of ASP.NET Core derives from `ControllerBase`, and a hub of SignalR from `Hub`.
- A middleware has a public `InvokeAsync`.

The framework calls the public methods of such a class, so [STRICT1010](STRICT1010.md) reports each of them too. We keep
these classes in a folder of their own and switch both rules off there, in the `.editorconfig` of the project:

```ini
[{Controllers,Hubs,Middleware}/**.cs]
dotnet_diagnostic.STRICT1003.severity = none
dotnet_diagnostic.STRICT1010.severity = none
```
