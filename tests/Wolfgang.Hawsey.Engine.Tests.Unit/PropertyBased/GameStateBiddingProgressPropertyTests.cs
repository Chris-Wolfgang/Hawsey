using System;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.PropertyBased;

/// <summary>
/// <see cref="GameState.HighBid"/> and <see cref="GameState.HighBidder"/> for every mix of
/// bids and passes. In this namespace so the weekly fuzz run, which selects by it, runs it.
/// </summary>
public class GameStateBiddingProgressPropertyTests
{
    private readonly GameEngine _engine = new();



    [FuzzProperty]
    public void The_state_always_reports_the_last_number_bid_as_the_high_bid(bool eastBids, bool southBids, bool westBids)
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));
        bool[] bids = [eastBids, southBids, westBids];
        var expectedBid = 0;
        PlayerPosition? expectedBidder = null;

        for (var i = 0; i < bids.Length; i++)
        {
            var bidder = state.NextToAct!.Value;
            BidAction action = bids[i]
                ? new BidAction.NumberBid(state.MinimumLegalBid)
                : BidAction.PassBid.Instance;
            (expectedBid, expectedBidder) = bids[i] ? (state.MinimumLegalBid, bidder) : (expectedBid, expectedBidder);

            state = _engine.PlaceBid(state, bidder, action);

            Assert.Equal(GamePhase.Bidding, state.Phase);
            Assert.Equal(expectedBid, state.HighBid);
            Assert.Equal(expectedBidder, state.HighBidder);
        }
    }
}
