# Architecture Decision Records

This folder records the non-obvious design decisions behind Hawsey: the *why*
that the code and type signatures can't show. See
[ADR-0000](0000-record-architecture-decisions.md) for the practice, and
[`TEMPLATE.md`](TEMPLATE.md) to add a new one. The next number is the one after the
highest in the table below; numbers are never reused.

Once an ADR is **Accepted**, its content doesn't change. To reverse a decision,
write a *new* ADR. The only edit allowed on the old one is its **Status** line
(`Superseded by …`), and it stays in place.

| # | Title | Status |
|---|-------|--------|
| [0000](0000-record-architecture-decisions.md) | Record architecture decisions | Accepted |
| [0001](0001-record-architecture-decisions.md) | Record architecture decisions | Superseded by [0000](0000-record-architecture-decisions.md) |
| [0002](0002-ui-agnostic-engine-with-immutable-state.md) | A UI-agnostic engine that returns a new GameState per move | Accepted |
| [0003](0003-bowers-as-effective-suit-and-rank.md) | Model bowers as an effective suit and rank | Accepted |
| [0004](0004-house-rules-as-an-options-object.md) | House rules are an options object, not forks of the engine | Accepted |
| [0005](0005-namespaces-follow-folders.md) | Engine namespaces follow the folder layout | Accepted |
| [0006](0006-pin-assemblyversion.md) | Pin the engine's `<AssemblyVersion>` at `1.0.0.0` | Accepted |
| [0007](0007-game-session-in-the-engine-and-testable-uis.md) | The game session and AI live in the engine; each UI is unit-tested on a plain `net10.0` target | Accepted |
| [0008](0008-must-beat-by-default.md) | MustBeat is on by default | Accepted |
