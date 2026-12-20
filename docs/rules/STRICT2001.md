# STRICT2001: A closing parenthesis is level with its opening line

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to see where a call ends without counting parentheses. A `)` that begins a line, level with the line that opened its
pair, shows it at a glance. The rule holds for every pair that spans lines: arguments, parameters, conditions and groups.

```csharp
// Breaks the rule
var invoice = new Invoice(
    order,
    customer);

// Follows it
var invoice = new Invoice(
    order,
    customer
);
```

## What passes

- A pair on one line.
- A `)` behind other closing signs that begin the line: `});` closes a lambda and its call.
- A pair whose opening line begins with the text of a string, for such a line has no depth of its own.

## Options

The rule compares widths, and a tab counts as one level. The width of a level is the `indent_size` of your
`.editorconfig`, then its `tab_width`, and 4 where it names neither.
