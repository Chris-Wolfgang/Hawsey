# Hawsey

**Hawsey** is a card game for four players in two teams, played with a pinochle deck. It's popular in Pennsylvania Dutch communities and is a cousin of pinochle and euchre. Here you play it against the computer: you and a computer partner take on two computer opponents.

## ▶️ Play Hawsey

### In your web browser

**[Play Hawsey now](https://chris-wolfgang.github.io/Hawsey/play/)**

It's free, with nothing to install and no account to make. It works on a computer, tablet or phone.

- You sit at the bottom of the table. Your partner sits across from you at the top, and the computer opponents sit on the left and right.
- To play a card, click or tap it. To rearrange your hand, drag the cards.
- You can also play with the keyboard: press Tab to move between your cards, then Enter or Space to play one.
- **NEW GAME** starts over. **Game log** shows what everyone has bid and who won each trick.

### On Android

The Android app isn't available to download yet. When it is, it will be listed on the [Releases page](https://github.com/Chris-Wolfgang/Hawsey/releases) with steps to install it.

Until then, the browser version works on Android phones and tablets: open the link above in Chrome.

---

## 🃏 How to Play

### The deck and the teams

Hawsey uses a pinochle deck of 48 cards: two each of the 9, 10, Jack, Queen, King and Ace in all four suits. Each player is dealt 12 cards.

You and the player across from you are partners. The other two players are a team as well.

### Each hand has three steps

1. **Bid.** Starting at the dealer's left and going once around the table, each player either passes or bids how many of the 12 tricks their team will win. The dealer bids last. The lowest bid is 6 and the highest is 11, or you can call **Hawsey**, explained below. If nobody has bid by the time it reaches the dealer, the dealer is *stuck* and must bid 6 or call Hawsey.
2. **Pick trump.** Whoever wins the bidding picks a trump suit, or plays **Ace High**, where nothing is trump.
3. **Play the tricks.** The bid winner leads the first card, and each player plays one card in turn. You must follow the suit that was led if you can. When you follow suit you must also beat the card that is winning the trick if you can, even if it is your partner's. A trick goes to the highest trump played, or to the highest card of the suit led if nobody played trump. Whoever wins a trick leads the next one.

### The two Jacks (bowers)

When a suit is trump, two Jacks become the top cards:

- The **Jack of trump** is the highest card in the game.
- The **Jack of the other suit of the same colour** is the second highest, and it counts as a trump card. For example, if hearts are trump, the Jack of diamonds is the second-highest trump.

In an Ace High hand there is no trump, so the Jacks are ordinary cards.

### Scoring

- Each trick a team wins is worth 1 point.
- If the bidding team wins at least as many tricks as it bid, it scores every trick it won.
- If it falls short, it is **bucked**: it loses as many points as it bid.
- The other team always scores the tricks it won.
- **The first team to reach 62 points wins.**

### House rules

In the browser game, click **House rules** to play the way your table does:

| Setting | Starts as |
|---|---|
| Must beat the winning card when you follow suit | On |
| Must trump when you can't follow suit | Off |
| Minimum bid | 6 |
| Points to win | 62 |

Changes start with the next new game. Your browser remembers them, so they are still there next time. They stay in that browser; nothing is sent anywhere.

### The Hawsey bid

This bid gives the game its name. You play alone and promise to win all 12 tricks. You discard two cards, your partner hands you their two best cards for your trump suit, and your partner sits out the hand. Win all 12 tricks and you score 24 points. Miss even one and you lose 24.

---

## 👩‍💻 For Developers

The rest of this page is for developers who want to use the game engine in their own code, or to work on this repository.

The game logic is published on NuGet as **Wolfgang.Hawsey.Engine**. The browser game and the Android app in progress both run on it.

[![NuGet](https://img.shields.io/nuget/v/Wolfgang.Hawsey.Engine.svg?logo=nuget&label=NuGet)](https://www.nuget.org/packages/Wolfgang.Hawsey.Engine/)
[![Downloads](https://img.shields.io/nuget/dt/Wolfgang.Hawsey.Engine.svg?logo=nuget&label=downloads)](https://www.nuget.org/packages/Wolfgang.Hawsey.Engine/)
[![PR build](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/Hawsey/pr.yaml?event=pull_request&label=PR%20build&logo=github)](https://github.com/Chris-Wolfgang/Hawsey/actions/workflows/pr.yaml)
[![release](https://img.shields.io/github/actions/workflow/status/Chris-Wolfgang/Hawsey/release.yaml?event=release&label=release&logo=github)](https://github.com/Chris-Wolfgang/Hawsey/actions/workflows/release.yaml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-Multi--Targeted-purple.svg)](https://dotnet.microsoft.com/)
[![GitHub](https://img.shields.io/badge/GitHub-Repository-181717?logo=github)](https://github.com/Chris-Wolfgang/Hawsey)
[![OpenSSF Scorecard](https://api.scorecard.dev/projects/github.com/Chris-Wolfgang/Hawsey/badge)](https://scorecard.dev/viewer/?uri=github.com/Chris-Wolfgang/Hawsey)
[![Coverage](https://img.shields.io/endpoint?url=https://Chris-Wolfgang.github.io/Hawsey/versions/latest/coverage/badge.json&logo=github)](https://Chris-Wolfgang.github.io/Hawsey/versions/latest/coverage/)

---

## 📦 Installation

```bash
dotnet add package Wolfgang.Hawsey.Engine
```

**NuGet Package:** [Wolfgang.Hawsey.Engine](https://www.nuget.org/packages/Wolfgang.Hawsey.Engine)

---

## 📄 License

This project is licensed under the **MIT License**. See the [LICENSE](LICENSE) file for details.

---

## 📚 Documentation

- **GitHub Repository:** [https://github.com/Chris-Wolfgang/Hawsey](https://github.com/Chris-Wolfgang/Hawsey)
- **API Documentation:** https://Chris-Wolfgang.github.io/Hawsey/
- **Formatting Guide:** [docs/README-FORMATTING.md](docs/README-FORMATTING.md)
- **Contributing Guide:** [CONTRIBUTING.md](CONTRIBUTING.md)
- **Code of Conduct:** [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md)
- **Security Policy:** [SECURITY.md](SECURITY.md)
- **Threat Model:** [docs/THREAT-MODEL.md](docs/THREAT-MODEL.md)
- **Architecture Decisions:** [docs/adr/](docs/adr/index.md)

---

## 🚀 Quick Start

```csharp
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;

var engine = new GameEngine();
var rules = HouseRules.Default;
var random = new Random();

// Start a game with the dealer in the South seat
var state = engine.StartGame(rules, PlayerPosition.South, random);

// state.Phase == GamePhase.Bidding
// state.Hands holds 12 cards for each of the four players
```

From there, `PlaceBid`, `SelectTrump`, `ExchangeHawseyCards` and `PlayCard` on `GameEngine` each take the current `GameState` and return the next one.

To play a whole game programmatically (for example AI against AI), implement `IPlayerStrategy` and pass it to `GameRunner.RunGame`:

```csharp
using Wolfgang.Hawsey.Engine.Strategy;

var runner = new GameRunner();
var final = runner.RunGame(myStrategy, HouseRules.Default, PlayerPosition.South, new Random());

// final.Phase == GamePhase.GameOver
```

One strategy instance makes the decisions for every seat; each method receives the `PlayerPosition` it is deciding for.

To drive a live game with one human seat and `SimpleAiStrategy` in the other three (what the Blazor app does), use `GameSession`: it tells the UI what it is `WaitingFor`, takes the human's moves (`PlaceHumanBid`, `PlayHumanCard`, ...) and raises `StateChanged`, `TrickCompleted`, `RoundCompleted` and `GameOver`. The [package readme](src/Wolfgang.Hawsey.Engine/README.md) has a worked example.

---

## ✨ Features

| Area | Types |
|------|-------|
| Pinochle deck | `Card`, `Rank`, `Suit`, `Deck` (create and shuffle), `CardRanking`, `CardComparer` |
| Bidding | `BidAction` (`PassBid`, `NumberBid`, `HawseyBid`), `BiddingResult`, `PlacedBid` |
| Trick play | `Trick`, `PlayedCard`, `FollowSuitValidator`, `TrickResult` |
| House rules | `HouseRules` (`MustBeat`, `MustTrump`, `MinimumBid`, `PointsToWin`), `TrumpMode` (`Suited` or `AceHigh`) |
| Players and teams | `PlayerPosition`, `Team` |
| Scoring | `RoundScore` |
| Game flow | `GameEngine`, `GameState`, `GamePhase` |
| Live game | `GameSession` (one human seat, AI for the other three), `WaitingFor`, `SimpleAiStrategy`, `TrickCompletedEventArgs`, `GameOverEventArgs` |
| Strategy hooks | `IPlayerStrategy`, `GameRunner` |

The engine does no I/O. On `net10.0` and `net11.0` it is marked trim- and Native AOT-compatible (`IsTrimmable`, `IsAotCompatible`); the engine's unit tests are also compiled and run as a native binary (`tests/Wolfgang.Hawsey.Engine.Tests.Aot`). .NET 10 is the lowest version on which Native AOT is supported.

---

## 🃏 Rules in the Engine

The rules are described for players in [How to Play](#-how-to-play) above. In code, `HouseRules` covers the variants the engine supports: must-beat, must-trump, the minimum bid and the points needed to win (`PointsToWin`, default 62). Must-beat is on by default (see [ADR 0008](docs/adr/0008-must-beat-by-default.md)), and both apps start from the default rules. In the browser game players can change them.

---

## 🧩 Project Layout

| Project | Purpose |
|---------|---------|
| `src/Wolfgang.Hawsey.Engine` | Game-logic library (cards, bidding, trick play, scoring, rules). The NuGet package. |
| `src/Wolfgang.Hawsey.UI.Blazor` | Blazor WebAssembly app, played at [chris-wolfgang.github.io/Hawsey/play](https://chris-wolfgang.github.io/Hawsey/play/). Its components are in `src/Wolfgang.Hawsey.UI.Shared`; the game logic is the engine's `GameSession` ([ADR 0007](docs/adr/0007-game-session-in-the-engine-and-testable-uis.md)). Not published as a package. |
| `src/Wolfgang.Hawsey.UI.Shared` | The Blazor app's Razor components and styles. |
| `tests/Wolfgang.Hawsey.Engine.Tests.Unit` | Engine unit tests, run on every target framework from `net462` to `net11.0`. |
| `tests/Wolfgang.Hawsey.UI.Shared.Tests.Unit` | bUnit tests for the Blazor app's game page, against a real `GameSession`. |
| `tests/Wolfgang.Hawsey.UI.Blazor.Tests.Unit` | bUnit tests for the Blazor WebAssembly host (`App` and its routing). |
| `tests/Wolfgang.Hawsey.Engine.Tests.Aot` | The engine unit tests again, linked and run as a Native AOT binary (`net10.0`). The FsCheck property tests are not included. |
| `tests/Wolfgang.Hawsey.Engine.Tests.Concurrency` | Coyote concurrency tests for the engine's `GameSession`. |
| `benchmarks/Wolfgang.Hawsey.Engine.Benchmarks` | BenchmarkDotNet benchmarks for the engine. |
| `examples/Wolfgang.Hawsey.Engine.SeededGames` | Plays 25 seeded games through the engine and prints one line per game; the cross-platform differential compares that output between platforms. |

The .NET MAUI app (Android, Windows, iOS and Mac Catalyst) is in development on the [`dev/maui`](https://github.com/Chris-Wolfgang/Hawsey/tree/dev/maui) branch and isn't part of `main` until it's ready. It uses the same engine.

The engine is UI-agnostic. Each `GameEngine` method takes the current `GameState` and returns a new one, which makes the engine easy to unit test and replay (see [ADR 0002](docs/adr/0002-ui-agnostic-engine-with-immutable-state.md)).

---

## 🎯 Supported Frameworks

`Wolfgang.Hawsey.Engine` targets:

- `netstandard2.0`
- `net10.0`
- `net11.0`

See the [NuGet package page](https://www.nuget.org/packages/Wolfgang.Hawsey.Engine/) for the authoritative per-TFM compatibility matrix.

### Test matrix

Every pull request runs the tests on five legs, each over the TFMs that runtime
supports there:

| Leg | Runner | TFMs |
|---|---|---|
| Linux x64 | `ubuntu-24.04` | net8.0 to net11.0 |
| Windows x64 | `windows-latest` | net8.0 to net11.0, .NET Framework 4.6.2 to 4.8.1 |
| macOS ARM64 | `macos-latest` | net8.0 to net11.0 |
| Linux ARM64 | `ubuntu-24.04-arm` | net8.0 to net11.0 |
| Windows ARM64 | `windows-11-arm` | net8.0 to net11.0 |

The .NET legs start at net8.0, the oldest runtime the test SDK (Microsoft.NET.Test.Sdk 18.x)
supports; the library's netstandard2.0 build is still what they exercise below net10.0.
.NET Framework runs on Windows x64 only. The Native AOT test run
(`aot-smoke.yaml`) publishes and runs on linux-x64 and linux-arm64, on pull requests to `main` and `develop`
and before a release is published.

---

## 🔍 Code Quality & Static Analysis

This project enforces **strict code quality standards** through **7 specialized analyzers**, ReSharper InspectCode on every PR, and custom async-first rules:

### Analyzers in Use

1. **Microsoft.CodeAnalysis.NetAnalyzers** - Built-in .NET analyzers for correctness and performance
2. **Roslynator.Analyzers** - Advanced refactoring and code quality rules
3. **AsyncFixer** - Async/await best practices and anti-pattern detection
4. **Microsoft.VisualStudio.Threading.Analyzers** - Thread safety and async patterns
5. **Microsoft.CodeAnalysis.BannedApiAnalyzers** - Prevents usage of banned synchronous APIs
6. **Meziantou.Analyzer** - Comprehensive code quality rules
7. **SonarAnalyzer.CSharp** - Industry-standard code analysis

### Async-First Enforcement

This repository uses **`BannedSymbols.txt`** to prohibit synchronous APIs and enforce async-first patterns:

**Blocked APIs Include:**
- ❌ `Task.Wait()`, `Task.Result` - Use `await` instead
- ❌ `Thread.Sleep()` - Use `await Task.Delay()` instead
- ❌ Synchronous file I/O (`File.ReadAllText`) - Use async versions
- ❌ Synchronous stream operations - Use `ReadAsync()`, `WriteAsync()`
- ❌ `Parallel.For/ForEach` - Use `Task.WhenAll()` or `Parallel.ForEachAsync()`
- ❌ Obsolete APIs (`WebClient`, `BinaryFormatter`)

---

## 🛠️ Building from Source

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) 11.0 (`global.json` pins `11.0.100` with `latestFeature` roll-forward)
- [PowerShell 7](https://github.com/PowerShell/PowerShell) (`pwsh`) for the scripts under `scripts/`

### Build Steps

```bash
# Clone the repository
git clone https://github.com/Chris-Wolfgang/Hawsey.git
cd Hawsey

# Restore dependencies
dotnet restore

# Build the solution
dotnet build --configuration Release

# Run tests
dotnet test --configuration Release

# Run code formatting
pwsh ./scripts/format.ps1

# Run the PR workflow's Windows stage locally (build, tests on every TFM, coverage gates, DevSkim, gitleaks)
pwsh ./scripts/build-pr.ps1
```

To build only the engine, without any workloads:

```bash
dotnet build src/Wolfgang.Hawsey.Engine --configuration Release
```

### Code Formatting

This project uses `.editorconfig` and `dotnet format`:

```bash
# Format code
dotnet format

# Verify formatting without changing files
dotnet format --verify-no-changes
```

See [docs/README-FORMATTING.md](docs/README-FORMATTING.md) for detailed formatting guidelines.

### Documentation

API documentation is generated with [DocFX](https://dotnet.github.io/docfx/) from `docfx_project/`. The release workflow builds it and deploys it to GitHub Pages: each release lands under `versions/<tag>/` (plus `versions/latest/`), with a version picker on every page. See [docs/DOCFX-VERSION-PICKER.md](docs/DOCFX-VERSION-PICKER.md).

---

## 🔐 Verify a Release

Every package published from this repository carries a [SLSA build-provenance attestation](https://docs.github.com/en/actions/security-for-github-actions/using-artifact-attestations/using-artifact-attestations-to-establish-provenance-for-builds): a signed statement, recorded on GitHub, that the exact `.nupkg` bytes were produced by this repository's release workflow at a given commit. Verify a downloaded package with the GitHub CLI:

```bash
gh attestation verify Wolfgang.Hawsey.Engine.X.Y.Z.nupkg \
  --repo Chris-Wolfgang/Hawsey \
  --signer-workflow Chris-Wolfgang/Hawsey/.github/workflows/release.yaml
```

`--repo` restricts the lookup to this repository's attestations and `--signer-workflow` requires that the signing workflow was this repository's `release.yaml`; with both, the command fails if the package was built anywhere else or was modified after the build. A CycloneDX SBOM (`*.bom.json`) listing the package's full dependency closure is attached to each GitHub Release alongside the package.

Each release also attaches `Wolfgang.Hawsey.Engine.<version>.reproducible-build-manifest.json`, which lists the expected SHA-256 of every assembly in the package. You can rebuild from the tagged commit, with the same SDK and OS, and confirm the published DLLs are byte-identical. The procedure, and how to report a match or mismatch as an independent verifier, is in [docs/REPRODUCIBLE-BUILD.md](docs/REPRODUCIBLE-BUILD.md).

---

## 🔄 Keeping Up With the Template

This repository was generated from [Chris-Wolfgang/repo-template](https://github.com/Chris-Wolfgang/repo-template); `.template-version` records the template commit it was set up from. To pull later template fixes (workflows, analyzer rules, tool pins):

```powershell
pwsh ./scripts/upgrade.ps1          # dry run: safe / review / in-sync / removed per file
pwsh ./scripts/upgrade.ps1 -Apply   # take the safe files, sidecar the rest; re-stamps once nothing is left unmerged
```

Files never touched here come across as-is; files customised here get a `<file>.template` sidecar to merge by hand. While any sidecar or merge conflict is left, `-Apply` holds `.template-version` back and says so: merge the file, delete the sidecar and run `-Apply` again to move the stamp (or use `-Apply -Merge` to three-way merge them). Workflow and `Directory.Build.props` changes must travel in a configuration-only PR (the Protected Files guard passes it on review); mixed with code they fail the guard.

---

## 🤝 Contributing

Contributions are welcome, especially:

- **House-rule variants.** New variants belong in `HouseRules` (see [ADR 0004](docs/adr/0004-house-rules-as-an-options-object.md)).
- **AI strategies.** Implement `IPlayerStrategy`.
- **UI work** on the Blazor app, or on the MAUI app on the `dev/maui` branch.

Please see [CONTRIBUTING.md](CONTRIBUTING.md) for:
- Code quality standards
- Build and test instructions
- Pull request guidelines
- Analyzer configuration details
