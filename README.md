# SYSLIB1045 Code Fixer Integration Test

Integration test for [dotnet/runtime#124698](https://github.com/dotnet/runtime/pull/124698),
which fixes the SYSLIB1045 code fixer generating duplicate `MyRegex` property names
when batch-fixing multiple `new Regex(...)` / `Regex.IsMatch(...)` calls across
partial class declarations.

## Setup

- .NET 10 console project referencing the **locally-built** analyzer DLL from the PR branch
  (`artifacts/bin/System.Text.RegularExpressions.Generator/Debug/netstandard2.0/`).
  MSBuild conflict resolution picks this over the SDK-bundled copy.
- `.editorconfig` elevates SYSLIB1045 to warning so `dotnet format` acts on it.

## Test sources

28 fixable Regex call sites spread across 12 source files and 7 types:

| Type | Files | Fixable calls | Scenarios |
|------|-------|---------------|-----------|
| `ServiceA` | 3 partial files | 7 | Constructor calls across 3 partials |
| `ServiceB` | 1 file | 4 | Multiple calls in a single (non-partial-split) class |
| `Utilities` | 2 partial files | 4 | Partial struct |
| `Outer` + `Outer.Inner` | 2 partial files | 4 (2+2) | Nested type with partials on both |
| `StaticMethodUser` | 2 partial files | 4 | `Regex.IsMatch/Replace/Split/Matches` static methods |
| `MixedFixable` | 2 partial files | 5 | Fixable mixed with timeout, non-constant pattern, `Regex.Escape` |

3 non-fixable calls verify the analyzer correctly does **not** warn:
- `new Regex("bbb", RegexOptions.None, TimeSpan.FromSeconds(1))` — timeout parameter
- `new Regex(pattern)` — non-constant pattern
- `Regex.Escape(input)` — not a fixable static method

## Commits

- **Before fix**: [`8d54c71`](https://github.com/danmoseley/regex-fixer-integration-test/commit/8d54c71)
  — all Regex calls unfixed
- **After fix**: [`2fad4d3`](https://github.com/danmoseley/regex-fixer-integration-test/commit/2fad4d3)
  — after `dotnet format analyzers --diagnostics SYSLIB1045` (run twice to convergence)

## Results

- All 28 fixable calls converted to `[GeneratedRegex]` properties with unique names
- All 3 non-fixable calls correctly left alone (no SYSLIB1045 warning)
- **Build succeeds** — zero errors, zero warnings
- **Binary runs correctly**

## Note: `dotnet format` cosmetic issues

After the batch fix, `MixedFixable.cs` shows two cosmetic issues that are
**bugs in `dotnet format`/Roslyn's FixAll merge infrastructure**, not in the fixer:

1. A missing blank line between two generated properties (lines 28-29)
2. Properties listed out of name order (`MyRegex1` before `MyRegex`)

The fixer correctly assigns names in source-position order (A&#8594;`MyRegex`,
C&#8594;`MyRegex1`, E&#8594;`MyRegex2`), but the FixAll merge pass reorders and
loses trivia when combining independently-generated insertions.
