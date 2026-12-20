# STRICT4001: A class carries a word of its own and the noun of its interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to know two things from the name of a class: what it can do, and what sets it apart. The noun of its interface
tells the first, for whoever knows `IOrders` knows its methods. A word in front tells the second.

```csharp
public interface IOrders { Order Order(Guid id); }

// Breaks the rule: the name hides that these are orders
public sealed class Shelf : IOrders { }

// Breaks it too: the name says nothing special
public sealed class Orders : IOrders { }

// Follows it
public sealed class FileOrders : IOrders { }
```

The noun is the last word of the interface's name. The class spells it the same way: `Orders` for an `IOrders`, and
`Order` for an `IOrder`.

## What passes

- An interface of the namespaces `System` and `Xunit`, for a class that implements one is named for what it holds.
- An interface in -able, such as `IPayable`, for it names a trait.
- An interface in `Handler`, `Producer`, `Factory`, `Manager`, `Service` or `Helper`, for these words leave open what a
  class is.
- An interface that arrives only through a base class of a package, as with `Counter : ComponentBase`.

### An envelope of a package

A package may deliver a base class whose name ends in `Envelope`. Whoever derives from a `FactEnvelope` chose its
interface, so the rule asks for the noun there.

## Your own exceptions

The classes of some interfaces have better names without the noun. A rule of a shop is called `IsOverdue`, for that is
the fact it states. We list such interfaces in the `.editorconfig`, separated by commas:

```ini
[*.cs]
strictify.interfaces_without_noun = IRule, IDeed
```
