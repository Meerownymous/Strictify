# STRICT1021: No object is cast

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want the compiler to settle the type of every object. A cast and an `as` put it off until the program runs, and a
wrong one fails there.

```csharp
// Breaks the rule
public IPosts Cached() =>
    ((IPosts<Draft>)new AsPosts<Draft>(drafts)).Cached();

// Follows it
public IPosts Cached() =>
    new AsPosts<Draft>(drafts)
        .Cached<Draft>();
```

A cast to a base class or to an interface counts too. An assignment or a type argument names that type without a cast.

## What passes

- The conversion of a value passes: `(int)someLong`, `(int)DayOfWeek.Monday`. So does one that a type declares itself.
- A cast that gives a lambda or a method its type passes: `(Func<int>)(() => 42)`.

Taking a value out of an `object`, as in `(int)someObject`, is reported, for its type shows while the program runs.
