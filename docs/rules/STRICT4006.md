# STRICT4006: A method that gives back what it is handed names the change

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want to read at the call what becomes of the argument. A method that takes posts and gives back posts did something
to them. Called `Posts`, it repeats its signature and keeps the change to itself.

```csharp
// Breaks the rule
public interface IModeration { IPosts Posts(IPosts posts); }

// Follows it
public interface IModeration { IPosts Moderated(IPosts posts); }
```

A participle says it best, for it takes its noun from the argument: `moderation.Moderated(posts)`. The rule reads
through a `Task` and reports the method where its name was chosen.

## Your own exceptions

A method may have the echo as its best name. We list such methods in the `.editorconfig`, separated by commas:

```ini
[*.cs]
strictify.echoing_methods = Posts, Orders
```
