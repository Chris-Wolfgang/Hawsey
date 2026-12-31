type: feature

`BidAction.PassBid` and `BidAction.HawseyBid` now implement `IEquatable<T>` with type-based `Equals`/`GetHashCode`, so `new BidAction.PassBid()` equals `BidAction.PassBid.Instance` and a `PlacedBid` holding either compares by value; `Instance` is documented as a shared instance, not a singleton.
