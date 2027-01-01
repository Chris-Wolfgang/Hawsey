# Threat model — Wolfgang.Hawsey.Engine

- **Last reviewed:** 2026-09-23
- **Next review due:** 2027-09-23, or at the next major release, whichever comes first
- **Scope:** the `Wolfgang.Hawsey.Engine` NuGet package (public API and runtime
  behaviour) and the pipeline that builds and publishes it. The UI projects are
  local apps and are covered only where they feed the engine.

## System summary

The engine is a pure, in-process .NET library. It does **no** I/O, networking,
persistence, dynamic code generation or deserialization, and it is
declared trim- and AOT-compatible (`IsAotCompatible` / `IsTrimmable` in the engine's
`.csproj`, exercised by the unit tests run as a Native AOT binary, `tests/Wolfgang.Hawsey.Engine.Tests.Aot`, in `aot-smoke.yaml`, #79). Callers drive it by
passing a `GameState` and a move. Randomness comes only from a
`System.Random` the caller supplies. Decisions come from the caller's own code,
either directly or through `IPlayerStrategy` (`GameRunner`).

**Trust boundary:** everything inside the host process is trusted. The engine
defends against *incorrect* moves (wrong turn, illegal card, bid below the
minimum). It does not defend against a malicious host, which already has full
control of the process.

## Assets

| Asset | Why it matters |
|---|---|
| Correct game rules | Every UI and AI relies on the engine to decide legality and scoring |
| Integrity of the published package | Consumers run the engine's code in their process |
| Release credentials | The NuGet publish identity (OIDC trusted publishing, #114) and repository write access |

## STRIDE analysis

| # | Category | Threat | Mitigation | Status |
|---|---|---|---|---|
| S1 | Spoofing | A caller acts for a player out of turn | `GameEngine` checks `NextToAct` (which also carries the bidding order) and throws `InvalidOperationException` | Mitigated |
| S2 | Spoofing | A look-alike or typosquatted package | **Partial.** A signed SLSA build-provenance attestation (`release.yaml`) proves a given `.nupkg` was built by this repository's release workflow, *if the consumer checks it* (docs/REPRODUCIBLE-BUILD.md, #91). It doesn't stop a typosquat from being published or installed, and there's no author signature | **Open:** needs NuGet author signing (#120, blocked on a certificate). Until then consumers must check the package ID and owner on nuget.org |
| T1 | Tampering | A caller edits `GameState.Hands` / `CompletedTricks` (exposed as mutable collections) to cheat | Documented as read-only on `GameState`; see ADR 0002 | **Accepted:** the host is trusted and controls the process anyway |
| T2 | Tampering | A compromised dependency or CI action injects code into the build | Actions pinned by commit SHA; Dependabot; license audit; Semgrep and CodeQL; gitleaks; protected-files guard on CI configuration | Mitigated |
| T3 | Tampering | A rebuilt package differs from the reviewed source | Deterministic CI builds (`ContinuousIntegrationBuild`) plus a reproducibility check (`reproducible-build.yaml`, #82); provenance attestation | Mitigated |
| R1 | Repudiation | A player disputes a move | Out of scope for a local library. A networked host must keep its own signed move log | **Accepted** |
| I1 | Information disclosure | Any strategy or UI can read **all four hands** from `GameState` (an AI could peek) | None in the engine, by design. The engine is a referee, not a hidden-information server | **Accepted** for local play; a networked host must project per-seat views before sending state |
| D1 | Denial of service | A strategy that keeps returning illegal moves stalls a game | Illegal moves throw immediately; `GameRunner` has no retry loop | Mitigated |
| D2 | Denial of service | Oversized inputs | Normal play only ever deals 48 cards. The public API doesn't validate collection sizes, though: a host can pass `Deck.Shuffle` any `IReadOnlyList<Card>` or construct a `GameState` with arbitrarily large hands or trick lists. There's no parsing of external data | **Accepted:** under the trusted-host boundary, the host only affects its own process |
| D3 | Denial of service | A strategy that makes only legal moves but keeps overbidding stops either team reaching `PointsToWin`, so `GameRunner.RunGame` never returns | Documented on `RunGame` and in the package readme. A host can end the game by throwing from the strategy | **Accepted:** the strategy is the host's own code |
| E1 | Elevation of privilege | Code execution through the engine | By code review: the engine has no deserialization, `Process`, file access or dynamic code, and its only reflection is `GetType().Name` in a `GameEngine.PlaceBid` error message. The trim/AOT analyzers flag *trim-unsafe* reflection and dynamic code, but no automated control bans the other categories | Not applicable today; re-check at each review |
| E2 | Elevation / fairness | Shuffles are predictable if the `Random` seed is known | Seeding is the caller's choice: `System.Random` is fine for casual play (S2245 note in `GameSession`) | **Accepted:** anything with stakes must pass a `Random` backed by a cryptographic RNG |

## Accepted risks

T1, R1, I1, D2, D3 and E2 are accepted because the engine's contract is a *trusted,
in-process rules referee*. Each one becomes a live risk only if Hawsey is hosted
for untrusted remote players. That change must revisit this model first. Any
threat found in a review that is neither mitigated nor accepted here is filed as
an issue with the `kind:threat-mitigation` label and stays open until it is.

## Review

Review this model yearly (the **Next review due** date above) and before every
major release. Update the dates, re-check each row against the code, and record
new threats as rows or as `kind:threat-mitigation` issues.
