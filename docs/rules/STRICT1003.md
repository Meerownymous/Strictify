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

`IDisposable`, `IAsyncDisposable`, `IEquatable<T>` and `IComparable<T>` say nothing about a role. A class with one of
these alone is reported. [STRICT1002](STRICT1002.md) lists them all.

## What passes

- A record that only carries values
- A class whose base class brings the interface, such as an exception
- A class with tests of xunit, its own or inherited ones
- An attribute, a `ref struct` and the class that starts the program, for the language sets their shape

## A framework that asks for a base class

Some frameworks know a class by its base class and offer no interface. We leave such a class to them and say so:

```csharp
// The framework finds its controllers by this base class.
#pragma warning disable STRICT1003
public sealed class OrderController : ControllerBase { }
#pragma warning restore STRICT1003
```
