# Strictify

Strictify holds C# code to a set of design rules while it compiles. A breach shows where it is written, in the editor
and in the build:

```text
Person.cs(7,21): STRICT1002: 'Person' implements 2 interfaces.
Split it into one class for each interface, or let one decorate
the other.
```

The rules come as two packages. `Strictify.Tolerant` warns, and `Strictify.Harsh` fails the build.

## Tolerant shows what the rules find

As a developer, I want to see where my code leaves the rules while it still builds.

```bash
dotnet add package Strictify.Tolerant --prerelease
```

Every rule warns. An existing project can start here and work through its warnings.

## Harsh keeps the code to the rules

As a developer, I want a breach to stop the build before it reaches a colleague.

```bash
dotnet add package Strictify.Harsh --prerelease
```

A rule fails the build, and the few that ask for judgement only warn. The page of a rule names its severity.

An analyzer that does not load fails the build too, for a rule that did not run looks like code without a breach. This
holds for a broken analyzer of another package as well, since all share the codes CS8032, CS8033, CS8034 and CS9057.

## An .editorconfig sets each rule to your liking

As a developer, I want to choose the severity of a single rule for my project.

```ini
[*.cs]
# A breach of this rule fails the build, with Tolerant too.
dotnet_diagnostic.STRICT1002.severity = error
```

The severity can be `error`, `warning`, `suggestion` or `none`. It wins over both packages, so it raises Tolerant and
lowers Harsh.

One key sets all rules at once, and a line for a single rule wins over it:

```ini
[*.cs]
dotnet_analyzer_diagnostic.category-Strictify.severity = warning
```

The key for every analyzer, `dotnet_analyzer_diagnostic.severity`, sets Harsh and leaves Tolerant at its warnings.

## A project names its exceptions

As a developer, I want a rule to know the words of my project, so it stays on for all the rest.

```ini
[*.cs]
# A rule of our shop is named for the fact it states: IsOverdue.
strictify.interfaces_without_noun = IRule
```

| Key | Rule | What it lists |
| --- | --- | --- |
| `strictify.interfaces_without_noun` | `STRICT4001` | interfaces whose classes leave their noun out |
| `strictify.echoing_methods` | `STRICT4006` | methods that may be named for what they give back |
| `strictify.interfaces_with_remarks` | `STRICT4008` | interfaces whose remarks may be longer |
| `strictify.empty_types` | `STRICT1008` | types that may be empty |

## The rules about tests know xunit

As a developer, I want my test classes to pass the rules for all other classes.

A test needs no interface, no doc comment and no short name. The rules know one by the `[Fact]` or the `[Theory]` of
xunit. A test of NUnit or MSTest looks like any other method to them, and `STRICT5001` and `STRICT5002` pass over it.
Such a project switches four rules off for the folder of its tests:

```ini
[tests/**.cs]
# A test class implements no interface, and its tests are public.
dotnet_diagnostic.STRICT1003.severity = none
dotnet_diagnostic.STRICT1010.severity = none
# The name of a test class says what it holds to.
dotnet_diagnostic.STRICT1014.severity = none
# The name of a test is a sentence.
dotnet_diagnostic.STRICT4009.severity = none
```

## A project takes one of the two

Both packages hold the same rules at different severities. With both in one project, nothing would say which severity
counts. The build fails and asks to choose one.

```xml
<ItemGroup>
  <PackageReference
    Include="Strictify.Harsh"
    Version="0.1.0-preview.1"
    PrivateAssets="all" />
</ItemGroup>
```

The package serves the project that references it. `PrivateAssets="all"` keeps it out of the packages that you publish
yourself, and `dotnet add package` writes that line for you. Where you list `IncludeAssets`, name `build` among them, for
the rules lie there.

---

## Rules

Each rule has a page with its reason, an example and its severities:
[docs/rules](https://github.com/Meerownymous/Strictify/tree/main/docs/rules). The first digit of an id names its group:

| Ids | Group |
| --- | --- |
| `STRICT1001` to `STRICT1024` | types, null, casts and reflection |
| `STRICT2001` to `STRICT2006` | layout |
| `STRICT3001`, `STRICT3002` | flow |
| `STRICT4001` to `STRICT4009` | names and doc comments |
| `STRICT5001`, `STRICT5002` | tests |

## Requirements

Strictify needs the SDK of .NET 8 or newer, and your project may target any framework. An older compiler cannot run the
rules and says so with CS9057: Harsh fails the build, and Tolerant warns.
