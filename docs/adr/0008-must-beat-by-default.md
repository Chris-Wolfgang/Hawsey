# ADR 0008 — MustBeat is on by default

- **Status:** Accepted
- **Date:** 2026-12-28
- **Deciders:** Chris Wolfgang

## Context

ADR 0004 made the engine's defaults the most permissive ones, with `MustBeat = false`,
and left each front end to choose its table's rules. It said the Blazor UI started games
with `MustBeat = true`, but neither app did: both played `HouseRules.Default`, which is
not how the table this project is built for plays (#1190).

ADR 0004 also calls the defaults a compatibility promise: changing one is a breaking
change that needs its own ADR. This is that ADR.

## Decision

`HouseRules.MustBeat` defaults to `true`. The Blazor and MAUI apps start games with the
default rules, so they play the same game without each having to set the rule. The other
defaults don't change.

## Alternatives considered

- **Each app passes `MustBeat = true`** — the engine's default stays as it was, but every
  front end has to remember the rule. That is how both apps came to play the wrong one.

## Consequences

- Both apps, and any new one, follow the table's rules unless they choose otherwise.
- It is a breaking change for users of the engine package: code that relies on the default
  now gets fewer legal cards when following suit. To keep the old rule, pass
  `new HouseRules { MustBeat = false }`.
- The same seed and strategy can play out differently than before under the default rules.
