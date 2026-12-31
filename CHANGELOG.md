# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

### Changed

### Deprecated

### Removed

### Fixed

### Security

## [0.3.0] - 2026-12-29

### Breaking changes

- `HouseRules.MustBeat` is now `true` by default, so a player who follows suit must beat the winning card if they can. Pass `new HouseRules { MustBeat = false }` to keep the old rule. (#1297)

### Added

- The browser game now plays must-beat: when you follow suit you have to beat the winning card if you can, even your partner's. The computer players follow the same rule. (#1297)
- The browser game has a House rules dialog for must-beat, must-trump, the minimum bid and the points to win, and remembers the choices in the browser. (#1309)

### Fixed

- The browser game uses ASP.NET Core 10.0.16, which fixes the denial-of-service advisory CVE-2026-136568 (GHSA-rqwp-67g9-2w53). (#1181)
- In the browser game, a card dragged to the right now takes the place of the card it is dropped on, so it can reach the end of your hand and swap with its neighbour. (#1249)
- In the browser game, a card you can play rises again when you point at it, and one you cannot play stays still. (#1250)
- The browser game fits a phone screen, upright or on its side: your whole hand, the current trick and every button stay visible and can be tapped. (#1257)
- In the browser game, the status line now says what the other players are doing while they bid, choose trump and play, instead of keeping your last prompt. (#1252)

### Documentation

- `GameRunner.RunGame` documents that it has no round limit, so a strategy that keeps overbidding can stop it from ever returning, and how to limit one. (#1201)

### Internal

- The Coyote concurrency tests seed every deal from the trace they report, so a failure can be replayed. (#1268)

## [0.2.0] - 2026-12-07

### Breaking changes

- `GameSession` and `SimpleAiStrategy` are now sealed, so code that derives from either must wrap it instead; to customise the AI, implement `IPlayerStrategy`. (#1063)
- `GameState.MaximumBid` is 11, not 12, and `GameEngine.PlaceBid` refuses a number bid of 12: bidding all twelve tricks is the Hawsey bid. Code compiled against 0.1.0 keeps the old value of the constant until it is rebuilt. (#1092)

### Added

- Add `GameState.HawseyExchangeCardCount`, the number of cards the Hawsey bidder discards and takes from their partner. (#1137)
- The engine package now ships a `net11.0` build, and its unit tests run on .NET 11. (#1121)
- `BidAction.NumberBid` has value equality (two bids of the same amount are equal), so `PlacedBid` records compare by value. (#1005)
- `Trick.CurrentWinningPlay` returns the play winning the trick so far (player and card), so a strategy or UI no longer re-derives it; `Trick.GetResult` now gives the `TrickResult` its own copy of the plays. (#1005)

### Fixed

- The Blazor game can be played by keyboard and screen reader: hand cards take focus and play on Enter or Space, the pickers are labelled dialogs that take focus, turn prompts are announced, and cards are read by name. (#1136)
- The `netstandard2.0` package no longer declares dependencies on `System.Memory` and `Microsoft.Bcl.HashCode`, which the engine never used. (#1135)
- The `GameState` and `TrickResult` constructors and `GameSession.PlaceHumanBid` now throw `ArgumentNullException` for a `null` argument instead of failing later or only on the human's turn. (#1137)
- In the Blazor app's Hawsey exchange, a player can discard both copies of a card. (#1069)
- `GameSession.PerformHawseyExchange` now returns `false`, and changes nothing, when either array is not two cards the right player holds, instead of throwing `InvalidOperationException`; the Hawsey score and the tricks in a round are public as `GameState.HawseyBidAmount` and `GameState.TricksPerRound`. (#1004)
- The Blazor UI offers every number bid the engine accepts, up to 11, reads the minimum bid and the Hawsey score from the engine, and no longer blocks pinch-zoom. (#1004)

### Documentation

- The NuGet package has its own readme: what the engine does, how to play a game through `GameSession`, `GameEngine` and `GameRunner`, and a short summary of the rules. It also links to the project site and carries search tags. (#936)
- The package readme lists `net11.0` among the target frameworks and as trimmable and Native AOT-compatible. (#1134)
- The engine's XML docs now list every exception its public methods throw (a null `state` on each `GameEngine` transition, the wrong phase for `SelectTrump`, an out-of-range `Trick` size, an undefined `Suit` in `GameSession.SelectTrump`), describe each `GameState` constructor parameter, and say what each `GameSession` advance method returns. (#1003)
- The engine's assemblies and symbols now rebuild to identical bytes on Linux, macOS and Windows: `docs/REPRODUCIBLE-BUILD.md` drops the "rebuild on Windows" requirement for releases built from this change on, and says to install the manifest's exact SDK privately, because the PDB records the runtime the compiler ran on. (#997)

### Internal

- `SimpleAiStrategy` no longer rebuilds and scans the deck with LINQ to count trumps each time it weighs a lead, and the benchmarks measure a whole game played by `SimpleAiStrategy`. (#1005)
- `SimpleAiStrategy` counts the trumps already played without a filtering `if` in its loop (InspectCode S3267), keeping the lead analysis allocation-free. (#1162)
- Bump the Blazor UI to ASP.NET Core 10.0.14 (`Microsoft.AspNetCore.Components.WebAssembly`, `.DevServer`, `Microsoft.AspNetCore.Components.Web`) and the property tests to FsCheck.Xunit 3.6.0. (#1028)
- The Blazor WebAssembly host has its own tests: its router and the services it registers. (#1124)
- The Blazor app's game page has bUnit tests. (#1068)
- The engine and its unit tests no longer use implicit usings; every file names the `System.*` namespaces it needs, so all target frameworks compile the same source. (#1137)
- `GameSession` checks that a hand holds every card of a meld with `All` instead of a filtering loop (InspectCode S3267). (#1164)
- The AI's copy-count loop marks its last equivalent Stryker mutant, so the weekly mutation report lists no survivors; no behaviour change. (#875)
- The engine marks its equivalent mutants for Stryker, so the mutation report lists only mutants a test could kill; no behaviour change. (#875)

## [0.1.0] - 2026-09-30

### Added

- A Blazor WebAssembly UI (`Wolfgang.Hawsey.UI.Blazor`, with its components in `Wolfgang.Hawsey.UI.Shared`) running on the engine's `GameSession`, so the game logic, AI and scoring are all the engine's. During bidding it shows who holds the high bid ("Current high bid: 8 by East (opponents)"), not just the amount. (#883)
- The AI players now bid on hand strength (trump length, jacks, and aces outside trump), outbid only when they can beat the high bid, bid just the minimum as the stuck dealer, name the best-scoring trump suit, lead cards nothing left can beat, and don't overtake a winning partner. This is the AI from the Blazor UI, now in the engine so every UI plays the same way. It also counts the two left bowers as trump when judging a sure winner. (#879)
- The engine now declares `IsAotCompatible` and `IsTrimmable` on net8.0+, and CI publishes and runs a Native AOT consumer so trimmed apps are verified to play complete games. (#828)
- `GameState.HighBid` and `GameState.HighBidder` report the bidding so far (the bid to beat, and who holds it). A UI can show "current high bid: 8 by West", and a strategy can make a legal bid. (#878)
- The engine now includes `GameSession`, a live game between one human (South) and three AI seats, with paced AI moves, protection against stale or out-of-turn moves, and events for state changes, tricks, rounds and game over; and `SimpleAiStrategy`, the AI player it uses. Every Hawsey UI uses these instead of its own copy. (#859)
- New `GameState.Winner`: the team that won once the game is over, or `null` while it continues. When both teams reach `PointsToWin` in the same round, the team that held the bid wins. (#873)
- Engine types are grouped into per-area namespaces: `Wolfgang.Hawsey.Engine.Cards`, `.Bidding`, `.Game`, `.Players`, `.Rules`, `.Scoring`, `.Strategy` and `.TrickPlay`. (#824)
- `GameSession.AdvanceAsync()` plays the AI seats until the game waits for the human or for the next round, and returns what it is waiting for (`WaitingFor`). The Blazor UI drives the game with it instead of its own copy of the loop, and the human's forced last card of a round is played automatically. (#923)
- `GameSession.Bids` lists the bids made so far this round (`PlacedBid`: who bid and what), so a UI can show each seat's bid. `GameSession.PerformHumanHawseyExchange(discard)` makes the human's Hawsey exchange from the two cards the human discards, with the partner giving their two best for the trump named. (#882)
- `GameEngine.PlaceBid(state, player, action)` reads the bidding so far from the `GameState` (`HighBid`, `HighBidder`, `NextToAct`), so bidding needs no separate object to track, and replaying from any earlier state works. (#894)
- The engine tells a UI what to show at the end of a trick and a round: `GameState.TableCards` and `GameState.TableWinningCard` (the trick on the table, including the one just won until the next lead) and `GameState.RoundScore` (the round just scored), with `RoundScore.DeltaFor(team)` and `RoundScore.TricksFor(team)`. The Blazor UI uses them instead of its own copies of the rules. (#912)

### Fixed

- The Blazor app no longer requests two files that don't exist: it has a favicon, and it no longer links a scoped-CSS bundle the app never generates. (#911)
- `FollowSuitValidator.GetLegalPlays` (and so `GameState.GetLegalPlays`) always returns a new list. When every card was legal it used to return the hand itself, the game state's own list, which a caller could cast back to `List<Card>` and change. (#884)
- `GameEngine.PlayCard` no longer adds the card to the trick held by the state passed in. The input state is left unchanged, as `GameState` documents, so replaying from an earlier state works. (#873)
- The engine rejects values that could never work where they come in: a number bid above `GameState.MaximumBid` (12), a `HouseRules.MinimumBid` outside 1-12, a `HouseRules.PointsToWin` below 1, and an undefined `Suit` passed to `GameEngine.SelectTrump`. (#886)

### Internal

- The Blazor UI follows the repository's naming rules and uses `Router.NotFoundPage` (a `NotFound` page component) instead of the obsolete `NotFound` render fragment. (#907)
- The netstandard2.0 build of the engine is now reproducible: PolySharp generates only the IsExternalInit polyfill the engine uses, instead of every polyfill in a run-dependent order. (#840)
- Tidied engine doc references and casts, and removed dead bidding state; no behaviour change. (#825)
- The engine has one scoring path: `RoundScore` scores each round and `GameState.Winner` names the winner. Unused types, including a second scoring path that disagreed on who wins a tie, were removed before the first release. (#891)
- `GameSession.PlayHumanCard` works out the legal plays once, inside the engine, instead of checking legality itself and then having the engine check again. (#893)
- The engine's version attributes are audited and pinned by tests: FileVersion and InformationalVersion follow `<Version>`, and AssemblyVersion stays at 1.0.0.0 as ADR 0006 records. (#852)
- The .NET MAUI app (Android, Windows, iOS, Mac Catalyst) is not part of this release: it continues on the `dev/maui` branch until it is ready. This release ships the engine and the Blazor web app. (#931)

[Unreleased]: https://github.com/Chris-Wolfgang/Hawsey/compare/v0.3.0...HEAD
[0.3.0]: https://github.com/Chris-Wolfgang/Hawsey/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/Chris-Wolfgang/Hawsey/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/Chris-Wolfgang/Hawsey/releases/tag/v0.1.0
