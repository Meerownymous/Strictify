# STRICT1022: No object is asked for its type

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want a new class to fit in without a search for every place that asks what an object is. A type test misses the class
that comes next, and the compiler says nothing. A method of the interface has to be answered by each class.

```csharp
// Breaks the rule
public decimal Fee(IPayment payment) =>
    payment is CardPayment ? 0.3m : 0m;

// Follows it: each payment answers for itself
public decimal Fee(IPayment payment) =>
    payment.Fee();
```

The rule reports an `is` with a type, a pattern that names one, a `case` on one, and a call of `GetType()`.

## What passes

- A pattern on a value passes: `is false`, `is { Length: 0 }`, `is OrderState.Paid`.
- `nameof` and `typeof` pass, for the compiler knows their answer.
- A `catch` that names its exception passes: `catch (IOException)`.

## Equals asks for a type

`Equals(object? obj)` takes any object and has to ask what it is. The rule reports it, for a record compares its values
without a line of ours. The compiler generates that `Equals` and keeps it in step with the values:

```csharp
// Breaks the rule
public sealed class Price(decimal amount) : IPrice
{
    private readonly decimal amount = amount;

    public override bool Equals(object? obj) =>
        obj is Price other && other.amount == amount;
}

// Follows it
public sealed record Price(decimal Amount);
```

A `record struct` does the same for a struct. Where it has to stay a class, a pragma marks the method, for .NET fixes
its signature:

```csharp
// .NET hands Equals an object.
#pragma warning disable STRICT1022
public override bool Equals(object? obj) =>
    obj is Price other && other.amount == amount;
#pragma warning restore STRICT1022
```

## Several outcomes

Where a method answers one of several things, a `OneOf` names them all and `Match` handles each case:
[STRICT1017](STRICT1017.md). A type pattern on its `Value` passes where it names a case, as in
`outcome is { Value: StalePlan }` or a `switch` on `outcome.Value`. The type of the `OneOf` names every case, so no
class comes next unseen. A class of a case stays reported, such as `CardPayment` in a `OneOf<IPayment, Error>`.
