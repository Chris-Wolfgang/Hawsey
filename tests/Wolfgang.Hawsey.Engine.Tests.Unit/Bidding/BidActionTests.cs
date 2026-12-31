using System;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Bidding;

public class BidActionTests
{
    private static BidAction.NumberBid? NoBid() => null;



    private static BidAction.PassBid? NoPass() => null;



    private static BidAction.HawseyBid? NoHawseyBid() => null;



    [Fact]
    public void NumberBid_Equals_when_amounts_match_returns_true()
    {
        var bid = new BidAction.NumberBid(8);
        object same = new BidAction.NumberBid(8);

        Assert.True(bid.Equals(new BidAction.NumberBid(8)));
        Assert.True(bid.Equals(same));
        Assert.Equal(new BidAction.NumberBid(8).GetHashCode(), bid.GetHashCode());
    }



    [Fact]
    public void NumberBid_Equals_when_amounts_differ_or_other_is_not_a_number_bid_returns_false()
    {
        var bid = new BidAction.NumberBid(8);
        object otherKindOfBid = BidAction.PassBid.Instance;

        Assert.False(bid.Equals(new BidAction.NumberBid(9)));
        Assert.False(bid.Equals(NoBid()));
        Assert.False(bid.Equals(otherKindOfBid));
    }



    [Fact]
    public void PlacedBid_when_same_player_and_amount_are_equal()
    {
        Assert.Equal
        (
            new PlacedBid(PlayerPosition.North, new BidAction.NumberBid(8)),
            new PlacedBid(PlayerPosition.North, new BidAction.NumberBid(8))
        );
    }



    [Fact]
    public void A_pass_built_by_the_caller_equals_the_shared_pass()
    {
        var pass = new BidAction.PassBid();
        object shared = BidAction.PassBid.Instance;

        Assert.NotSame(shared, pass);
        Assert.True(pass.Equals(BidAction.PassBid.Instance));
        Assert.True(BidAction.PassBid.Instance.Equals(pass));
        Assert.True(pass.Equals(shared));
        Assert.Equal(BidAction.PassBid.Instance.GetHashCode(), pass.GetHashCode());
    }



    [Fact]
    public void A_Hawsey_bid_built_by_the_caller_equals_the_shared_Hawsey_bid()
    {
        var hawsey = new BidAction.HawseyBid();
        object shared = BidAction.HawseyBid.Instance;

        Assert.NotSame(shared, hawsey);
        Assert.True(hawsey.Equals(BidAction.HawseyBid.Instance));
        Assert.True(BidAction.HawseyBid.Instance.Equals(hawsey));
        Assert.True(hawsey.Equals(shared));
        Assert.Equal(BidAction.HawseyBid.Instance.GetHashCode(), hawsey.GetHashCode());
    }



    [Fact]
    public void A_pass_is_not_equal_to_a_Hawsey_bid_a_number_bid_or_no_bid()
    {
        var pass = new BidAction.PassBid();
        object hawsey = new BidAction.HawseyBid();
        object number = new BidAction.NumberBid(8);

        Assert.False(pass.Equals(hawsey));
        Assert.False(pass.Equals(number));
        Assert.False(pass.Equals(NoPass()));
        Assert.False(number.Equals(pass));
        Assert.NotEqual(hawsey.GetHashCode(), pass.GetHashCode());
    }



    [Fact]
    public void A_Hawsey_bid_is_not_equal_to_a_pass_a_number_bid_or_no_bid()
    {
        var hawsey = new BidAction.HawseyBid();
        object pass = new BidAction.PassBid();
        object number = new BidAction.NumberBid(8);

        Assert.False(hawsey.Equals(pass));
        Assert.False(hawsey.Equals(number));
        Assert.False(hawsey.Equals(NoHawseyBid()));
        Assert.False(number.Equals(hawsey));
    }



    [Fact]
    public void Placed_bids_holding_a_pass_or_a_Hawsey_bid_compare_by_value()
    {
        Assert.Equal
        (
            new PlacedBid(PlayerPosition.South, BidAction.PassBid.Instance),
            new PlacedBid(PlayerPosition.South, new BidAction.PassBid())
        );
        Assert.Equal
        (
            new PlacedBid(PlayerPosition.South, BidAction.HawseyBid.Instance),
            new PlacedBid(PlayerPosition.South, new BidAction.HawseyBid())
        );
        Assert.NotEqual
        (
            new PlacedBid(PlayerPosition.South, BidAction.PassBid.Instance),
            new PlacedBid(PlayerPosition.South, new BidAction.HawseyBid())
        );
    }



    [Fact]
    public void The_engine_takes_a_pass_built_by_the_caller_exactly_like_the_shared_pass()
    {
        var engine = new GameEngine();
        var withShared = engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));
        var withOwn = withShared;

        while (withShared.Phase == GamePhase.Bidding)
        {
            withShared = engine.PlaceBid(withShared, withShared.NextToAct!.Value, BidAction.PassBid.Instance);
            withOwn = engine.PlaceBid(withOwn, withOwn.NextToAct!.Value, new BidAction.PassBid());

            Assert.Equal(withShared.Phase, withOwn.Phase);
            Assert.Equal(withShared.NextToAct, withOwn.NextToAct);
            Assert.Equal(withShared.HighBid, withOwn.HighBid);
        }

        Assert.Equal(GamePhase.TrumpSelection, withOwn.Phase);
        Assert.Equal(PlayerPosition.North, withOwn.BiddingResult!.Winner);
        Assert.True(withOwn.BiddingResult.IsStuck);
        Assert.False(withOwn.IsHawseyRound);
        Assert.Equal(withShared.BiddingResult!.BidAmount, withOwn.BiddingResult.BidAmount);
    }



    [Fact]
    public void The_engine_takes_a_Hawsey_bid_built_by_the_caller_exactly_like_the_shared_Hawsey_bid()
    {
        var engine = new GameEngine();
        var dealt = engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        var withShared = engine.PlaceBid(dealt, PlayerPosition.East, BidAction.HawseyBid.Instance);
        var withOwn = engine.PlaceBid(dealt, PlayerPosition.East, new BidAction.HawseyBid());

        Assert.Equal(GamePhase.TrumpSelection, withOwn.Phase);
        Assert.True(withOwn.IsHawseyRound);
        Assert.Equal(PlayerPosition.East, withOwn.HawseyBidder);
        Assert.True(withOwn.BiddingResult!.IsHawsey);
        Assert.Equal(withShared.BiddingResult!.BidAmount, withOwn.BiddingResult.BidAmount);
        Assert.Equal(withShared.BiddingResult.Winner, withOwn.BiddingResult.Winner);
        Assert.Equal(withShared.NextToAct, withOwn.NextToAct);
    }
}
