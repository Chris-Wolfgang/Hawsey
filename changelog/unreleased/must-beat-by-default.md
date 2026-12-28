type: breaking

`HouseRules.MustBeat` is now `true` by default, so a player who follows suit must beat the winning card if they can. Pass `new HouseRules { MustBeat = false }` to keep the old rule.
