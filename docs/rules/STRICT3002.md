# STRICT3002: A local that is read once is written where it is read

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read a value where it is used. A local that is read once adds a name to remember, and a line to jump back to.

```csharp
// Breaks the rule
var tax = net * 0.2m;
return net + tax;

// Follows it
return net + net * 0.2m;
```

## What passes

A local stays where its value cannot go:

| What | Example |
| --- | --- |
| a local read twice, assigned again or handed over by `ref` | `total += tax` |
| a `const`, and a declaration with `using` | `using var file = …` |
| a place that runs several times, or later | a loop, a lambda, a query |
| a place in a block, a `try` or a `lock` of its own | `if (isPaid) { … }` |
| another statement than a declaration between the two | `Show(order);` |
| an `await` in the value and at the place | `first + await second` |
| a value that the declaration converts | `object total = 36`, a lambda |
| a place that asks for a name | `nameof(total)` |
| a text that would stand inside another one | `$"{text}"` |
| code in an `#if` of another build that names the local | `#if DEBUG` |

It also stays where the program would do something else without it. A call or a construction would run at another time,
or not at all:

```csharp
// The watch has to start ahead of the count.
var watch = Stopwatch.StartNew();
return (orders.Count(), watch.Elapsed);
```

```csharp
// The post has to go, whoever asks.
var removed = posts.Remove(draft);
return isAdmin && removed;
```

```csharp
// The construction creates the file that is asked for.
var stream = new FileStream(path, FileMode.Create);
return (File.Exists(path), stream);
```

A call that takes a variable by `ref` or `out` may change it, so a local keeps the value from before:

```csharp
// The call moves the position on.
var start = position;
return (Skipped(text, ref position), start);
```

## What the rule does not see

Two reads can still change what a program does, so look twice at them:

| What | Example |
| --- | --- |
| a property read ahead of the value's own call | `var removed = posts.Remove(1); return (posts.Count, removed);` |
| a local function that assigns the variable | `var start = position; return (Moved(), start);` |
