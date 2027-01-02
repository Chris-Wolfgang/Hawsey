type: fix

`GameSession.RoundCompleted` and `GameSession.GameOver` are now raised after the pause that shows the last trick when your card ends the round or the game, as they already were when another player's card did. `PlayHumanCard` no longer raises them: the next `AdvanceAsync` or `AdvanceAiPlaysAsync` call does, after the pause. A caller that calls `StartNextRound` first gets `RoundCompleted` from that call.
