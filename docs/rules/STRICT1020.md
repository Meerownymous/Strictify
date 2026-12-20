# STRICT1020: A class wears the envelope of its interface

| Tolerant | Harsh |
| --- | --- |
| warning | error |

An envelope is an abstract class that implements an interface by handing each call on. We want it to hold all the
forwarding, so the class that derives from it says only what is special about it.

```csharp
// The envelope of IPayment
public abstract class PaymentEnvelope(Func<bool> settled) : IPayment
{
    public bool IsSettled() => settled();
}

// Breaks the rule
public sealed class CardPayment(ICard card) : IPayment
{
    public bool IsSettled() => card.IsCharged();
}

// Follows it
public sealed class CardPayment(ICard card) : PaymentEnvelope(
    card.IsCharged
);
```

## When the rule asks for an envelope

The rule speaks once your code holds an envelope for the interface. It knows one by three signs:

- The class is abstract.
- It implements the interface.
- It is named for the interface: `PaymentEnvelope` for `IPayment`.

### Envelopes of other projects

An envelope in a project that you reference counts too, and one of a package does not.

### Records and structs

A record and a struct cannot derive from an envelope, so the rule asks for a class in their place.

## An interface with a generic member

A lambda states no generic member such as `T Archive<T>()`. A class whose interface has one implements it by itself, and
passes. That ends where a class beside the envelope takes lambdas alone, as a `LambdaArchives(Func<object>)` does. Every
other class can then wear the envelope and hand it that one.
