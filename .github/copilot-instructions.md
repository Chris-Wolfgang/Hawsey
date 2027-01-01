# Copilot Coding Agent Instructions

## Repository Summary

Hawsey is a C# implementation of a four-player team trick-taking card game played with a pinochle deck. The repository contains a game-engine library, a Blazor WebAssembly app, their tests (one project runs the engine tests as a Native AOT binary), benchmarks, and an example that plays seeded games. The .NET MAUI app is developed on the `dev/maui` branch and is not on `main`. It was generated from `Chris-Wolfgang/repo-template` (`.template-version` records the template commit).

**Primary Language**: C#
**Solution**: `Hawsey.slnx`

| Project | Target frameworks |
|---|---|
| `src/Wolfgang.Hawsey.Engine` | `netstandard2.0;net10.0;net11.0` |
| `src/Wolfgang.Hawsey.UI.Blazor` | `net10.0` (Blazor WebAssembly host) |
| `src/Wolfgang.Hawsey.UI.Shared` | `net10.0` (the Blazor app's Razor components) |
| `tests/Wolfgang.Hawsey.Engine.Tests.Unit` | `net462` through `net11.0` (10 TFMs) |
| `tests/Wolfgang.Hawsey.UI.Shared.Tests.Unit` | `net10.0` |
| `tests/Wolfgang.Hawsey.UI.Blazor.Tests.Unit` | `net10.0` (bUnit tests for the Blazor host) |
| `tests/Wolfgang.Hawsey.Engine.Tests.Concurrency` | `net10.0` (Coyote) |
| `tests/Wolfgang.Hawsey.Engine.Tests.Aot` | `net10.0` (the engine unit tests, published and run as a Native AOT binary by `aot-smoke.yaml`; not a `dotnet test` project) |
| `benchmarks/Wolfgang.Hawsey.Engine.Benchmarks` | `net10.0` |
| `examples/Wolfgang.Hawsey.Engine.SeededGames` | `net10.0` |

## Build and Validation Instructions

### Prerequisites
- .NET 11 SDK (`global.json` pins `11.0.100`)
- Local tools pinned in `.config/dotnet-tools.json`: `dotnet tool restore`

### Build and test

```powershell
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```

To build only the engine: `dotnet build src/Wolfgang.Hawsey.Engine --configuration Release`.

To run the Windows stage of the PR workflow locally (build, tests on every TFM, coverage gates, DevSkim, gitleaks):

```powershell
pwsh ./scripts/build-pr.ps1
```

### Critical Build Requirements
- **Warnings as errors**: `TreatWarningsAsErrors` is on for Release builds (`Directory.Build.props`).
- **Code coverage**: 95% line coverage for `src/` assemblies and 100% for test assemblies (`CODECOV_MINIMUM` / `CODECOV_TEST_MINIMUM` in `pr.yaml`).
- **Banned APIs**: `BannedSymbols.txt` bans blocking and synchronous APIs (`Task.Wait`, `Task.Result`, `Thread.Sleep`, synchronous file and stream I/O, `DateTime.Now`, and others).
- **Changelog**: a PR that changes `src/` adds a fragment under `changelog/unreleased/` (see `changelog/unreleased/README.md`) or carries the `no-changelog` label. The check reads labels only when a commit is pushed, so push a commit after adding the label; a re-run reuses the old labels.
- **Protected files**: workflows, `.editorconfig`, `Directory.Build.props`, `BannedSymbols.txt` and the other files listed in `.github/workflows/protected-files.yaml` go in their own PR. The Protected Files Guard fails a PR that mixes them with other changes.

## Project Layout and Architecture

- The engine (`src/Wolfgang.Hawsey.Engine`) is UI-agnostic and does no I/O. Each `GameEngine` method takes the current `GameState` and returns the next one. Namespaces follow folders: `Bidding`, `Cards`, `Game`, `Players`, `Rules`, `Scoring`, `Strategy`, `TrickPlay` under `Wolfgang.Hawsey.Engine`.
- Card comparisons go through `CardRanking` (bowers change a card's effective suit and rank). See `docs/adr/` for the design decisions.
- The Blazor app (`src/Wolfgang.Hawsey.UI.Blazor`, components in `src/Wolfgang.Hawsey.UI.Shared`) uses the engine by project reference, as does the MAUI app on `dev/maui`. Game logic that needs no UI framework (the AI, the human-vs-AI `GameSession`) belongs in the engine, not in a UI (ADR 0007).

### Key Configuration Files
- `.editorconfig`: code style and analyzer severities
- `Directory.Build.props`: shared build settings and analyzer package references
- `BannedSymbols.txt`: banned APIs
- `coverlet.runsettings`: coverage settings
- `.gitleaks.toml`: secrets-scan configuration

### GitHub Integration
- `.github/workflows/pr.yaml`: PR checks (gitleaks, project detection, changelog fragment check, InspectCode, Linux/Windows/macOS test stages with coverage gates, DevSkim)
- `.github/workflows/protected-files.yaml`: protected-files guard
- `.github/workflows/release.yaml`: release on a pushed `vX.Y.Z` tag (the workflow creates the draft GitHub Release and publishes it; a Release published in the UI is refused)
- `.github/workflows/docfx.yaml`: documentation build and deploy
- Other workflows cover CodeQL, Semgrep, Scorecard, Stryker mutation testing, Coyote, fuzzing, benchmarks, the AOT smoke test, reproducible builds, and `release-apps.yaml` (builds the apps; `release.yaml` deploys the Blazor app).
- `ISSUE_TEMPLATE/`, `pull_request_template.md`, `CODEOWNERS`, `dependabot.yml`

## Agent Guidelines

1. Follow `.editorconfig` (file-scoped namespaces, Allman braces, 4-space indentation).
2. Add or update tests for every behaviour change. Engine tests run on every TFM, including .NET Framework.
3. Keep public API members documented with XML doc comments.
4. Run the build and tests in Release configuration before submitting.
5. Ensure all GitHub Actions checks pass.
