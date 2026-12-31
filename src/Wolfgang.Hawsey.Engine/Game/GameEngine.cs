using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Cards;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Scoring;
using Wolfgang.Hawsey.Engine.TrickPlay;

namespace Wolfgang.Hawsey.Engine.Game;

/// <summary>
/// The core game engine that manages state transitions for a Hawsey game.
/// Each method takes the current state and returns a new state.
/// </summary>
// S2325: methods are kept as instance methods to preserve the existing public API.
// Existing call sites use `engine.StartGame(...)`, `engine.PlayCard(...)`, etc.
// Switching to static would be a CS0176 break for every consumer (UI projects,
// tests, external callers). The instance form is also DI-friendly — consumers can
// register a single GameEngine in their service container even though no instance
// state is currently held.
[SuppressMessage
(
    "Performance",
    "S2325:Methods and properties that don't access instance data should be static",
    Justification = "Instance API preserved to avoid CS0176 breaks at existing call sites and to keep the type DI-friendly."
)]
public sealed class GameEngine
{
    /// <summary>The cards in a normal trick: one from each of the four players.</summary>
    private const int PlaysPerTrick = 4;

    /// <summary>The cards in a Hawsey-round trick: the bidder's partner sits out.</summary>
    private const int PlaysPerHawseyTrick = 3;



    /// <summary>The cards each player gets per pass round the table when dealing.</summary>
    private const int CardsPerDeal = 2;



    /// <summary>
    /// Starts a new game by dealing the first hand.
    /// </summary>
    /// <param name="rules">The house rules for this game.</param>
    /// <param name="firstDealer">The first dealer's position.</param>
    /// <param name="random">The random number generator for shuffling.</param>
    /// <returns>A new game state ready for bidding.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="rules"/> or <paramref name="random"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="firstDealer"/> is not a defined <see cref="PlayerPosition"/>.
    /// </exception>
    public GameState StartGame(HouseRules rules, PlayerPosition firstDealer, Random random)
    {
        // Stryker disable once Statement,Block : equivalent, the GameState constructor below throws the same exception for the same parameter; kept for a clear stack trace
        if (rules == null)
        {
            throw new ArgumentNullException(nameof(rules));
        }

        // Stryker disable once Statement,Block : equivalent, Deck.Shuffle throws the same exception for the same parameter on the next line; kept for a clear stack trace
        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        // Bidding ends when the turn comes back to the dealer, so a seat that is not at
        // the table would leave the auction with no end (or fail later, inside the deal).
        if (firstDealer < PlayerPosition.North || firstDealer > PlayerPosition.West)
        {
            throw new ArgumentOutOfRangeException(nameof(firstDealer), firstDealer, "Not a defined player position.");
        }

        var hands = Deal(firstDealer, random);

        return new GameState
        (
            phase: GamePhase.Bidding,
            dealer: firstDealer,
            hands: hands,
            trumpSuit: null,
            trumpMode: TrumpMode.AceHigh,
            biddingResult: null,
            completedTricks: new List<TrickResult>(),
            currentTrick: null,
            northSouthScore: 0,
            eastWestScore: 0,
            rules: rules,
            nextToAct: firstDealer.NextClockwise(),
            tricksPlayedInRound: 0,
            isHawseyRound: false,
            hawseyBidder: null
        );
    }



