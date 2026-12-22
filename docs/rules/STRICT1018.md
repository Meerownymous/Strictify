# STRICT1018: Reflection reads types only

| Tolerant | Harsh |
| --- | --- |
| warning | error |

We want the compiler to check every call. A call through reflection names its member in a string, so a renamed member
fails while the program runs. Reading the shape of a type is harmless and passes.

```csharp
// Breaks the rule
public IReport Report(Type kind) =>
    (IReport)Activator.CreateInstance(kind);

// Follows it
public IReport Report(Func<IReport> report) =>
    report();
```

## What the rule reports

| Type | Methods |
| --- | --- |
| `Activator`, `Assembly` | `CreateInstance` |
| `MethodInfo`, `ConstructorInfo` | `Invoke` |
| `MethodInfo` | `CreateDelegate`, `MakeGenericMethod` |
| `PropertyInfo`, `FieldInfo` | `GetValue`, `SetValue` |
| `Type` | `InvokeMember` |
| `Delegate` | `DynamicInvoke`, `CreateDelegate` |

## What passes

- Everything that reads a type passes: `GetMethods`, `GetProperties`, `GetCustomAttributes`, `IsAssignableFrom`.
- A delegate called by its own type passes: `report.Invoke()` on a `Func<IReport>`.
