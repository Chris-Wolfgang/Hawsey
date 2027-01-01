using System;
using System.Collections.Generic;
using Wolfgang.Hawsey.Engine.Cards;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.TrickPlay;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Game;

/// <summary>
/// The public constructor of <see cref="GameState"/> refuses an enum argument that is not
/// a defined value. Bidding ends when the turn comes back to the dealer, so a dealer who
/// is not at the table would give <see cref="GameEngine.PlaceBid"/> an auction with no end.
/// </summary>
public class GameStateUndefinedEnumTests
{
    private static GameState Create
    (
        GamePhase phase = GamePhase.Bidding,
        PlayerPosition dealer = PlayerPosition.North,
        Suit? trumpSuit = null,
        TrumpMode trumpMode = TrumpMode.AceHigh,
        PlayerPosition? nextToAct = PlayerPosition.East,
        PlayerPosition? hawseyBidder = null,
        PlayerPosition? highBidder = null
    ) =>
        new GameState
        (
            phase,
            dealer,
            new Dictionary<PlayerPosition, List<Card>>(),
            trumpSuit,
            trumpMode,
            biddingResult: null,
            new List<TrickResult>(),
            currentTrick: null,
            northSouthScore: 0,
            eastWestScore: 0,
            HouseRules.Default,
            nextToAct,
            tricksPlayedInRound: 0,
            isHawseyRound: false,
            hawseyBidder,
            highBid: 0,
            highBidder
        );



    [Theory]
    [InlineData((PlayerPosition)(-1))]
    [InlineData((PlayerPosition)4)]
    public void A_game_state_with_an_undefined_dealer_is_rejected(PlayerPosition dealer)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Create(dealer: dealer));

        Assert.Equal("dealer", ex.ParamName);
        Assert.Equal(dealer, ex.ActualValue);
    }



    [Theory]
    [InlineData((PlayerPosition)(-1))]
    [InlineData((PlayerPosition)4)]
    public void A_game_state_with_an_undefined_next_player_is_rejected(PlayerPosition nextToAct)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Create(nextToAct: nextToAct));

        Assert.Equal("nextToAct", ex.ParamName);
        Assert.Equal(nextToAct, ex.ActualValue);
    }



    [Theory]
    [InlineData((PlayerPosition)(-1))]
    [InlineData((PlayerPosition)4)]
    public void A_game_state_with_an_undefined_Hawsey_bidder_is_rejected(PlayerPosition hawseyBidder)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Create(hawseyBidder: hawseyBidder));

        Assert.Equal("hawseyBidder", ex.ParamName);
        Assert.Equal(hawseyBidder, ex.ActualValue);
    }



    [Theory]
    [InlineData((PlayerPosition)(-1))]
    [InlineData((PlayerPosition)4)]
    public void A_game_state_with_an_undefined_high_bidder_is_rejected(PlayerPosition highBidder)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Create(highBidder: highBidder));

        Assert.Equal("highBidder", ex.ParamName);
        Assert.Equal(highBidder, ex.ActualValue);
    }



    [Theory]
    [InlineData((GamePhase)(-1))]
    [InlineData((GamePhase)6)]
    public void A_game_state_with_an_undefined_phase_is_rejected(GamePhase phase)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Create(phase: phase));

        Assert.Equal("phase", ex.ParamName);
        Assert.Equal(phase, ex.ActualValue);
    }



    [Theory]
    [InlineData((Suit)(-1))]
    [InlineData((Suit)4)]
    public void A_game_state_with_an_undefined_trump_suit_is_rejected(Suit trumpSuit)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Create(trumpSuit: trumpSuit));

        Assert.Equal("trumpSuit", ex.ParamName);
        Assert.Equal(trumpSuit, ex.ActualValue);
    }



    [Theory]
    [InlineData((TrumpMode)(-1))]
    [InlineData((TrumpMode)2)]
    public void A_game_state_with_an_undefined_trump_mode_is_rejected(TrumpMode trumpMode)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => Create(trumpMode: trumpMode));

        Assert.Equal("trumpMode", ex.ParamName);
        Assert.Equal(trumpMode, ex.ActualValue);
    }



    [Theory]
    [InlineData(PlayerPosition.North)]
    [InlineData(PlayerPosition.East)]
    [InlineData(PlayerPosition.South)]
    [InlineData(PlayerPosition.West)]
    public void A_game_state_accepts_every_seat_at_the_table(PlayerPosition seat)
    {
        var state = Create
        (
            dealer: seat,
            nextToAct: seat,
            hawseyBidder: seat,
            highBidder: seat
        );

        Assert.Equal(seat, state.Dealer);
        Assert.Equal(seat, state.NextToAct);
        Assert.Equal(seat, state.HawseyBidder);
        Assert.Equal(seat, state.HighBidder);
    }



    [Fact]
    public void A_game_state_accepts_no_next_player_no_Hawsey_bidder_and_no_high_bidder()
    {
        var state = Create
        (
            nextToAct: null,
            hawseyBidder: null,
            highBidder: null
        );

        Assert.Null(state.NextToAct);
        Assert.Null(state.HawseyBidder);
        Assert.Null(state.HighBidder);
    }



    [Theory]
    [InlineData(GamePhase.Bidding)]
    [InlineData(GamePhase.TrumpSelection)]
    [InlineData(GamePhase.HawseyExchange)]
    [InlineData(GamePhase.TrickPlay)]
    [InlineData(GamePhase.RoundScoring)]
    [InlineData(GamePhase.GameOver)]
    public void A_game_state_accepts_every_phase(GamePhase phase)
    {
        var state = Create(phase: phase);

        Assert.Equal(phase, state.Phase);
    }



    [Theory]
    [InlineData(null)]
    [InlineData(Suit.Hearts)]
    [InlineData(Suit.Diamonds)]
    [InlineData(Suit.Clubs)]
    [InlineData(Suit.Spades)]
    public void A_game_state_accepts_every_suit_and_no_suit_as_trump(Suit? trumpSuit)
    {
        var state = Create(trumpSuit: trumpSuit);

        Assert.Equal(trumpSuit, state.TrumpSuit);
    }



    [Theory]
    [InlineData(TrumpMode.Suited)]
    [InlineData(TrumpMode.AceHigh)]
    public void A_game_state_accepts_every_trump_mode(TrumpMode trumpMode)
    {
        var state = Create(trumpMode: trumpMode);

        Assert.Equal(trumpMode, state.TrumpMode);
    }
}