    /// <summary>
    /// Places a bid for the player whose turn it is. Bidding goes once round clockwise
    /// from the dealer's left, so the dealer bids last; it ends after the dealer's bid,
    /// or at once on a Hawsey bid. When nobody has made a number bid by then, the dealer
    /// is stuck at the minimum bid. The bidding so far is read from
    /// <paramref name="state"/> (<see cref="GameState.HighBid"/>,
    /// <see cref="GameState.HighBidder"/>, <see cref="GameState.NextToAct"/>).
    /// </summary>
    /// <param name="state">The current game state.</param>
    /// <param name="player">The player placing the bid.</param>
    /// <param name="action">The bid action.</param>
    /// <returns>The updated game state: still bidding, or trump selection once bidding is over.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="state"/> or <paramref name="action"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the game is not in the bidding phase, it is not the specified player's
    /// turn, or a number bid is below <see cref="HouseRules.MinimumBid"/>, above
    /// <see cref="GameState.MaximumBid"/>, or not above <see cref="GameState.HighBid"/>.
    /// </exception>
    public GameState PlaceBid(GameState state, PlayerPosition player, BidAction action)
    {
        ValidatePhase(state, GamePhase.Bidding);
        ValidatePlayer(state, player);

        if (action == null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        var highBid = state.HighBid;
        var highBidder = state.HighBidder;

        switch (action)
        {
            case BidAction.PassBid:
                break;

            case BidAction.NumberBid numberBid:
                ValidateNumberBid(state, numberBid.Amount);
                highBid = numberBid.Amount;
                highBidder = player;
                break;

            case BidAction.HawseyBid:
                return CreateTrumpSelectionState(state, new BiddingResult(player, GameState.HawseyBidAmount, isHawsey: true, isStuck: false));

            default:
                throw new InvalidOperationException($"Unknown bid action type: {action.GetType().Name}");
        }

        if (player == state.Dealer)
        {
            var result = highBidder is { } winner
                ? new BiddingResult(winner, highBid, isHawsey: false, isStuck: false)
                : new BiddingResult(state.Dealer, state.Rules.MinimumBid, isHawsey: false, isStuck: true);

            return CreateTrumpSelectionState(state, result);
        }

        return new GameState
        (
            phase: GamePhase.Bidding,
            dealer: state.Dealer,
            hands: state.Hands,
            trumpSuit: null,
            trumpMode: TrumpMode.AceHigh,
            biddingResult: null,
            completedTricks: state.CompletedTricks,
            currentTrick: null,
            northSouthScore: state.NorthSouthScore,
            eastWestScore: state.EastWestScore,
            rules: state.Rules,
            nextToAct: player.NextClockwise(),
            tricksPlayedInRound: 0,
            isHawseyRound: false,
            hawseyBidder: null,
            highBid: highBid,
            highBidder: highBidder
        );
    }



    private static void ValidateNumberBid(GameState state, int amount)
    {
        if (amount < state.Rules.MinimumBid)
        {
            throw new InvalidOperationException
            (
                $"Bid of {amount} is below the minimum bid of {state.Rules.MinimumBid}."
            );
        }

        if (amount > GameState.MaximumBid)
        {
            throw new InvalidOperationException
            (
                $"Bid of {amount} is above the maximum bid of {GameState.MaximumBid}."
            );
        }

        if (amount <= state.HighBid)
        {
            throw new InvalidOperationException
            (
                $"Bid of {amount} does not beat the current highest bid of {state.HighBid}."
            );
        }
    }



    private static GameState CreateTrumpSelectionState(GameState state, BiddingResult result) =>
        new
        (
            phase: GamePhase.TrumpSelection,
            dealer: state.Dealer,
            hands: state.Hands,
            trumpSuit: null,
            trumpMode: TrumpMode.AceHigh,
            biddingResult: result,
            completedTricks: state.CompletedTricks,
            currentTrick: null,
            northSouthScore: state.NorthSouthScore,
            eastWestScore: state.EastWestScore,
            rules: state.Rules,
            nextToAct: result.Winner,
            tricksPlayedInRound: 0,
            isHawseyRound: result.IsHawsey,
            hawseyBidder: result.IsHawsey ? result.Winner : null
        );



    /// <summary>
    /// Selects the trump suit or declares Ace high.
    /// </summary>
    /// <param name="state">The current game state.</param>
    /// <param name="trumpSuit">The trump suit, or <c>null</c> for Ace high.</param>
    /// <returns>The updated game state.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="state"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="trumpSuit"/> is not a defined <see cref="Suit"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">Thrown when the game is not in the trump selection phase.</exception>
    public GameState SelectTrump(GameState state, Suit? trumpSuit)
    {
        ValidatePhase(state, GamePhase.TrumpSelection);

        // An undefined suit would otherwise only fail later, inside trick play.
        if (trumpSuit is { } suit && (suit < Suit.Hearts || suit > Suit.Spades))
        {
            throw new ArgumentOutOfRangeException(nameof(trumpSuit), suit, "Not a defined suit.");
        }

        var trumpMode = trumpSuit.HasValue ? TrumpMode.Suited : TrumpMode.AceHigh;

        if (state.IsHawseyRound)
        {
            return new GameState
            (
                phase: GamePhase.HawseyExchange,
                dealer: state.Dealer,
                hands: state.Hands,
                trumpSuit: trumpSuit,
                trumpMode: trumpMode,
                biddingResult: state.BiddingResult,
                completedTricks: state.CompletedTricks,
                currentTrick: null,
                northSouthScore: state.NorthSouthScore,
                eastWestScore: state.EastWestScore,
                rules: state.Rules,
                nextToAct: state.BiddingResult!.Winner,
                tricksPlayedInRound: 0,
                isHawseyRound: true,
                hawseyBidder: state.HawseyBidder
            );
        }

        var trick = new Trick(trumpSuit);

        return new GameState
        (
            phase: GamePhase.TrickPlay,
            dealer: state.Dealer,
            hands: state.Hands,
            trumpSuit: trumpSuit,
            trumpMode: trumpMode,
            biddingResult: state.BiddingResult,
            completedTricks: new List<TrickResult>(),
            currentTrick: trick,
            northSouthScore: state.NorthSouthScore,
            eastWestScore: state.EastWestScore,
            rules: state.Rules,
            nextToAct: state.BiddingResult!.Winner,
            tricksPlayedInRound: 0,
            isHawseyRound: false,
            hawseyBidder: null
        );
    }



    /// <summary>
    /// Performs the Hawsey card exchange. The bidder discards 2 cards and
    /// receives 2 cards from their partner.
    /// </summary>
    /// <param name="state">The current game state.</param>
    /// <param name="cardsToDiscard">The 2 cards the bidder discards.</param>
    /// <param name="cardsFromPartner">The 2 cards the partner gives.</param>
    /// <returns>The updated game state.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="state"/>, <paramref name="cardsToDiscard"/> or <paramref name="cardsFromPartner"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the game is not in the Hawsey exchange phase, the wrong number of cards is provided, or a card is not in the expected hand.</exception>
    public GameState ExchangeHawseyCards
    (
        GameState state,
        Card[] cardsToDiscard,
        Card[] cardsFromPartner
    )
    {
        ValidatePhase(state, GamePhase.HawseyExchange);
        ValidateHawseyExchangeCards(cardsToDiscard, cardsFromPartner);

        var bidder = state.HawseyBidder!.Value;
        var hands = PerformHawseyExchange(state, bidder, cardsToDiscard, cardsFromPartner);
        var trick = new Trick(state.TrumpSuit, PlaysPerHawseyTrick);

        return new GameState
        (
            phase: GamePhase.TrickPlay,
            dealer: state.Dealer,
            hands: hands,
            trumpSuit: state.TrumpSuit,
            trumpMode: state.TrumpMode,
            biddingResult: state.BiddingResult,
            completedTricks: new List<TrickResult>(),
            currentTrick: trick,
            northSouthScore: state.NorthSouthScore,
            eastWestScore: state.EastWestScore,
            rules: state.Rules,
            nextToAct: bidder,
            tricksPlayedInRound: 0,
            isHawseyRound: true,
            hawseyBidder: state.HawseyBidder
        );
    }



    /// <summary>
    /// Plays a card in the current trick.
    /// </summary>
    /// <param name="state">The current game state.</param>
    /// <param name="player">The player playing the card.</param>
    /// <param name="card">The card to play.</param>
    /// <returns>The updated game state.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="state"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the game is not in the trick play phase, it is not the specified player's turn, or the card is not a legal play.</exception>
    public GameState PlayCard(GameState state, PlayerPosition player, Card card)
    {
        ValidatePhase(state, GamePhase.TrickPlay);
        ValidatePlayer(state, player);
        ValidateCardIsLegal(state, card);

        return ApplyPlay(state, player, card);
    }



    /// <summary>
    /// <see cref="PlayCard"/> for a caller that treats an illegal move as a refusal
    /// rather than an error: the legal plays are worked out once, not once to check
    /// and again to play.
    /// </summary>
    /// <returns>The updated game state, or <c>null</c> when it is not a trick-play turn of
    /// <paramref name="player"/> or <paramref name="card"/> is not a legal play.</returns>
    internal GameState? TryPlayCard(GameState state, PlayerPosition player, Card card)
    {
        if (state.Phase != GamePhase.TrickPlay
            || state.NextToAct != player
            || !ContainsCard(state.GetLegalPlays(), card))
        {
            return null;
        }

        return ApplyPlay(state, player, card);
    }



    private GameState ApplyPlay(GameState state, PlayerPosition player, Card card)
    {
        var hands = RemoveCardFromHand(state.Hands, player, card);
        // Play into a copy: the input state keeps its trick unchanged, so an
        // earlier state can be replayed.
        var trick = state.CurrentTrick!.Copy();
        trick.Play(player, card);

        if (!trick.IsComplete)
        {
            return CreateTrickInProgressState(state, hands, trick, GetNextPlayer(player, state));
        }

        return CompleteTrick(state, hands, trick);
    }



    /// <summary>
    /// Starts a new round after scoring, advancing the dealer.
    /// </summary>
    /// <param name="state">The current game state (must be in RoundScoring phase).</param>
    /// <param name="random">The random number generator for shuffling.</param>
    /// <returns>The updated game state ready for bidding.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="state"/> or <paramref name="random"/> is <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the game is not in the round scoring phase.</exception>
    public GameState StartNextRound(GameState state, Random random)
    {
        ValidatePhase(state, GamePhase.RoundScoring);

        // Stryker disable once Statement,Block : equivalent, Deck.Shuffle throws the same exception for the same parameter on the next line; kept for a clear stack trace
        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        var nextDealer = state.Dealer.NextClockwise();
        var hands = Deal(nextDealer, random);

        return new GameState
        (
            phase: GamePhase.Bidding,
            dealer: nextDealer,
            hands: hands,
            trumpSuit: null,
            trumpMode: TrumpMode.AceHigh,
            biddingResult: null,
            completedTricks: new List<TrickResult>(),
            currentTrick: null,
            northSouthScore: state.NorthSouthScore,
            eastWestScore: state.EastWestScore,
            rules: state.Rules,
            nextToAct: nextDealer.NextClockwise(),
            tricksPlayedInRound: 0,
            isHawseyRound: false,
            hawseyBidder: null
        );
    }



    private GameState ScoreRound
    (
        GameState state,
        Dictionary<PlayerPosition, List<Card>> hands,
        List<TrickResult> completedTricks,
        int tricksPlayed
    )
    {
        var biddingResult = state.BiddingResult!;
        var biddingTeam = biddingResult.Winner.GetTeam();
        var roundScore = CreateRoundScore(completedTricks, biddingTeam, biddingResult.BidAmount, state.IsHawseyRound);
        var (nsScore, ewScore) = CalculateNewScores(state, roundScore);
        var phase = DeterminePostRoundPhase(nsScore, ewScore, state.Rules.PointsToWin);

        return new GameState
        (
            phase: phase,
            dealer: state.Dealer,
            hands: hands,
            trumpSuit: state.TrumpSuit,
            trumpMode: state.TrumpMode,
            biddingResult: state.BiddingResult,
            completedTricks: completedTricks,
            currentTrick: null,
            northSouthScore: nsScore,
            eastWestScore: ewScore,
            rules: state.Rules,
            nextToAct: null,
            tricksPlayedInRound: tricksPlayed,
            isHawseyRound: state.IsHawseyRound,
            hawseyBidder: state.HawseyBidder,
            roundScore: roundScore
        );
    }



    private static void ValidateHawseyExchangeCards(Card[] cardsToDiscard, Card[] cardsFromPartner)
    {
        if (cardsToDiscard == null)
        {
            throw new ArgumentNullException(nameof(cardsToDiscard));
        }

        if (cardsFromPartner == null)
        {
            throw new ArgumentNullException(nameof(cardsFromPartner));
        }

        if (cardsToDiscard.Length != GameState.HawseyExchangeCardCount)
        {
            throw new InvalidOperationException($"Must discard exactly {GameState.HawseyExchangeCardCount} cards.");
        }

        if (cardsFromPartner.Length != GameState.HawseyExchangeCardCount)
        {
            throw new InvalidOperationException($"Partner must give exactly {GameState.HawseyExchangeCardCount} cards.");
        }
    }



    private static Dictionary<PlayerPosition, List<Card>> PerformHawseyExchange
    (
        GameState state,
        PlayerPosition bidder,
        Card[] cardsToDiscard,
        Card[] cardsFromPartner
    )
    {
        var partner = bidder.Partner();
        var bidderHand = new List<Card>(state.Hands[bidder]);
        var partnerHand = new List<Card>(state.Hands[partner]);

        RemoveCardsFromHand(bidderHand, cardsToDiscard, "bidder's");
        RemoveCardsFromHand(partnerHand, cardsFromPartner, "partner's");

        bidderHand.AddRange(cardsFromPartner);

        return new Dictionary<PlayerPosition, List<Card>>(state.Hands)
        {
            [bidder] = bidderHand,
            [partner] = partnerHand
        };
    }



    private static void RemoveCardsFromHand(List<Card> hand, Card[] cards, string handOwner)
    {
        foreach (var card in cards)
        {
            var index = hand.IndexOf(card);

            if (index < 0)
            {
                throw new InvalidOperationException($"Card {card} is not in the {handOwner} hand.");
            }

            hand.RemoveAt(index);
        }
    }



    private static void ValidateCardIsLegal(GameState state, Card card)
    {
        var legalPlays = state.GetLegalPlays();

        if (!ContainsCard(legalPlays, card))
        {
            throw new InvalidOperationException($"Card {card} is not a legal play.");
        }
    }



    private static Dictionary<PlayerPosition, List<Card>> RemoveCardFromHand
    (
        Dictionary<PlayerPosition, List<Card>> hands,
        PlayerPosition player,
        Card card
    )
    {
        var result = new Dictionary<PlayerPosition, List<Card>>(hands);
        var hand = new List<Card>(result[player]);
        hand.Remove(card);
        result[player] = hand;

        return result;
    }



    private static GameState CreateTrickInProgressState
    (
        GameState state,
        Dictionary<PlayerPosition, List<Card>> hands,
        Trick trick,
        PlayerPosition nextToAct
    )
    {
        return new GameState
        (
            phase: GamePhase.TrickPlay,
            dealer: state.Dealer,
            hands: hands,
            trumpSuit: state.TrumpSuit,
            trumpMode: state.TrumpMode,
            biddingResult: state.BiddingResult,
            completedTricks: state.CompletedTricks,
            currentTrick: trick,
            northSouthScore: state.NorthSouthScore,
            eastWestScore: state.EastWestScore,
            rules: state.Rules,
            nextToAct: nextToAct,
            tricksPlayedInRound: state.TricksPlayedInRound,
            isHawseyRound: state.IsHawseyRound,
            hawseyBidder: state.HawseyBidder
        );
    }



    private GameState CompleteTrick
    (
        GameState state,
        Dictionary<PlayerPosition, List<Card>> hands,
        Trick trick
    )
    {
        var trickResult = trick.GetResult();
        var completedTricks = new List<TrickResult>(state.CompletedTricks) { trickResult };
        var tricksPlayed = state.TricksPlayedInRound + 1;

        if (tricksPlayed >= GameState.TricksPerRound)
        {
            return ScoreRound(state, hands, completedTricks, tricksPlayed);
        }

        var expectedPlays = state.IsHawseyRound ? PlaysPerHawseyTrick : PlaysPerTrick;
        var nextTrick = new Trick(state.TrumpSuit, expectedPlays);

        return new GameState
        (
            phase: GamePhase.TrickPlay,
            dealer: state.Dealer,
            hands: hands,
            trumpSuit: state.TrumpSuit,
            trumpMode: state.TrumpMode,
            biddingResult: state.BiddingResult,
            completedTricks: completedTricks,
            currentTrick: nextTrick,
            northSouthScore: state.NorthSouthScore,
            eastWestScore: state.EastWestScore,
            rules: state.Rules,
            nextToAct: trickResult.Winner,
            tricksPlayedInRound: tricksPlayed,
            isHawseyRound: state.IsHawseyRound,
            hawseyBidder: state.HawseyBidder
        );
    }



    private static RoundScore CreateRoundScore
    (
        List<TrickResult> completedTricks,
        Team biddingTeam,
        int bidAmount,
        bool isHawseyRound
    )
    {
        var biddingTeamTricks = 0;
        var defendingTeamTricks = 0;

        foreach (var trick in completedTricks)
        {
            if (trick.Winner.GetTeam() == biddingTeam)
            {
                biddingTeamTricks++;
            }
            else
            {
                defendingTeamTricks++;
            }
        }

        return new RoundScore
        (
            biddingTeam,
            bidAmount,
            biddingTeamTricks,
            defendingTeamTricks,
            isHawsey: isHawseyRound
        );
    }



    private static (int NorthSouthScore, int EastWestScore) CalculateNewScores
    (
        GameState state,
        RoundScore roundScore
    )
    {
        return
        (
            state.NorthSouthScore + roundScore.DeltaFor(Team.NorthSouth),
            state.EastWestScore + roundScore.DeltaFor(Team.EastWest)
        );
    }



    private static GamePhase DeterminePostRoundPhase(int nsScore, int ewScore, int pointsToWin)
    {
        var nsReached = nsScore >= pointsToWin;
        var ewReached = ewScore >= pointsToWin;

        if (nsReached || ewReached)
        {
            return GamePhase.GameOver;
        }

        return GamePhase.RoundScoring;
    }



    private static Dictionary<PlayerPosition, List<Card>> Deal(PlayerPosition dealer, Random random)
    {
        var deck = Deck.Shuffle(Deck.CreatePinochleDeck(), random);

        var hands = new Dictionary<PlayerPosition, List<Card>>
        {
            [PlayerPosition.North] = new List<Card>(GameState.TricksPerRound),
            [PlayerPosition.East] = new List<Card>(GameState.TricksPerRound),
            [PlayerPosition.South] = new List<Card>(GameState.TricksPerRound),
            [PlayerPosition.West] = new List<Card>(GameState.TricksPerRound)
        };

        // Deal CardsPerDeal at a time, starting left of dealer, going clockwise
        var positions = new PlayerPosition[4];
        var pos = dealer.NextClockwise();

        for (var i = 0; i < 4; i++)
        {
            positions[i] = pos;
            pos = pos.NextClockwise();
        }

        var cardIndex = 0;

        // Pass round the table until each player holds a full hand.
        for (var round = 0; round < GameState.TricksPerRound / CardsPerDeal; round++)
        {
            for (var p = 0; p < 4; p++)
            {
                for (var c = 0; c < CardsPerDeal; c++)
                {
                    hands[positions[p]].Add(deck[cardIndex++]);
                }
            }
        }

        return hands;
    }



    private static PlayerPosition GetNextPlayer(PlayerPosition current, GameState state)
    {
        if (state.IsHawseyRound)
        {
            // In Hawsey, the partner sits out
            var bidder = state.HawseyBidder!.Value;
            var partner = bidder.Partner();
            var next = current.NextClockwise();

            if (next == partner)
            {
                next = next.NextClockwise();
            }

            return next;
        }

        return current.NextClockwise();
    }



    private static bool ContainsCard(IReadOnlyList<Card> cards, Card target)
    {
        for (var i = 0; i < cards.Count; i++)
        {
            if (cards[i].Equals(target))
            {
                return true;
            }
        }

        return false;
    }



    private static void ValidatePhase(GameState state, GamePhase expected)
    {
        if (state == null)
        {
            throw new ArgumentNullException(nameof(state));
        }

        if (state.Phase != expected)
        {
            throw new InvalidOperationException
            (
                $"Expected game phase {expected}, but current phase is {state.Phase}."
            );
        }
    }



    private static void ValidatePlayer(GameState state, PlayerPosition player)
    {
        if (state.NextToAct != player)
        {
            throw new InvalidOperationException
            (
                $"It is not {player}'s turn. Expected {state.NextToAct}."
            );
        }
    }
}
