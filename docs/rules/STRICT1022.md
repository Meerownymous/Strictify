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

## Several outcomes

Where a method answers one of several things, a `OneOf` names them all and `Match` handles each case:
[STRICT1017](STRICT1017.md).
