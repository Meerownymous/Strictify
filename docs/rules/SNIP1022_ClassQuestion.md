# SNIP1022_ClassQuestion: No object is asked for its type

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to add a new class without searching for every place that asks what an object is. A type test misses the new
class, and the compiler says nothing. But if the interface has a method for it, each class has to answer.

```csharp
// Breaks the rule
public decimal Fee(IPayment payment) =>
    payment is CardPayment ? 0.3m : 0m;

// Follows it: each payment knows its own fee
public decimal Fee(IPayment payment) =>
    payment.Fee();
```

The rule reports an `is` with a type, a pattern that names one, a `case` with one, and a call of `GetType()`. It also
reports `OfType` and `Cast` on a collection with a single object, because they ask the same thing in other words:

```csharp
// Breaks the rule
public bool IsCard(IPayment payment) =>
    new[] { payment }.OfType<CardPayment>().Any();
```

## What passes

- A pattern on a value passes: `is false`, `is { Length: 0 }`, `is OrderState.Paid`.
- `nameof` and `typeof` pass, because the compiler knows their result.
- A `catch` that names its exception passes: `catch (IOException)`.
- `OfType` passes on a collection of many objects, as in `payments.OfType<CardPayment>()`, or if it only leaves out
  null, as in `new[] { folder }.OfType<string>()` for a `string? folder`.

## A third-party API

In some libraries, you can only tell objects apart by their class, and there is no method to ask. There we may ask for
the type, close to the API:

```csharp
public bool IsExtension(ISymbol member) =>
    member is IMethodSymbol { IsExtensionMethod: true };
```

- You may ask a value from a package whether it is another class from a package, as Roslyn needs it.
- You may ask an expression of `System.Linq.Expressions` what kind it is.
- You may ask an exception for its class, even if it is one of our own. `GetType()` passes too.

So a log can name the kind of a failure:

```csharp
public string Line(Exception failure) =>
    $"{failure.GetType().Name}: {failure.Message}";
```

What counts is the class that the code declares. The rule still reports an exception that is declared as `object`. It
also reports every other class of .NET, such as a list or a stream.

## What the rule can't see

The rule only recognizes a collection with a single object if you create it in the call itself. If it comes from a
variable, it passes unnoticed.

## Equals asks for a type

`Equals(object? obj)` takes any object and has to ask what it is. The rule reports it, because a record compares its
values without any code from us. The compiler generates that `Equals` and keeps it in step with the values:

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

A `record struct` does the same for a struct. If it has to stay a class, mark the method with a pragma, because .NET
dictates its signature:

```csharp
// .NET passes an object to Equals.
#pragma warning disable SNIP1022_ClassQuestion
public override bool Equals(object? obj) =>
    obj is Price other && other.amount == amount;
#pragma warning restore SNIP1022_ClassQuestion
```

## Several outcomes

If a method returns one of several things, a `OneOf` names them all and `Match` handles each case:
[SNIP1017_OneOfMatch](SNIP1017_OneOfMatch.md). A type pattern on its `Value` passes if it names a case, as in
`outcome is { Value: StalePlan }` or a `switch` on `outcome.Value`. The type of the `OneOf` names every case, so nobody
can add a class unnoticed. The rule still reports a class that implements a case, such as `CardPayment` in a
`OneOf<IPayment, Error>`.
