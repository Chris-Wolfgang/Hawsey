# Template drift

Hawsey is generated from [repo-template](https://github.com/Chris-Wolfgang/repo-template),
and `.template-version` records the template commit it last synced to. This page lists
where Hawsey **deliberately** differs from the template, so a drift scan can tell those
files apart from files that have fallen behind. Any difference not listed here is
unexpected: take the template's version, or add the difference here with the reason.

Last full sync: template `e5e665a` (2026-09-26, Hawsey #24).

## Files that differ on purpose

| File | Difference | Why |
|---|---|---|
| `.github/workflows/pr.yaml` | InspectCode `timeout-minutes: 35` (template 20) | Set while the MAUI app (and its `dotnet workload restore`) was on `main`. The app now lives on `dev/maui`, so this can return to the template value. |
| `.github/workflows/pr.yaml` | InspectCode retries when it can't connect to MSBuild | Seen twice on 2026-11-06. It isn't in the template yet. |
| `.github/workflows/pr.yaml` | Adds `Stage 4: Linux ARM64 Tests` and `Stage 5: Windows ARM64 Tests` as one matrix job, `test-arm64`, built from Stage 3's steps | The fleet test-matrix standard requires them (#1078); Hawsey added them before the template had any. The template now has its own Stage 4 and Stage 5 jobs (repo-template#811); compare the two and take the template's form at the next sync. |
| `.github/workflows/pr.yaml`, `scripts/build-pr.ps1` | Stage 1's coverage gate fails when a `src/` assembly has no row in the report | A project no test references was never measured and still passed (#1210). A candidate to feed back to the template. |
| `.github/dependabot.yml` | pip ignores `semgrep`, `mcp`, `opentelemetry-*` and `wcmatch` | `semgrep.txt` uses overrides, which Dependabot can't apply. Update them with the uv command in that file's header. |
| `.github/workflows/codeql.yaml` | `timeout-minutes: 45` (template 30) | Same history as the InspectCode timeout; can return to the template value. |
| `.github/workflows/release.yaml` | Builds and attaches a reproducible-build manifest and `SHA256SUMS.txt`, and attests both with the packages | See [REPRODUCIBLE-BUILD.md](REPRODUCIBLE-BUILD.md) (#91, #1077). Hawsey added this before the template had any. The template's `release.yaml` now writes its own manifest and `SHA256SUMS.txt` (repo-template#808); compare the two and take the template's form at the next sync. |
| `.github/workflows/release.yaml` | The `aot-smoke` job that calls `aot-smoke.yaml`, and `publish-nuget` needing it | The fleet AOT standard requires the gate; the template's `release.yaml` does not carry it yet. Take the template's form when it does. |
| `Directory.Build.props` | A settings block for projects named `*.Tests.Aot` (`PublishAot` and the trim settings) | The fleet AOT standard puts the settings there; the template's file does not carry the block yet. Take the template's form when it does. |
| `.github/workflows/benchmarks.yaml`, `BannedSymbols.txt` | Template placeholders filled in | Project path and namespace are Hawsey's. |
| `coverlet.runsettings` | The comment allows `[ExcludeFromCodeCoverage]` on the Blazor host's `Program.Main` too | `Main` only creates and runs the WebAssembly host, which throws outside a browser; its configuration is in the tested `HawseyHost.Configure` (#1122). Comment only: no setting differs. |
| `.config/dotnet-tools.json` | Adds `microsoft.coyote.cli` | Concurrency tests for the engine's `GameSession` (#843). |
| `.editorconfig` | Trimming, AOT and single-file analyzers at `warning` | The engine is AOT- and trim-compatible (#844). A candidate to feed back to the template. |
| `docfx_project/docfx.json` | API metadata from the engine only, at `TargetFramework` net10.0; placeholders filled in | The engine is the only documented API (the apps are not packages), and it doesn't target the template's old net8.0. |
| `docs/WORKFLOW_SECURITY.md`, `docs/RELEASE-WORKFLOW-SETUP.md`, `.github/copilot-instructions.md`, `README.md`, `CONTRIBUTING.md` | Hawsey's own text | These describe this repository, not the template (#37, #40, #41). |
| `.gitignore`, and trailing whitespace in several workflows | Order and whitespace only | Cosmetic (#814, #822). No behavioural difference. |

## Kept only to match the template

No project here targets `netcoreapp3.1` to `net7.0` any more (#1173), but the workflows keep
the steps for them, so they stay close to the template and future syncs stay simple (#1219):

- the .NET SDKs 3.1 to 7.0 in the `setup-dotnet` steps;
- Stage 1's *Install OpenSSL 1.1 for .NET 5.0* step in `pr.yaml`, which fails the stage when no
  mirror answers;
- Stage 1's `ubuntu-24.04` pin.

When the template drops them, take its version.

## Workflows only Hawsey has

`coyote.yaml`, `cross-platform-differential.yaml`, `fuzz.yaml`, `maui-build.yaml`,
`pr-benchmarks.yaml` and `release-apps.yaml`. These cover engine- and app-specific checks and
the Blazor app's deployment, which the template has no equivalent for.

`aot-smoke.yaml` and `reproducible-build.yaml` are the template's files, not Hawsey's own.
`aot-smoke.yaml` is the template's copy with one line changed (#1419): its `pull_request` trigger
lists `develop` beside `main`, because pull requests here target `develop` and would otherwise
get no AOT run until the release pull request. It publishes and runs every project that sets
`PublishAot`, here `tests/Wolfgang.Hawsey.Engine.Tests.Aot`. Any other difference from the
template in either file is unexpected: take the template's version.

## Template files Hawsey doesn't have

These are template-only by design: `scripts/setup.ps1`, `scripts/Setup-BranchRuleset.ps1`,
`README-TEMPLATE.md`, `REPO-INSTRUCTIONS.md`, `TEMPLATE-PLACEHOLDERS.md`, `LICENSE-*.txt`,
`docs/repository-baseline.md`, `.github/workflows/template-deps.yaml`,
`scripts/Setup-Maintenance.ps1`, `scripts/templates/`, the `.gitkeep` placeholders in `src/`,
`tests/`, `benchmarks/` and `examples/`, and the template's own `changelog/unreleased/*.md`
fragments.

`.github/workflows/semgrep-lock-refresh.yaml` is different: it is not template-only. The template
added it after Hawsey's last full sync, and Hawsey has not taken it yet.

`scripts/Setup-GitHubPages.ps1` was removed (#1439). It is the template's one-time Pages bootstrap,
which deletes itself after a run; the `gh-pages` branch and Pages are already set up here. The
template marks it template-only, so a sync does not bring it back.

`scripts/Fix-BranchRuleset.ps1` was removed (#1359). It recreates the ruleset through
`Setup-BranchRuleset.ps1`, which this repository does not have, so it could never succeed here.
`scripts/upgrade.ps1` still lists it as a missing template file; decline it when syncing.

`.github/ISSUE_TEMPLATE/upstream_gap.yaml` is also skipped. Hawsey is an application with
no upstream library to report gaps in.
