# STRICT2004: A broken expression body begins below its arrow

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read a signature by itself and the body below it. The line of the signature ends with `=>`, or with `=> await`.
A chain or a conditional that spans lines then begins on the next line.

```csharp
// Breaks the rule
public int Drafts() => posts.Where(post => post.IsDraft)
    .Count();

// Follows it
public int Drafts() =>
    posts.Where(post => post.IsDraft)
        .Count();

// Follows it, with an await
public async Task<Order[]> Open() => await
    orders.Where(order => order.IsOpen)
        .ToArrayAsync();
```

An `=>` that begins a line breaks the rule, and so does an `await` on the line below its `=>`.

## What passes

- A body on the line of its signature.
- One call or construction behind the `=>` whose arguments span lines.
- A lambda: the rule reads the bodies of members and local functions.
- An `=>` or an `await` right behind a directive such as `#if`, which has no line above to end.
