# STRICT4010: An envelope is named for the interface it implements

| Tolerant | Harsh |
| --- | --- |
| warning | error |

An envelope hands on the calls of one interface. We want its name to tell which one, so whoever knows `IOrders` knows
what an `OrdersEnvelope` gives.

```csharp
public interface IOrders { int Count(); }

// Breaks the rule: no IOrderRows exists, and it does work of its own
public abstract class OrderRowsEnvelope : List<string>
{
    public OrderRowsEnvelope(IOrders orders) =>
        Add($"{orders.Count()} orders");
}

// Follows it: the envelope of IOrders
public abstract class OrdersEnvelope(IOrders inner) : IOrders
{
    public int Count() => inner.Count();
}
```

## Work of its own is a class

A base class that shares work between its heirs hides it in the inheritance. We compose the work into a class, and the
heirs hand it to an envelope. An interface of .NET has an envelope too: `EnumerableEnvelope<T>` for an `IEnumerable<T>`.

```csharp
using System.Collections;
using System.Collections.Generic;

// Follows it: the envelope of IEnumerable<T>
public abstract class EnumerableEnvelope<T>(IEnumerable<T> inner)
    : IEnumerable<T>
{
    public IEnumerator<T> GetEnumerator() => inner.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
```

## What the rule holds to it

The rule reads each abstract class whose name ends in `Envelope`. The class declares the interface by itself and has no
base class, for a base class would bring work of its own. An envelope that inherits from another one is reported too.

## What passes

- A record such as `PaperEnvelope`, for it holds data
- A class that is not abstract, for nobody has to derive from it

## A base class of a framework

Some frameworks offer a base class and no interface, as .NET does with `Stream`. A class over it that hands calls on is
no envelope of ours, and another name says so: `ForwardingStream`. If we want to keep the name, we switch the rule off
for that file in the `.editorconfig`.
