using System;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Game;

/// <summary>
/// The bidding rules of <see cref="GameEngine.PlaceBid"/>, which works the bidding out
/// from the <see cref="GameState"/> alone: once round clockwise from the dealer's left,
/// the dealer last, a Hawsey bid ending it at once, and a stuck dealer when nobody bids.
/// North deals in every test here, so East bids first.
/// </summary>
public class GameEngineBiddingTests
{
    private readonly GameEngine _engine = new();



    private GameState Deal(HouseRules? rules = null) =>
        _engine.StartGame(rules ?? HouseRules.Default, PlayerPosition.North, new Random(42));



    private GameState Bid(GameState state, params BidAction[] actions)
    {
        foreach (var action in actions)
        {
            state = _engine.PlaceBid(state, state.NextToAct!.Value, action);
        }

        return state;
    }



    private static BidAction Pass => BidAction.PassBid.Instance;



    [Fact]
    public void PlaceBid_when_bidding_opens_starts_left_of_the_dealer_and_goes_clockwise()
    {
        var state = Deal();
        Assert.Equal(PlayerPosition.East, state.NextToAct);

        state = Bid(state, Pass);
        Assert.Equal(PlayerPosition.South, state.NextToAct);

        state = Bid(state, Pass);
        Assert.Equal(PlayerPosition.West, state.NextToAct);

        state = Bid(state, Pass);
        Assert.Equal(PlayerPosition.North, state.NextToAct);
        Assert.Null(state.BiddingResult);
    }



    [Fact]
    public void PlaceBid_when_all_pass_sticks_the_dealer_at_the_minimum()
    {
        var state = Bid(Deal(), Pass, Pass, Pass, Pass);

        Assert.Equal(GamePhase.TrumpSelection, state.Phase);
        var result = state.BiddingResult!;
        Assert.Equal(PlayerPosition.North, result.Winner);
        Assert.Equal(6, result.BidAmount);
        Assert.True(result.IsStuck);
        Assert.False(result.IsHawsey);
        Assert.Equal(PlayerPosition.North, state.NextToAct);
    }



    [Fact]
    public void PlaceBid_when_all_pass_sticks_the_dealer_at_a_custom_minimum()
    {
        var state = Bid(Deal(new HouseRules { MinimumBid = 8 }), Pass, Pass, Pass, Pass);

        Assert.Equal(8, state.BiddingResult!.BidAmount);
        Assert.True(state.BiddingResult.IsStuck);
    }



    [Fact]
    public void PlaceBid_when_bidding_ends_gives_the_highest_bidder_the_trump_choice()
    {
        var state = Bid(Deal(), new BidAction.NumberBid(7), new BidAction.NumberBid(8), Pass, Pass);

        Assert.Equal(GamePhase.TrumpSelection, state.Phase);
        var result = state.BiddingResult!;
        Assert.Equal(PlayerPosition.South, result.Winner);
        Assert.Equal(8, result.BidAmount);
        Assert.False(result.IsStuck);
        Assert.Equal(PlayerPosition.South, state.NextToAct);
    }



    [Fact]
    public void PlaceBid_when_the_dealer_bids_last_lets_the_dealer_win()
    {
        var state = Bid(Deal(), new BidAction.NumberBid(7), Pass, Pass, new BidAction.NumberBid(9));

        Assert.Equal(PlayerPosition.North, state.BiddingResult!.Winner);
        Assert.Equal(9, state.BiddingResult.BidAmount);
    }



    [Fact]
    public void PlaceBid_when_the_bid_is_Hawsey_ends_the_bidding_at_once()
    {
        var state = Bid(Deal(), BidAction.HawseyBid.Instance);

        Assert.Equal(GamePhase.TrumpSelection, state.Phase);
        var result = state.BiddingResult!;
        Assert.Equal(PlayerPosition.East, result.Winner);
        Assert.True(result.IsHawsey);
        Assert.False(result.IsStuck);
        Assert.Equal(24, result.BidAmount);
        Assert.True(state.IsHawseyRound);
        Assert.Equal(PlayerPosition.East, state.HawseyBidder);
    }



    [Fact]
    public void PlaceBid_when_Hawsey_follows_number_bids_ends_the_bidding_at_once()
    {
        var state = Bid(Deal(), new BidAction.NumberBid(8), BidAction.HawseyBid.Instance);

        Assert.Equal(PlayerPosition.South, state.BiddingResult!.Winner);
        Assert.True(state.BiddingResult.IsHawsey);
    }



    [Fact]
    public void PlaceBid_when_the_bid_is_the_maximum_accepts_it()
    {
        var state = Bid(Deal(), new BidAction.NumberBid(GameState.MaximumBid));

        Assert.Equal(GameState.MaximumBid, state.HighBid);
    }



    [Theory]
    [InlineData(5)]
    [InlineData(12)] // all twelve tricks is the Hawsey bid, not a number bid
    [InlineData(13)]
    public void A_number_bid_outside_the_minimum_to_the_maximum_throws(int amount)
    {
        var state = Deal();

        var ex = Assert.Throws<InvalidOperationException>(() => _engine.PlaceBid(state, PlayerPosition.East, new BidAction.NumberBid(amount)));

        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void PlaceBid_when_below_a_custom_minimum_throws()
    {
        var state = Deal(new HouseRules { MinimumBid = 8 });

        Assert.Throws<InvalidOperationException>(() => _engine.PlaceBid(state, PlayerPosition.East, new BidAction.NumberBid(7)));
    }



    [Fact]
    public void PlaceBid_when_not_above_the_high_bid_throws()
    {
        var state = Bid(Deal(), new BidAction.NumberBid(8));

        var ex = Assert.Throws<InvalidOperationException>(() => _engine.PlaceBid(state, PlayerPosition.South, new BidAction.NumberBid(8)));

        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void PlaceBid_when_out_of_turn_throws()
    {
        var state = Deal();

        var ex = Assert.Throws<InvalidOperationException>(() => _engine.PlaceBid(state, PlayerPosition.South, Pass));

        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void PlaceBid_when_bidding_is_over_throws()
    {
        var state = Bid(Deal(), Pass, Pass, Pass, Pass);

        var ex = Assert.Throws<InvalidOperationException>(() => _engine.PlaceBid(state, PlayerPosition.North, Pass));

        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void PlaceBid_when_action_is_null_throws()
    {
        var state = Deal();

        var ex = Assert.Throws<ArgumentNullException>(() => _engine.PlaceBid(state, PlayerPosition.East, null!));

        Assert.Equal("action", ex.ParamName);
    }
}
