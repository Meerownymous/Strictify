# STRICT2005: A line holds one step

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read one step for each line, and to see the changed step alone in a diff. A step is a call or a construction. The
length of a line does not matter.

```csharp
// Breaks the rule
var sum = Math.Round(Math.Max(order.Total, invoice.Total));
var drafts = posts.Where(post => post.IsDraft).Count();

// Follows it
var sum = Math.Round(
    Math.Max(order.Total, invoice.Total)
);
var drafts = posts.Where(post => post.IsDraft)
    .Count();
```

Three places begin a line:

- A call behind the first of its chain, unless it follows a closing line: `).Count()`.
- Each argument of a call that holds a call with arguments. The items of a collection expression are read the same way.
- A body of more than one step, below its `=>`, and the source of a `foreach`, below its `in`.

```csharp
foreach (var post in
    posts.Where(post => post.IsDraft)
        .OrderBy(post => post.Title)
)
    Show(post);
```

## What passes

These count as values, and any number of them may share a line:

| What | Example |
| --- | --- |
| a call without arguments | `Show(order.Invoice())` |
| a target-typed construction | `Show(new(order))` |
| a construction of values | `Show(new Invoice(order, 1))` |
| a lambda that holds one call | `posts.Any(post => known.Contains(post))` |
| whatever an interpolated string or an attribute holds | `$"{posts.Distinct().Count()}"` |
| a chain that starts at a value the code spells out | `"draft,paid".Split(',').Count()` |

A construction of values takes only names, literals and the values above. A construction that takes one with
arguments is a step, as a call with arguments is: `new Cached(new Posts(db))`.
