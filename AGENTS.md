# Strictify

Design rules for C# as Roslyn analyzers, in two packages with one assembly. The [README](README.md) shows them in use.

## Rules of this repo

The general rules live in the maintainer's Home repo, which is private: `docs/naming.md`, `docs/csharp-design.md`,
`docs/writing.md` and `docs/workflow.md`. This file names what Strictify adds or does differently.

- Strictify is the general source of these rules. A rule names no word of a project that uses it.
- A rule wears `RuleEnvelope`, for the compiler asks for the base class `DiagnosticAnalyzer` in place of an interface.
- Roslyn hands a rule its symbol or node as the base type. One cast where the rule registers is the exception to the
  rule against casts.
- The rules stay on version 4.8.0 of Microsoft.CodeAnalysis.CSharp, the compiler of the .NET 8 SDK. A newer version
  shuts out every older SDK.

## Build and test

```bash
dotnet test
scripts/package-check
```

`package-check` packs both packages and builds projects that reference them. The packages it has proven end up in
`artifacts/`.

## Add a rule

A rule is four new files, and no standing file changes:

| File | What it holds |
| --- | --- |
| `src/Strictify/<Folder>/<Name>Rule.cs` | the rule, with its id, its message and its severity with Harsh |
| `tests/Strictify.Tests/<Folder>/<Name>RuleTests.cs` | what it reports and what it passes |
| `docs/rules/<ID>.md` | its page, with the table of its severities |
| `tests/Breaches/<ID>.cs` | code that breaks it |

- Every rule warns with Tolerant, for `Strictify.globalconfig` sets the category that `RuleEnvelope` gives each one.
- A rule reports a symbol at its `AuthoredLocation`. The compiler drops a report in a generated part of a class.
- The third row of the page's table reads `| warning | error |`, or `| warning | warning |` for a rule that warns with
  Harsh. `package-check` holds the rule to it.
- A breach file compiles without a package. A type of a library, such as `Xunit.FactAttribute`, is declared in it.
- All breach files compile together, so the types of each have a namespace of their own.

## Publish

The maintainer runs the workflow `publish` by hand and enters the version. It repeats the tests and the check, and it
needs the secret `NUGET_API_KEY`.

## Texts

`scripts/prose-check` and the workflow `prose` hold a text to its form. A sentence has twenty-five words at most.

| Text | Blocks | Limit |
| --- | --- | --- |
| Commit message | an order that begins with its verb | 20 words |
| Issue title, pull request title | an order that begins with its verb | 15 words |
| Issue | Situation, `## Why`, `## Wish` with its goal first, `## Done when` | 150 words |
| Pull request | `## What`, `## Why`, `## Verified` | 120 words |
| README, page of a rule | text and code | 4 sentences in a row, 72 characters in a line of code |
