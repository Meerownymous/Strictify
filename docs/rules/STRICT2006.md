# STRICT2006: A call follows the closing line before it

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want a closing line to lead on to the next step, so a chain with long arguments takes no line for a `)` alone. A line of
closing signs alone is a closing line, and the next call goes right behind it.

```csharp
// Breaks the rule
var open = orders.Where(
    order => order.IsOpen && order.Total > 100
)
    .Count();

// Follows it
var open = orders.Where(
    order => order.IsOpen && order.Total > 100
).Count();
```

The rule reads `)`, `]` and `}` alike, and a `?.` as a `.`.

## What passes

- A call on its own line below a line that holds more than closing signs.
- A call below a comment or a directive that follows the closing line.
- A call below the last quotes of a raw string.
