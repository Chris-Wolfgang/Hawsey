type: docs

Document that `GameSession`'s per-phase advance methods (`AdvanceAiBiddingAsync`, `HandleTrumpSelectionAsync`, `HandleHawseyExchangeAsync`, `AdvanceAiPlaysAsync`) also return `false` when a newer `AdvanceAsync` call took over.
