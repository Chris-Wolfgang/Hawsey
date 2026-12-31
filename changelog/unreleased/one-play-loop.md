type: fix

Playing a card while a won trick is still showing no longer leaves two AI loops running, which made the other players' cards land at uneven intervals; only the newest `GameSession.AdvanceAsync` call drives the game, so one that a New Game overtook can no longer move in the new game.
