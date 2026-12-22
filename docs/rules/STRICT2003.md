# STRICT2003: A broken conditional begins a line with each of its signs

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to see both answers of a conditional at the same depth. A conditional that spans lines keeps its condition on the
first line, and `?` and `:` each begin a line one level deeper.

```csharp
// Breaks the rule
var total = order.IsPaid ? 0m
    : order.Total;

// Follows it
var total = order.IsPaid
    ? 0m
    : order.Total;
```

A condition that ends in a broken chain takes the next level for its calls. The signs then go one level below them:

```csharp
var discount = orders.Where(order => order.IsPaid)
    .Count() > 10
        ? 0.1m
        : 0m;
```

## What passes

- A conditional on one line.
- A conditional inside the arm of another one, one level under that arm.

## Options

One level is the `indent_size` of your `.editorconfig`, then its `tab_width`, and 4 where it names neither. A tab counts
as one level.
