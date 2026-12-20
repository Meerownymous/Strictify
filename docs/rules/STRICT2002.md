# STRICT2002: A broken chain takes a line for each further call

| Tolerant | Harsh |
| --- | --- |
| warning | warning |

We want to read a chain as a list of its steps. If one call of it begins a line, each further call begins one too, one
level under the line that the chain starts on. The first line keeps one step: a name with its first call, or a construction
by itself.

```csharp
// Breaks the rule: two steps share the first line
var drafts = posts.Where(post => post.IsDraft).Distinct()
    .Count();

// Follows it
var drafts = posts.Where(post => post.IsDraft)
    .Distinct()
    .Count();

// Follows it too
var drafts = new FilePosts(folder)
    .Drafts()
    .Count();
```

A `?.` counts as a `.` does.

## What passes

| What | Because |
| --- | --- |
| a chain on one line | [STRICT2005](STRICT2005.md) asks for its breaks |
| a call behind a closing line: `).Distinct()` | [STRICT2006](STRICT2006.md) asks for it there |
| a `.` right below a closing line, at any depth | [STRICT2006](STRICT2006.md) asks for it behind that line |
| a property beside a call: `order.Invoice().Total` | it takes no step |
| a first call beside a value: `"draft,paid".Split(',')` | a value written down is no step |
| calls at any depth behind a string over several lines | its quotes have a depth of their own |

## Options

One level is the `indent_size` of your `.editorconfig`, then its `tab_width`, and 4 where it names neither. A tab counts
as one level.

```ini
[*.cs]
indent_size = 2
```
