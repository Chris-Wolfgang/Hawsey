using System;
using System.Linq;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Cards;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Strategy;
using Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Game;

public class GameEngineTests
{
    private readonly GameEngine _engine = new();



    [Fact]
    public void StartGame_when_called_returns_bidding_phase()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        Assert.Equal(GamePhase.Bidding, state.Phase);
    }



    [Fact]
    public void StartGame_when_called_deals_12_cards_to_each_player()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        Assert.Equal(12, state.Hands[PlayerPosition.North].Count);
        Assert.Equal(12, state.Hands[PlayerPosition.East].Count);
        Assert.Equal(12, state.Hands[PlayerPosition.South].Count);
        Assert.Equal(12, state.Hands[PlayerPosition.West].Count);
    }



    [Fact]
    public void StartGame_when_called_makes_the_first_bidder_the_dealers_left()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        Assert.Equal(PlayerPosition.East, state.NextToAct);
    }



    [Theory]
    [InlineData(-2)]
    [InlineData(-1)]
    [InlineData(4)]
    public void StartGame_refuses_a_first_dealer_that_is_not_a_seat_at_the_table(int firstDealer)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>
        (
            () => _engine.StartGame(HouseRules.Default, (PlayerPosition)firstDealer, new Random(42))
        );

        Assert.Equal("firstDealer", ex.ParamName);
        Assert.Equal((PlayerPosition)firstDealer, ex.ActualValue);
        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Theory]
    [InlineData(PlayerPosition.North)]
    [InlineData(PlayerPosition.East)]
    [InlineData(PlayerPosition.South)]
    [InlineData(PlayerPosition.West)]
    public void StartGame_accepts_every_seat_at_the_table_as_first_dealer(PlayerPosition firstDealer)
    {
        var state = _engine.StartGame(HouseRules.Default, firstDealer, new Random(42));

        Assert.Equal(firstDealer, state.Dealer);
    }



    [Fact]
    public void StartGame_when_null_rules_throws()
    {
        Assert.Throws<ArgumentNullException>
        (
            () => _engine.StartGame(null!, PlayerPosition.North, new Random(42))
        );
    }



    [Fact]
    public void StartGame_when_null_random_throws()
    {
        Assert.Throws<ArgumentNullException>
        (
            () => _engine.StartGame(HouseRules.Default, PlayerPosition.North, null!)
        );
    }



    [Fact]
    public void PlaceBid_when_bidding_continues_advances_to_the_next_bidder()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        state = _engine.PlaceBid(state, PlayerPosition.East, BidAction.PassBid.Instance);

        Assert.Equal(PlayerPosition.South, state.NextToAct);
    }



    [Fact]
    public void PlaceBid_when_all_pass_moves_to_trump_selection()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        state = _engine.PlaceBid(state, PlayerPosition.East, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.South, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.West, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.North, BidAction.PassBid.Instance);

        Assert.Equal(GamePhase.TrumpSelection, state.Phase);
        Assert.True(state.BiddingResult!.IsStuck);
        Assert.Equal(PlayerPosition.North, state.NextToAct);
    }



    [Fact]
    public void PlaceBid_when_hawsey_moves_to_trump_selection()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        state = _engine.PlaceBid(state, PlayerPosition.East, BidAction.HawseyBid.Instance);

        Assert.Equal(GamePhase.TrumpSelection, state.Phase);
        Assert.True(state.IsHawseyRound);
    }



    [Fact]
    public void PlaceBid_when_wrong_phase_throws()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        // Complete bidding
        state = _engine.PlaceBid(state, PlayerPosition.East, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.South, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.West, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.North, BidAction.PassBid.Instance);

        // Now in TrumpSelection, not Bidding
        var ex = Assert.Throws<InvalidOperationException>
        (
            () => _engine.PlaceBid(state, PlayerPosition.North, BidAction.PassBid.Instance)
        );

        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void SelectTrump_when_suited_moves_to_trick_play()
    {
        var state = CreateStateAtTrumpSelection();

        state = _engine.SelectTrump(state, Suit.Hearts);

        Assert.Equal(GamePhase.TrickPlay, state.Phase);
        Assert.Equal(Suit.Hearts, state.TrumpSuit);
        Assert.Equal(TrumpMode.Suited, state.TrumpMode);
    }



    [Fact]
    public void SelectTrump_when_ace_high_moves_to_trick_play()
    {
        var state = CreateStateAtTrumpSelection();

        state = _engine.SelectTrump(state, trumpSuit: null);

        Assert.Equal(GamePhase.TrickPlay, state.Phase);
        Assert.Null(state.TrumpSuit);
        Assert.Equal(TrumpMode.AceHigh, state.TrumpMode);
    }



    [Fact]
    public void SelectTrump_when_hawsey_moves_to_exchange()
    {
        var state = CreateHawseyStateAtTrumpSelection();

        state = _engine.SelectTrump(state, Suit.Clubs);

        Assert.Equal(GamePhase.HawseyExchange, state.Phase);
    }



    [Fact]
    public void SelectTrump_when_wrong_phase_throws()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        Assert.Throws<InvalidOperationException>
        (
            () => _engine.SelectTrump(state, Suit.Hearts)
        );
    }



    [Fact]
    public void ExchangeHawseyCards_when_valid_moves_to_trick_play()
    {
        var state = CreateHawseyStateAtExchange();
        var bidder = state.HawseyBidder!.Value;
        var partner = bidder.Partner();

        var discard = new[] { state.Hands[bidder][0], state.Hands[bidder][1] };
        var fromPartner = new[] { state.Hands[partner][0], state.Hands[partner][1] };

        state = _engine.ExchangeHawseyCards(state, discard, fromPartner);

        Assert.Equal(GamePhase.TrickPlay, state.Phase);
        // Bidder should have 12 cards (12 - 2 + 2)
        Assert.Equal(12, state.Hands[bidder].Count);
        // Partner should have 10 cards (12 - 2)
        Assert.Equal(10, state.Hands[partner].Count);
    }



    [Fact]
    public void ExchangeHawseyCards_when_wrong_discard_count_throws()
    {
        var state = CreateHawseyStateAtExchange();
        var bidder = state.HawseyBidder!.Value;
        var partner = bidder.Partner();

        var ex = Assert.Throws<InvalidOperationException>
        (
            () => _engine.ExchangeHawseyCards
            (
                state,
                new[] { state.Hands[bidder][0] },
                new[] { state.Hands[partner][0], state.Hands[partner][1] }
            )
        );

        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void ExchangeHawseyCards_when_wrong_partner_count_throws()
    {
        var state = CreateHawseyStateAtExchange();
        var bidder = state.HawseyBidder!.Value;
        var partner = bidder.Partner();

        var ex = Assert.Throws<InvalidOperationException>
        (
            () => _engine.ExchangeHawseyCards
            (
                state,
                new[] { state.Hands[bidder][0], state.Hands[bidder][1] },
                new[] { state.Hands[partner][0] }
            )
        );

        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void ExchangeHawseyCards_when_null_discard_throws()
    {
        var state = CreateHawseyStateAtExchange();
        var partner = state.HawseyBidder!.Value.Partner();

        Assert.Throws<ArgumentNullException>
        (
            () => _engine.ExchangeHawseyCards
            (
                state,
                null!,
                new[] { state.Hands[partner][0], state.Hands[partner][1] }
            )
        );
    }



    [Fact]
    public void ExchangeHawseyCards_when_null_partner_cards_throws()
    {
        var state = CreateHawseyStateAtExchange();
        var bidder = state.HawseyBidder!.Value;

        Assert.Throws<ArgumentNullException>
        (
            () => _engine.ExchangeHawseyCards
            (
                state,
                new[] { state.Hands[bidder][0], state.Hands[bidder][1] },
                null!
            )
        );
    }



    [Fact]
    public void ExchangeHawseyCards_when_card_not_in_hand_throws()
    {
        var state = CreateHawseyStateAtExchange();
        var bidder = state.HawseyBidder!.Value;
        var partner = bidder.Partner();

        var bidderHand = state.Hands[bidder];

        var notInHand = Deck.CreatePinochleDeck().First(c => !bidderHand.Contains(c));

        var ex = Assert.Throws<InvalidOperationException>
        (
            () => _engine.ExchangeHawseyCards
            (
                state,
                new[] { notInHand, state.Hands[bidder][0] },
                new[] { state.Hands[partner][0], state.Hands[partner][1] }
            )
        );

        // The message names the hand that lacks the card.
        Assert.Contains("bidder", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void ExchangeHawseyCards_when_a_partner_card_is_not_in_the_partners_hand_names_the_partners_hand()
    {
        var state = CreateHawseyStateAtExchange();
        var bidder = state.HawseyBidder!.Value;
        var partner = bidder.Partner();

        var partnerHand = state.Hands[partner];

        var notInHand = Deck.CreatePinochleDeck().First(c => !partnerHand.Contains(c));

        var ex = Assert.Throws<InvalidOperationException>
        (
            () => _engine.ExchangeHawseyCards
            (
                state,
                new[] { state.Hands[bidder][0], state.Hands[bidder][1] },
                new[] { notInHand, state.Hands[partner][0] }
            )
        );

        Assert.Contains("partner", ex.Message, StringComparison.Ordinal);
    }



    [Fact]
    public void PlayCard_when_legal_removes_card_from_hand()
    {
        var state = CreateStateAtTrickPlay();
        var player = state.NextToAct!.Value;
        var legalPlays = state.GetLegalPlays();
        var card = legalPlays[0];
        var handSize = state.Hands[player].Count;

        state = _engine.PlayCard(state, player, card);

        Assert.Equal(handSize - 1, state.Hands[player].Count);
    }



    [Fact]
    public void PlayCard_when_card_is_held_but_not_legal_throws()
    {
        // Play first-legal cards until someone holds a card they may not play (they can
        // follow suit, so an off-suit card is illegal). The loop always reaches such a
        // player, so the assertion below always runs - it cannot pass vacuously.
        var state = CreateStateAtTrickPlay();

        while (state.GetLegalPlays().Count == state.Hands[state.NextToAct!.Value].Count)
        {
            state = _engine.PlayCard(state, state.NextToAct.Value, state.GetLegalPlays()[0]);
        }

        var player = state.NextToAct.Value;
        var legal = state.GetLegalPlays();
        var illegal = state.Hands[player].First(c => !legal.Contains(c));

        var ex = Assert.Throws<InvalidOperationException>
        (
            () => _engine.PlayCard(state, player, illegal)
        );

        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void PlayCard_when_wrong_player_throws()
    {
        var state = CreateStateAtTrickPlay();
        var wrongPlayer = state.NextToAct!.Value.NextClockwise();
        var card = state.Hands[wrongPlayer][0];

        Assert.Throws<InvalidOperationException>
        (
            () => _engine.PlayCard(state, wrongPlayer, card)
        );
    }



    [Fact]
    public void PlayCard_when_wrong_phase_throws()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        Assert.Throws<InvalidOperationException>
        (
            () => _engine.PlayCard(state, PlayerPosition.East, new Card(Rank.Ace, Suit.Spades))
        );
    }



    [Fact]
    public void StartNextRound_when_wrong_phase_throws()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        Assert.Throws<InvalidOperationException>
        (
            () => _engine.StartNextRound(state, new Random(42))
        );
    }



    [Fact]
    public void StartNextRound_when_null_random_throws()
    {
        var state = CreateStateAtRoundScoring();

        Assert.Throws<ArgumentNullException>
        (
            () => _engine.StartNextRound(state, null!)
        );
    }



    [Fact]
    public void StartNextRound_when_called_advances_the_dealer()
    {
        var state = CreateStateAtRoundScoring();
        var oldDealer = state.Dealer;

        state = _engine.StartNextRound(state, new Random(99));

        Assert.Equal(oldDealer.NextClockwise(), state.Dealer);
    }



    [Fact]
    public void RunGame_with_a_low_target_reaches_game_over()
    {
        var strategy = new TestPlayerStrategy(preferredTrump: Suit.Hearts);
        var runner = new GameRunner();
        var rules = new HouseRules { PointsToWin = 10 };

        var finalState = runner.RunGame(strategy, rules, PlayerPosition.North, new Random(42));

        Assert.Equal(GamePhase.GameOver, finalState.Phase);
    }



    [Fact]
    public void GetLegalPlays_when_not_in_trick_play_returns_empty()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        Assert.Empty(state.GetLegalPlays());
    }



    private GameState CreateStateAtTrumpSelection()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        state = _engine.PlaceBid(state, PlayerPosition.East, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.South, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.West, BidAction.PassBid.Instance);
        state = _engine.PlaceBid(state, PlayerPosition.North, BidAction.PassBid.Instance);

        return state;
    }



    private GameState CreateHawseyStateAtTrumpSelection()
    {
        var state = _engine.StartGame(HouseRules.Default, PlayerPosition.North, new Random(42));

        state = _engine.PlaceBid(state, PlayerPosition.East, BidAction.HawseyBid.Instance);

        return state;
    }



    private GameState CreateHawseyStateAtExchange()
    {
        var state = CreateHawseyStateAtTrumpSelection();

        return _engine.SelectTrump(state, Suit.Clubs);
    }



    private GameState CreateStateAtTrickPlay()
    {
        var state = CreateStateAtTrumpSelection();

        return _engine.SelectTrump(state, Suit.Hearts);
    }



    private GameState CreateStateAtRoundScoring()
    {
        var state = CreateStateAtTrickPlay();
        var strategy = new TestPlayerStrategy(preferredTrump: Suit.Hearts);

        // Play all 12 tricks
        while (state.Phase == GamePhase.TrickPlay)
        {
            var player = state.NextToAct!.Value;
            var card = strategy.DecidePlay(state, player);
            state = _engine.PlayCard(state, player, card);
        }

        return state;
    }



    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void SelectTrump_when_the_suit_is_undefined_throws(int suit)
    {
        var state = CreateStateAtTrumpSelection();

        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => _engine.SelectTrump(state, (Suit)suit));

        Assert.Equal("trumpSuit", ex.ParamName);
        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void TryPlayCard_when_the_card_is_legal_plays_it_like_PlayCard()
    {
        var state = _engine.SelectTrump(CreateStateAtTrumpSelection(), Suit.Hearts);
        var player = state.NextToAct!.Value;
        var card = state.GetLegalPlays()[0];

        var next = _engine.TryPlayCard(state, player, card);

        Assert.NotNull(next);
        Assert.Equal(card, next.CurrentTrick!.Plays[0].Card);
        Assert.DoesNotContain(card, next.Hands[player]);
    }



    [Fact]
    public void TryPlayCard_when_the_card_player_or_phase_is_wrong_returns_null()
    {
        var trumpSelection = CreateStateAtTrumpSelection();
        var state = _engine.SelectTrump(trumpSelection, Suit.Hearts);
        var leader = state.NextToAct!.Value;
        var lead = state.GetLegalPlays()[0];
        var notHeld = Deck.CreatePinochleDeck().First(c => !state.Hands[leader].Contains(c));
        var other = leader.NextClockwise();

        Assert.Null(_engine.TryPlayCard(trumpSelection, leader, lead));
        Assert.Null(_engine.TryPlayCard(state, other, state.Hands[other][0]));
        Assert.Null(_engine.TryPlayCard(state, leader, notHeld));

        // Play on until the player to act holds a card they may not play (the leader
        // never does, so this plays at least one card).
        while (state.GetLegalPlays().Count == state.Hands[state.NextToAct!.Value].Count)
        {
            state = _engine.PlayCard(state, state.NextToAct.Value, state.GetLegalPlays()[0]);
        }

        var player = state.NextToAct.Value;
        var legal = state.GetLegalPlays();
        var illegal = state.Hands[player].First(c => !legal.Contains(c));

        Assert.Null(_engine.TryPlayCard(state, player, illegal));
    }
}
