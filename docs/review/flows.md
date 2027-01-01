# Review flow map — Hawsey

The thorough code review (`claude-sessions/standards/code-review.md`) uses this map. A **file pass** reads every file. A **flow pass** traces each flow below end to end, through every file it crosses, and checks the invariants listed against it. When a reviewer finds a flow that is missing, they add it here in the ledger PR.

This map covers the `main` branch (the engine and the Blazor WebAssembly UI). The MAUI app on `dev/maui` is out of scope.

## Areas

A file belongs to the first area whose pattern it matches.

| # | Area | Paths | Files | Lines (approx.) |
|---|---|---|---|---|
| 1 | product | `src/` (Engine, UI.Shared, UI.Blazor), `benchmarks/`, `examples/`, `docs/`, `docfx_project/`, `changelog/`, root `*.md`, `LICENSE` | 95 | 9.2k |
| 2 | tests | `tests/` (Engine unit, Engine concurrency, UI.Shared, UI.Blazor) | 58 | 8.2k |
| 3 | ci-build | `.github/`, `.config/`, `.githooks/`, `scripts/`, and the root build and config files (`.editorconfig`, `.globalconfig`, `.gitleaks.toml`, `.gitattributes`, `.gitignore`, `.template-version`, `Directory.Build.*`, `BannedSymbols.txt`, `global.json`, `Hawsey.slnx*`, `coverlet.runsettings`) | 71 | 15.3k |

## Invariants

| Id | Name | Meaning |
|---|---|---|
| I1 | rules-correct | Every move follows the Hawsey rules and the `HouseRules` in force: bidding goes once round clockwise from the dealer's left, a stuck dealer takes `MinimumBid`, a Hawsey bid is worth `HawseyBidAmount` and the bidder's partner sits out (`PlaysPerHawseyTrick`), follow-suit (`FollowSuitValidator`, `MustBeat`, `MustTrump`) is enforced, and the bowers take their effective suit and rank (ADR 0003). |
| I2 | state-immutable | `GameEngine` methods never mutate the `GameState` they receive; each returns a new state. A rejected move throws (`PlayCard`) or returns null (`TryPlayCard`) and leaves the old state usable (ADR 0002). |
| I3 | phase-guard | A call is accepted only in its `GamePhase` and only for `NextToAct`; anything else fails with a clear exception, never a half-applied state. |
| I4 | scoring | `RoundScore` deltas and team totals are exact; `Winner` is set exactly when a team reaches `PointsToWin` under the rules, and set and failed bids are scored as the README describes. |
| I5 | determinism | With the same `Random` seed the deal, the AI choices and the whole game are the same on every platform, culture and target framework. No culture-sensitive formatting or ordering in engine logic. |
| I6 | session-thread-safety | `GameSession` re-checks phase inside its lock, a new game cancels AI continuations from the old one, and `StateChanged` / game-over events are raised outside the lock and never for a stale game (ADR 0007). |
| I7 | ui-sync | The Blazor UI only reads `GameSession` state and calls its methods; it re-renders on `StateChanged` on the renderer's thread and never offers a move the engine would reject. |
| I8 | api-stability | Public engine surface is tracked by the PublicAPI analyzers, AssemblyVersion follows ADR 0006, and the engine stays AOT- and trim-compatible on net8.0+ and builds on netstandard2.0. |
| I9 | fail-closed | A CI or release gate that cannot evaluate fails instead of passing. Coverage, mutation, fuzz, differential and benchmark gates read real results. |

## Flows

| Id | Flow | Path | Invariants |
|---|---|---|---|
| F1 | Deal and start | `GameEngine.StartGame` / `StartNextRound` → `Deck.CreatePinochleDeck` → `Deck.Shuffle(Random)` → private `Deal` → new `GameState` (`Phase`, `Dealer`, `NextToAct`, `Hands`) | I1 I2 I3 I5 |
| F2 | Bidding | `GameEngine.PlaceBid` → `ValidatePhase` / `ValidatePlayer` → `BidAction` (number bid, pass, `HawseyBid`) → `ValidateNumberBid` → `BiddingResult` (stuck dealer, Hawsey) → trump-selection state | I1 I2 I3 |
| F3 | Trump and Hawsey exchange | `GameEngine.SelectTrump` (`Suit?`, `TrumpMode`) → `GamePhase.HawseyExchange` → `ExchangeHawseyCards` → play phase | I1 I2 I3 |
| F4 | Trick play | `GameEngine.PlayCard` / `TryPlayCard` → `FollowSuitValidator` → `CardRanking.GetEffectiveSuit` / `GetEffectiveRank` / `IsRightBower` / `IsLeftBower` / `CardComparer` → `Trick` → `TrickResult` → `CompletedTricks` | I1 I2 I3 I5 |
| F5 | Round scoring and game over | last trick → `RoundScore` (`DeltaFor`, `TricksFor`) → `NorthSouthScore` / `EastWestScore` → `GameState.Winner` against `HouseRules.PointsToWin` → `StartNextRound` | I1 I4 I2 |
| F6 | AI and headless runs | `IPlayerStrategy` / `SimpleAiStrategy.DecideBid` / `DecideTrump` / `DecidePlay` → `GameRunner.RunGame` (used by benchmarks, the seeded-games example and the differential workflow) | I1 I5 I8 |
| F7 | Game session | `GameSession.StartNewGame(HouseRules?)` → `AdvanceAsync` → `AdvanceAiBiddingAsync` / `HandleTrumpSelectionAsync` / `HandleHawseyExchangeAsync` / `AdvanceAiPlaysAsync` → human calls (`PlaceHumanBid`, `SelectTrump`, `PerformHumanHawseyExchange`, `PlayHumanCard`) → `StateChanged`; checked by the Coyote concurrency tests | I3 I6 I5 |
| F8 | Blazor UI | `Program.cs` → `HawseyHost.Configure` (root components, scoped `GameSession` and `HouseRulesStore`) → `App.razor` → `MainLayout` → `Pages/Index.razor` (`@inject GameSession`) → `StateChanged` → re-render; `HouseRulesDialog` → `HouseRulesStore` (`localStorage`) → rules of the next new game | I7 I6 |
| F9 | Packaging and release | `Directory.Build.*` → engine pack (netstandard2.0; net10.0; net11.0) → PublicAPI analyzers → SourceLink / reproducible build → `release.yaml` (NuGet) and `release-apps.yaml` (Blazor app to gh-pages `/play/`) → `docfx.yaml` | I8 I9 |
| F10 | CI gates | `pr.yaml` stages and `build-pr.ps1`, coverage, `stryker.yaml`, `fuzz.yaml`, `coyote.yaml`, `cross-platform-differential.yaml`, `aot-smoke.yaml`, `benchmarks.yaml` / `pr-benchmarks.yaml`, CodeQL / Semgrep / scorecard / license and actions audits, `protected-files.yaml` | I9 I5 I8 |
