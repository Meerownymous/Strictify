# STRICT3001: A method holds one return statement

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to find the answer of a method in one place. With several returns a reader follows each path to its end to know
what comes back.

```csharp
// Breaks the rule
public decimal Rate()
{
    if (total > 100)
        return 0.1m;
    return 0m;
}

// Follows it
public decimal Rate() => total > 100 ? 0.1m : 0m;
```

A conditional or a switch expression chooses the value. Where a `try`, a loop or a `catch` finds it, a local carries it to
the return:

```csharp
public Invoice Newest()
{
    var newest = invoices.First();
    foreach (var invoice in invoices)
        if (invoice.Date > newest.Date)
            newest = invoice;
    return newest;
}
```

The rule counts for each method, accessor, local function and lambda by itself, and for the statements at the top of a
file.

## What passes

- One `return` in each of them, a `return;` that leaves early included.
- Any number of `yield return` and `yield break`, for an iterator yields where its elements come from.
