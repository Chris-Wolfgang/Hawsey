type: fix

The public `GameState` constructor now throws `ArgumentOutOfRangeException` for a `dealer`, `nextToAct`, `hawseyBidder`, `highBidder`, `phase`, `trumpSuit` or `trumpMode` that is not a defined value of its enum, instead of building a state whose auction never ends in `GameEngine.PlaceBid`; this is a behaviour change for callers that passed undefined values.
