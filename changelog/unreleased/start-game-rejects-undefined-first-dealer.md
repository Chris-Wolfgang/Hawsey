type: fix

`GameEngine.StartGame` and `GameRunner.RunGame` now throw `ArgumentOutOfRangeException` for a first dealer that is not a defined `PlayerPosition`, instead of bidding forever or failing inside the deal.
