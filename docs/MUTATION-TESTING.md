# Mutation testing

The engine's test suite is mutation-tested with [Stryker.NET](https://stryker-mutator.io/docs/stryker-net/introduction/).
The configuration lives in `tests/Wolfgang.Hawsey.Engine.Tests.Unit/stryker-config.json`,
and `.github/workflows/stryker.yaml` runs it on PRs that touch code and weekly. The run
fails below `thresholds.break`. That floor is ratcheted up as the score rises, and is
never lowered.

```bash
cd tests/Wolfgang.Hawsey.Engine.Tests.Unit
dotnet tool restore && dotnet stryker
```

## Score history

| Date | Score | Break | Change |
|---|---:|---:|---|
| 2026-09-22 | 82.30% | 75 | Gate introduced (#71) |
| 2026-09-25 | 92.42% | 88 | Survivors triaged and killed (#36) |
| 2026-09-27 | 90.06% | 88 | `GameSession` and `SimpleAiStrategy` moved into the engine; their behaviour tests added (#859) |
| 2026-09-27 | 90.43% | 88 | The Blazor UI's AI becomes the engine's (#879); bidding progress on `GameState` (#878); session bids and the human Hawsey exchange (#882) |
| 2026-09-28 | 91.54% | 88 | After #884–#897 and #907 (stateless bidding, unused types removed, the #897 killing tests); four more gaps killed (#875) |
| 2026-10-18 | 91.76% | 88 | Weekly run on `main` (ecf84fa); one more gap killed, one new equivalent (#875) |
| 2026-11-05 | 91.78% | 88 | Run on `main` (7a35852); one more gap killed (#875) |
| 2026-11-06 | 91.94% | 90 | The floor rises, after scores of 91.5% or better since 2026-09-28 |
| 2026-12-28 | 98.70% to 99.39% | 96 | The floor rises: the range is over seven runs on 2026-12-27 and 2026-12-28, after the equivalent mutants were marked (#1207) |

## Triage of the surviving mutants (2026-09-25)

A surviving mutant is a code change that no test notices. Each was either killed with
a test or classified as below. The #36 pass added tests for round scoring (an FsCheck
property that replays real rounds), the points-to-win boundary, Hawsey-round state,
dealing, card legality ties, must-trump, and the phase and turn guards.

The remaining survivors are **accepted**. Re-triage any new one that appears.

### Equivalent mutants (the mutated program behaves identically)

| Location | Mutation | Why it is equivalent |
|---|---|---|
| `Deck.Shuffle`: `i > 0` → `i >= 0` | One extra loop iteration | At `i = 0`, `random.Next(1)` is always 0, so the card is swapped with itself. |
| `FollowSuitValidator.GetLegalPlays`: remove the empty-hand early return | Falls through | Every later branch returns the same empty hand. |
| `Trick.GetCurrentWinner`: `> 0` → `>= 0` | A later tying card replaces the winner | Only the two identical copies of a card tie in a pinochle deck, and the method returns the `Card` *value*, which is the same either way. `GetResult`, which returns the *player*, is covered and kills its version of this mutant. |
| `GameEngine.StartGame` / `StartNextRound`: remove the `random` null guard | Guard skipped | `Deck.Shuffle` throws the same `ArgumentNullException` for the same parameter name on the next line. The guard is kept for a clear stack trace. |
| `GameRunner.RunGame`: remove the `rules` / `random` null guards | Guard skipped | `GameEngine.StartGame` throws the same exception for the same parameter, before any other work. |

### Exception-message string mutations (20)

Stryker replaces a message such as `"Bidding is already complete."` with `""`. Tests
assert the exception **type** and, where it matters, the **parameter name**, not the
message text. The wording isn't part of the engine's contract, and pinning it would
make every rewording a test change. These are accepted by policy.

## `GameSession` and `SimpleAiStrategy` (2026-09-27)

Moving the session and the AI into the engine (#859, ADR 0007) added their mutants to
the run. It dropped the score to 80.85%, because their tests only checked that the AI's
moves were legal. The behaviour tests (`SimpleAiStrategyBehaviourTests`,
`GameSessionEventTests`, and the paced checks in `GameSessionNewGameDuringPauseTests`)
brought it back to 90.06%. The remaining survivors in these two files are accepted:

| Mutation | Why it survives |
|---|---|
| `ConfigureAwait(false)` becomes `true` | Equivalent: the engine and its tests run without a synchronization context. |
| `_generation++` becomes `--` | Equivalent: any change to the counter invalidates a stale AI loop. |
| `_loop++` becomes `--` | Equivalent: any change to the counter invalidates an older `AdvanceAsync` call. |
| `\|\|` and `&&` variants of the "the game moved on during the pause" guards | Equivalent for the unit tests, which are what Stryker runs: a New Game's state is in the Bidding phase, so each guard's first two terms disagree only when the new game reaches the old loop's phase and seat before the old loop wakes, and with the app's AI the pause is too short for that. The Coyote tests set that up (a new game waiting for the same seat to name trump, make the Hawsey exchange or play a card) and fail when the guard's first term is removed. Since #1331 that term is `!IsCurrent(loop)`, which is also true when a newer `AdvanceAsync` call took over in the same game; there the newer call makes the same move, so the unit tests see no difference either. |
| `CompletedTricks.Count > 0` becomes `>= 0` | Equivalent: after any play, either the current trick holds a card or a trick has just completed. |
| `>` becomes `>=` and `<` becomes `<=` in the AI's rank comparisons | Equivalent: the only equal ranks are the two copies of one card. |
| The game-over winner expression | Replaced by the engine's own `GameState.Winner` (#862). |

## The engine AI from the Blazor UI (2026-09-27)

Run on `main` at 699e064, after #878, #879, #880, #882 and #883: **90.43%**, with 579 killed,
59 survived, 4 without coverage and 16 timeouts. #879's four behaviour tests had
already been added. Most survivors fall into the categories above: exception-message
strings, the `GameSession` pause guards, generation and `ConfigureAwait` variants, the
removed null guards in `GameEngine` and `GameRunner`, and the `Trick.GetCurrentWinner`
tie. The rest were **genuine gaps**, killed by the tests in #897. A scoped run over
`SimpleAiStrategy.cs` and `GameState.cs` took those two files from 21 survivors to 10:

| Location | Mutation | Killing test (#897) |
|---|---|---|
| `GameState.Winner`: `EastWestScore >= Rules.PointsToWin` | `>=` becomes `>` | East/West finishing exactly on the target |
| `GameState.Winner`: the "not game over" early return | Block removed | A not-yet-over state past the target |
| `SimpleAiStrategy` sure-winner check: trumps still out | Arithmetic and equality mutations | Every other trump gone, so a side queen is a sure winner |
| `SimpleAiStrategy` sure-winner check: higher copies still out, and the lead choice | `< 0`, `!= target`, `&&` becomes `\|\|` | A lower sure winner over a higher card that can be beaten |
| `SimpleAiStrategy.WinningPlay`: `>` | `>=`: a tying copy takes the trick | An opponent ties the partner's card |

The 10 that remain are equivalent, and accepted:

| Location | Mutation | Why it is equivalent |
|---|---|---|
| `GameState.Winner`: the final `eastWestReached ? EastWest : null` | Always `EastWest` | At game over one team has always reached the target. |
| `SimpleAiStrategy`: the rank comparisons that pick the highest, lowest or cheapest winning card | `>` / `<` become `>=` / `<=` | The only equal ranks are the two copies of one card. |
| `SimpleAiStrategy.DecidePlay`: the one-legal-card shortcut | Block removed | The rest of the method picks that card anyway. |
| `SimpleAiStrategy` trump choice: `bestScore` starts at -1 | Becomes +1 | A dealt 12-card hand always has a suit that scores above 1. |
| `SimpleAiStrategy.CountInHand` (the count, and its use in the sure-winner check) | `count--`, the increment removed, the loop bound `<` becoming `>`, `+ CountInHand` | The count only decides a card when the AI holds the other copy of a higher card, and that card is then itself a sure winner that outranks it and gets led instead. |

## After the 2026-09-27 PRs merged (2026-09-28)

Run on `main` at 1c6d643: **91.54%**, with 557 killed, 6 timeouts, 49 survived and 3 without
coverage. The survivors are in the accepted categories above, except four genuine gaps,
now killed:

| Location | Mutation | Killing test |
|---|---|---|
| `GameEngine.PlaceBid`: a Hawsey bid's `isStuck: false` | `true` | The Hawsey-bid test asserts `IsStuck` is false |
| `GameSession.PerformHumanHawseyExchange`: `StateChanged` | Statement removed | The exchange test counts one state change |
| `GameSession.StartNextRound`: `_bids.Clear()` | Statement removed | The next deal's `Bids` is empty |
| `TrickCompletedEventArgs`: `Winner = winner` | Block removed | The winners of a whole round are checked; only checking the first trick missed it, because that trick's winner was North, the enum's default |

A scoped run over `GameEngine.cs`, `GameSession.cs` and `TrickCompletedEventArgs.cs` confirms
all four killed. The `random` null guards in `StartGame` and `StartNextRound` remain, and are
equivalent as listed above.

## Weekly run on `main` (2026-10-18)

Run 39102848455 on ecf84fa: **91.76%**, with 580 killed, 10 timeouts, 51 survived and 2
without coverage. 49 of the survivors are in the accepted categories above. The other two:

| Location | Mutation | Outcome |
|---|---|---|
| `GameSession.PlayHumanCard`: `GameOver?.Invoke` | Statement removed | Killed: a game that ends on the **human's** card (seed 3) must announce game over exactly once, from `PlayHumanCard`. The game-over tests only ended games on an AI card, which raises it from `AdvanceAiPlaysAsync`. |
| `GameState.TableWinningCard`: `First` | `FirstOrDefault` | Equivalent: a completed trick always holds one card from its winner, so the lookup always finds it. |

The killing test was checked by applying the mutant by hand: only that test fails.

## Run on `main` (2026-11-05)

Run 42084306341 on 7a35852: **91.78%**, with 46 survivors. 18 are exception-message strings and 27 are in the accepted categories above. The other one:

| Location | Mutation | Outcome |
|---|---|---|
| `Deck.Shuffle`: the `cards` null guard | Statement removed | Killed: without the guard, `ToArray` still throws `ArgumentNullException`, but for its own `source` parameter. The test only checked the exception type, and now also checks that the parameter is `cards`. |

The killing test was checked by applying the mutant by hand: only that test fails.

## Weekly run on `main` (2026-11-08)

Run 42480350616 on efa657e: **91.94%** against the floor of 90. The report holds 48 surviving mutants on 45 lines, and every one falls into a category accepted above. No new gap.

| Category | Survivors |
|---|---:|
| Exception-message strings | 18 |
| `ConfigureAwait(false)` becomes `true` (including the four `AdvanceAsync` phase calls and the three AI pauses) | 7 |
| `\|\|` and `&&` variants of the `GameSession` pause guards | 6 |
| Removed `random` / `rules` null guards in `GameEngine` and `GameRunner` | 4 |
| The AI's rank comparisons, `>` becomes `>=` / `<` becomes `<=` | 4 |
| `SimpleAiStrategy.CountInHand` | 3 |
| `_generation++` becomes `--`; `CompletedTricks.Count >= 0`; `GameState.Winner`'s final ternary; the one-legal-card shortcut; `bestScore` starting at +1; the `FollowSuitValidator` empty-hand return | 1 each |

Each survivor was classified by mutator and source line from the run's `mutation-report.json`.

## Survivors killed or marked in source (2026-12-04)

The Stryker run on `main` of 2026-11-29 (run 46231840174) listed 50 survivors in #875. They are now
all either killed or marked in the source, so a new survivor stands out:

- **Killed (19):** the 18 exception-message string mutants, by `ExceptionMessageAssert`, which checks
  that each message is the engine's own without pinning its wording (the Hawsey-exchange tests also
  check the message names the hand missing the card); and `GameEngine.DeterminePostRoundPhase`'s
  `nsScore >= pointsToWin`, by a round replayed with the target set to exactly North/South's score.
- **Marked (31):** every equivalent mutant classified above carries a
  `// Stryker disable once <Mutator> : <reason>` comment on its statement and is reported as
  Ignored with that reason. Where a statement also held a killed mutant of the same mutator, the
  equivalent comparison moved into its own local first.

A local run on net10.0 after both changes: **99.38%**, 632 killed, 5 timeouts, 0 survived,
4 without coverage (the unreachable `default:` throws in `GameEngine.PlaceBid` and
`GameRunner.AdvanceState`, and the winner-card scan in `GameState.TableWinningCard`).

## Weekly run on `main` (2026-12-06)

Run 47616091108 on 34f7f07: **99.24%**, with one survivor: `SimpleAiStrategy.CountInHand`'s loop bound
`i < hand.Count` becoming `i > hand.Count`. The loop then never runs and the count stays 0, which is the
accepted removed-increment case above, so the `for` statement now carries a
`// Stryker disable once Equality` comment too.
