using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Cards;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Strategy;

namespace Wolfgang.Hawsey.Engine.Game;

/// <summary>
/// A live game between one human, always South, and three <see cref="SimpleAiStrategy"/>
/// seats. It is what every Hawsey UI drives: the UI calls the human's moves and the
/// AI-advance methods, and redraws on <see cref="StateChanged"/>. The AI moves are
/// paced so a person can follow them.
/// </summary>
/// <remarks>
/// Thread safety: the AI loops resume on thread-pool threads after their delays
/// while human moves arrive on the UI thread, so two moves can race for the same
/// turn. So every transition of <c>_state</c> runs under <c>_sync</c>, and
/// each one re-checks, inside the lock, that it is still the right phase and
/// player's turn. A stale human move (a double-tap, a tap during an AI turn)
/// is ignored and reported as <c>false</c>. <c>_generation</c> increments on
/// every new game, so an AI loop that wakes up after New Game stops instead of
/// playing into the new game. <c>_loop</c> increments on every <see cref="AdvanceAsync"/>
/// call, so only the newest one drives the game: an older one, still in the pause after
/// a trick when the human plays, stops. Events are raised outside the lock.
/// <para>
/// <see cref="TrickCompleted"/>, <see cref="RoundCompleted"/> and <see cref="GameOver"/>
/// describe the game that was current when the card was played. Each is dropped when a
/// New Game has started since, so a new game is not told about the old one's tricks,
/// round or winner. That check is made just before the event is raised, outside the
/// lock: a New Game on another thread can still start between the check and the
/// handler, so a handler that acts on the announcement should compare it with
/// <see cref="CurrentState"/> first.
/// </para>
/// </remarks>
public sealed class GameSession
{
    /// <summary>
    /// The seat the human plays. The AI plays the other three.
    /// </summary>
    public const PlayerPosition HumanPosition = PlayerPosition.South;


    private readonly GameEngine _engine = new();
    private readonly Func<int, Task> _pause;
    private readonly Func<Random> _randomFactory;
    private readonly IPlayerStrategy _aiStrategy;
    // MA0158 (use System.Threading.Lock) is not followed here. The engine also builds for
    // netstandard2.0, which has no System.Threading.Lock, so that type could only be used
    // under #if NET9_0_OR_GREATER. The Coyote concurrency tests
    // (tests/Wolfgang.Hawsey.Engine.Tests.Concurrency) run on net10.0 only: with one
    // Monitor-based lock on every target they explore the lock every build ships, and
    // with a Lock they would no longer cover the netstandard2.0 build's lock.
    // Coyote itself does not decide this any more. Coyote 1.7.11 could not see
    // System.Threading.Lock (the tests failed with "Potential deadlock or hang
    // detected"); with Coyote 1.8.0, the version in .config/dotnet-tools.json, the whole
    // project passes on net10.0 with the field as a System.Threading.Lock too.
#pragma warning disable MA0158
    private readonly object _sync = new();
#pragma warning restore MA0158
    private GameState? _state;
    private readonly List<PlacedBid> _bids = new();
    private Random _random;
    private int _generation;
    private int _loop;

    // The state whose just-finished trick has not had its pause yet. Whoever finished the
    // trick, the loop shows it for the same time before the game moves on.
    private GameState? _trickToShow;

    // The round or game end the human's card made, kept until that trick has had its pause.
    // Set and cleared together with _trickToShow, under _sync.
    private PlayOutcome? _endToAnnounce;



    /// <summary>
    /// Initializes a new instance of the <see cref="GameSession"/> class, with the AI
    /// seats paced so a person can follow their moves, and a fresh random deal for
    /// each game.
    /// </summary>
    public GameSession()
        : this(aiPacing: true, randomFactory: NewRandom, aiStrategy: new SimpleAiStrategy())
    {
    }



    /// <summary>
    /// Test seam: <paramref name="aiPacing"/> <see langword="false"/> removes the pauses
    /// between AI moves, <paramref name="randomFactory"/> supplies each game's
    /// <see cref="Random"/>, and <paramref name="aiStrategy"/> plays the three AI seats,
    /// so a test can play whole games quickly and repeatably, including lines
    /// <see cref="SimpleAiStrategy"/> never chooses (an AI Hawsey bid).
    /// </summary>
    internal GameSession(bool aiPacing, Func<Random> randomFactory, IPlayerStrategy aiStrategy)
        : this(aiPacing ? milliseconds => Task.Delay(milliseconds) : _ => Task.CompletedTask, randomFactory, aiStrategy)
    {
    }



    /// <summary>
    /// Test seam: <paramref name="pause"/> runs each pause, given its length in
    /// milliseconds, so a test can record the pacing without waiting for it.
    /// </summary>
    internal GameSession(Func<int, Task> pause, Func<Random> randomFactory, IPlayerStrategy aiStrategy)
    {
        _pause = pause;
        _randomFactory = randomFactory;
        _aiStrategy = aiStrategy;
        _random = randomFactory();
    }



    /// <summary>
    /// Gets the current game state, or <see langword="null"/> before the first game.
    /// </summary>
    public GameState? CurrentState => Volatile.Read(ref _state);



    /// <summary>
    /// Raised after every change to <see cref="CurrentState"/>. May be raised on a
    /// background thread.
    /// </summary>
    public event EventHandler? StateChanged;



    /// <summary>
    /// Raised when a trick is complete, with the player who won it. Not raised when a
    /// New Game has started since the card that completed the trick was played.
    /// </summary>
    public event EventHandler<TrickCompletedEventArgs>? TrickCompleted;



    /// <summary>
    /// Raised when a round has been scored and the game goes on, after the pause that
    /// shows the round's last trick, whoever played its last card. Not raised when a
    /// New Game has started since the round's last card was played.
    /// </summary>
    /// <remarks>
    /// When the human's card ends the round, the pause is made, and this event raised, by
    /// the next <see cref="AdvanceAsync"/> or <see cref="AdvanceAiPlaysAsync()"/> call. A
    /// caller that calls <see cref="StartNextRound"/> before either gets the event from
    /// that call, without the pause.
    /// </remarks>
    public event EventHandler? RoundCompleted;



    /// <summary>
    /// Raised when a team reaches the points needed to win, after the pause that shows
    /// the game's last trick, whoever played its last card. Not raised when a
    /// New Game has started since the game's last card was played.
    /// </summary>
    /// <remarks>
    /// When the human's card ends the game, the pause is made, and this event raised, by
    /// the next <see cref="AdvanceAsync"/> or <see cref="AdvanceAiPlaysAsync()"/> call.
    /// </remarks>
    public event EventHandler<GameOverEventArgs>? GameOver;



    /// <summary>
    /// Gets the bids made so far in the current round, in bidding order: a snapshot, so
    /// a UI can show each seat's bid. Empty before the first bid of each deal.
    /// </summary>
    public IReadOnlyList<PlacedBid> Bids
    {
        get
        {
            lock (_sync)
            {
                return _bids.ToArray();
            }
        }
    }



    /// <summary>
    /// Gets a value indicating whether the human is the next to act.
    /// </summary>
    public bool IsHumanTurn => CurrentState?.NextToAct == HumanPosition;



    /// <summary>
    /// Deals a new game with North dealing. Any AI loop still running for the
    /// previous game stops at its next step.
    /// </summary>
    /// <param name="rules">The house rules, or <see langword="null"/> for <see cref="HouseRules.Default"/>.</param>
    public void StartNewGame(HouseRules? rules = null)
    {
        lock (_sync)
        {
            _random = _randomFactory();
            var state = _engine.StartGame(rules ?? HouseRules.Default, PlayerPosition.North, _random);
            _bids.Clear();
            // Stryker disable once Update : equivalent, any change to the counter invalidates a stale AI loop
            _generation++;
            Volatile.Write(ref _state, state);
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
    }



    /// <summary>
    /// Plays the AI seats' moves, phase after phase, until the game needs something
    /// from outside: a move from the human, or the UI's go-ahead for the next round.
    /// This is the loop every UI runs after each human move, so they all drive the game
    /// the same way. The human's last card of a round is played here too, since there
    /// is no choice to make.
    /// </summary>
    /// <returns>
    /// What the session is waiting for; <see cref="WaitingFor.Nothing"/> when no game has
    /// started, or a newer call took over during an AI pause (the human started a New Game,
    /// or played a card while a won trick was still showing). Only the newest call goes on.
    /// </returns>
    public async Task<WaitingFor> AdvanceAsync()
    {
        var loop = StartLoop();

        while (true)
        {
            // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
            await ShowFinishedTrickAsync(loop).ConfigureAwait(false);
            var state = CurrentState;

            // A newer call took over during one of the AI pauses below, or a New Game started.
            if (state == null || loop != CurrentLoop())
            {
                return WaitingFor.Nothing;
            }

            switch (state.Phase)
            {
                case GamePhase.Bidding:
                    // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
                    if (await AdvanceAiBiddingAsync(loop).ConfigureAwait(false))
                    {
                        return WaitingFor.HumanBid;
                    }

                    break;

                case GamePhase.TrumpSelection:
                    // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
                    if (await HandleTrumpSelectionAsync(loop).ConfigureAwait(false))
                    {
                        return WaitingFor.HumanTrump;
                    }

                    break;

                case GamePhase.HawseyExchange:
                    // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
                    if (await HandleHawseyExchangeAsync(loop).ConfigureAwait(false))
                    {
                        return WaitingFor.HumanHawseyExchange;
                    }

                    break;

                case GamePhase.TrickPlay:
                    // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
                    if (await AdvanceAiPlaysAsync(loop).ConfigureAwait(false) && !PlayForcedLastCard())
                    {
                        return WaitingFor.HumanCard;
                    }

                    break;

                case GamePhase.RoundScoring:
                    return WaitingFor.NextRound;

                default:
                    return WaitingFor.GameOver;
            }
        }
    }



    /// <summary>
    /// Plays the human's card when it is the only one left in hand. Returns
    /// <see langword="true"/> when it did.
    /// </summary>
    private bool PlayForcedLastCard()
    {
        var hand = CurrentState?.Hands[HumanPosition];

        return hand is { Count: 1 } && PlayHumanCard(hand[0]);
    }



    /// <summary>
    /// Lets the AI seats bid, in turn, until it is the human's turn or bidding ends.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when the human is next to bid; <see langword="false"/> when
    /// bidding is over or not open, or a new game was started or a newer
    /// <see cref="AdvanceAsync"/> call took over while it ran.
    /// </returns>
    public Task<bool> AdvanceAiBiddingAsync() => AdvanceAiBiddingAsync(CurrentLoop());



    private async Task<bool> AdvanceAiBiddingAsync(LoopId loop)
    {
        while (true)
        {
            PlayerPosition bidder;

            lock (_sync)
            {
                if (!TryGetOpenBidding(loop, out var open))
                {
                    return false;
                }

                if (open.NextToAct == HumanPosition)
                {
                    return true;
                }

                // Bidding is open, so someone is next to act.
                bidder = open.NextToAct!.Value;
            }

            // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
            await PauseAsync(400).ConfigureAwait(false);

            lock (_sync)
            {
                // Another loop, a new game or a human move may have moved on while we slept.
                if (!TryGetOpenBidding(loop, out var state) || state.NextToAct != bidder)
                {
                    return false;
                }

                var aiBid = _aiStrategy.DecideBid(state, bidder);
                Volatile.Write(ref _state, _engine.PlaceBid(state, bidder, aiBid));
                _bids.Add(new PlacedBid(bidder, aiBid));
            }

            StateChanged?.Invoke(this, EventArgs.Empty);
        }
    }



    /// <summary>
    /// Places the human's bid. Returns false, and changes nothing, when it is
    /// not the human's turn to bid, or a number bid is below
    /// <see cref="GameState.MinimumLegalBid"/> or above <see cref="GameState.MaximumBid"/>.
    /// </summary>
    /// <param name="action">The bid the human makes: a number bid, a pass or the Hawsey bid.</param>
    /// <returns><see langword="true"/> when the bid was placed.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
    public bool PlaceHumanBid(BidAction action)
    {
        if (action == null)
        {
            throw new ArgumentNullException(nameof(action));
        }

        lock (_sync)
        {
            if (!TryGetOpenBidding(new LoopId(_generation, _loop), out var state) || state.NextToAct != HumanPosition)
            {
                return false;
            }

            // A number bid must beat the high bid, and at least meet the minimum.
            if (action is BidAction.NumberBid { Amount: var amount } && (amount < state.MinimumLegalBid || amount > GameState.MaximumBid))
            {
                return false;
            }

            Volatile.Write(ref _state, _engine.PlaceBid(state, HumanPosition, action));
            _bids.Add(new PlacedBid(HumanPosition, action));
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }



    /// <summary>
    /// Names trump for the human. Returns false, and changes nothing, when the
    /// human is not the one naming trump.
    /// </summary>
    /// <param name="trumpSuit">The trump suit, or <see langword="null"/> for Ace high.</param>
    /// <returns><see langword="true"/> when trump was named.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="trumpSuit"/> is not a defined <see cref="Suit"/>.
    /// </exception>
    public bool SelectTrump(Suit? trumpSuit)
    {
        lock (_sync)
        {
            if (_state is not { Phase: GamePhase.TrumpSelection, NextToAct: HumanPosition })
            {
                return false;
            }

            Volatile.Write(ref _state, _engine.SelectTrump(_state, trumpSuit));
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }



    /// <summary>
    /// Lets an AI bidder name trump, after a short pause, when it is its turn to.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when the human must name trump; <see langword="false"/> when
    /// an AI named it, it is not the trump selection phase, or a new game was started or
    /// a newer <see cref="AdvanceAsync"/> call took over while it ran.
    /// </returns>
    public Task<bool> HandleTrumpSelectionAsync() => HandleTrumpSelectionAsync(CurrentLoop());



    private async Task<bool> HandleTrumpSelectionAsync(LoopId loop)
    {
        PlayerPosition picker;

        lock (_sync)
        {
            if (!IsCurrent(loop) || _state is not { Phase: GamePhase.TrumpSelection, NextToAct: { } next })
            {
                return false;
            }

            if (next == HumanPosition)
            {
                return true;
            }

            picker = next;
        }

        // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
        await PauseAsync(500).ConfigureAwait(false);

        lock (_sync)
        {
            // Stryker disable once Logical : not seen by the unit tests Stryker runs. The guard's first two terms disagree in two cases. A New Game's state is in the Bidding phase, so it must reach this phase and seat before this loop wakes (the Coyote tests set that up and fail without the first term). Or a newer AdvanceAsync call took over in the same game, and then that call makes the same move
            if (!IsCurrent(loop) || _state is not { Phase: GamePhase.TrumpSelection } || _state.NextToAct != picker)
            {
                return false;
            }

            var trump = _aiStrategy.DecideTrump(_state, picker);
            Volatile.Write(ref _state, _engine.SelectTrump(_state, trump));
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
        return false;
    }



    /// <summary>
    /// Applies the human's Hawsey exchange. Returns false, and changes nothing, unless
    /// the game is in the Hawsey exchange phase with the human as bidder,
    /// <paramref name="discard"/> is two cards the human holds and
    /// <paramref name="fromPartner"/> is two cards the human's partner holds.
    /// </summary>
    /// <param name="discard">The two cards the human discards.</param>
    /// <param name="fromPartner">The two cards the human's partner gives.</param>
    /// <returns><see langword="true"/> when the exchange was made.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="discard"/> or <paramref name="fromPartner"/> is <see langword="null"/>.
    /// </exception>
    public bool PerformHawseyExchange(Card[] discard, Card[] fromPartner)
    {
        if (discard == null)
        {
            throw new ArgumentNullException(nameof(discard));
        }

        if (fromPartner == null)
        {
            throw new ArgumentNullException(nameof(fromPartner));
        }

        lock (_sync)
        {
            if (_state is not { Phase: GamePhase.HawseyExchange, HawseyBidder: HumanPosition }
                || discard.Length != GameState.HawseyExchangeCardCount
                || fromPartner.Length != GameState.HawseyExchangeCardCount
                || !Holds(_state.Hands[HumanPosition], discard)
                || !Holds(_state.Hands[HumanPosition.Partner()], fromPartner))
            {
                return false;
            }

            Volatile.Write(ref _state, _engine.ExchangeHawseyCards(_state, discard, fromPartner));
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }



    /// <summary>
    /// Applies the human's Hawsey exchange from the two cards the human discards. The
    /// partner gives their two best cards for the trump named, chosen by the same rule
    /// the AI uses. Returns false, and changes nothing, unless the game is in the Hawsey
    /// exchange phase with the human as bidder and <paramref name="discard"/> is two
    /// cards the human holds.
    /// </summary>
    /// <param name="discard">The two cards the human discards.</param>
    /// <returns><see langword="true"/> when the exchange was made.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="discard"/> is <see langword="null"/>.</exception>
    public bool PerformHumanHawseyExchange(Card[] discard)
    {
        if (discard == null)
        {
            throw new ArgumentNullException(nameof(discard));
        }

        lock (_sync)
        {
            if (_state is not { Phase: GamePhase.HawseyExchange, HawseyBidder: HumanPosition }
                || discard.Length != GameState.HawseyExchangeCardCount
                || !Holds(_state.Hands[HumanPosition], discard))
            {
                return false;
            }

            _aiStrategy.DecideHawseyExchange(_state, HumanPosition, out _, out var fromPartner);
            Volatile.Write(ref _state, _engine.ExchangeHawseyCards(_state, discard, fromPartner));
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }



    /// <summary>
    /// Makes an AI Hawsey bidder's card exchange, after a short pause.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when the human is the Hawsey bidder and must make the
    /// exchange; <see langword="false"/> when an AI made it, it is not the exchange phase,
    /// or a new game was started or a newer <see cref="AdvanceAsync"/> call took over
    /// while it ran.
    /// </returns>
    public Task<bool> HandleHawseyExchangeAsync() => HandleHawseyExchangeAsync(CurrentLoop());



    private async Task<bool> HandleHawseyExchangeAsync(LoopId loop)
    {
        PlayerPosition bidder;

        lock (_sync)
        {
            if (!IsCurrent(loop) || _state is not { Phase: GamePhase.HawseyExchange, HawseyBidder: { } hawseyBidder })
            {
                return false;
            }

            if (hawseyBidder == HumanPosition)
            {
                return true;
            }

            bidder = hawseyBidder;
        }

        // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
        await PauseAsync(500).ConfigureAwait(false);

        lock (_sync)
        {
            // Stryker disable once Logical : not seen by the unit tests Stryker runs. The guard's first two terms disagree in two cases. A New Game's state is in the Bidding phase, so it must reach this phase and seat before this loop wakes (the Coyote tests set that up and fail without the first term). Or a newer AdvanceAsync call took over in the same game, and then that call makes the same move
            if (!IsCurrent(loop) || _state is not { Phase: GamePhase.HawseyExchange } || _state.HawseyBidder != bidder)
            {
                return false;
            }

            _aiStrategy.DecideHawseyExchange
            (
                _state,
                bidder,
                out var discard,
                out var fromPartner
            );

            Volatile.Write(ref _state, _engine.ExchangeHawseyCards(_state, discard, fromPartner));
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
        return false;
    }



    /// <summary>
    /// Plays the human's card. Returns false, and changes nothing, when it is
    /// not the human's turn or the card is not a legal play. When the card
    /// completes a trick, <see cref="TrickCompleted"/> is raised here. The pause that
    /// shows the finished trick is made by the next <see cref="AdvanceAsync"/> or
    /// <see cref="AdvanceAiPlaysAsync()"/> call. When the card also ends the round or
    /// the game, that call raises <see cref="RoundCompleted"/> or <see cref="GameOver"/>
    /// after the pause, in the same order as for an AI play. Each event is raised only
    /// while the game the card was played in is still the current one.
    /// </summary>
    /// <param name="card">The card the human plays from their hand.</param>
    /// <returns><see langword="true"/> when the card was played.</returns>
    public bool PlayHumanCard(Card card)
    {
        PlayOutcome outcome;
        int generation;

        lock (_sync)
        {
            // One legality check, inside the engine; an illegal or out-of-turn card is refused.
            if (_state is null || _engine.TryPlayCard(_state, HumanPosition, card) is not { } state)
            {
                return false;
            }

            Volatile.Write(ref _state, state);
            outcome = OutcomeOf(state);
            _trickToShow = outcome.TrickCompleted != null ? state : null;
            // A round or the game ends only on a card that completes a trick, so the end
            // always has a trick pause to wait for. ShowFinishedTrickAsync announces it.
            _endToAnnounce = outcome.RoundCompleted || outcome.GameOver != null ? outcome : null;
            generation = _generation;
        }

        StateChanged?.Invoke(this, EventArgs.Empty);

        // A StateChanged handler may start a New Game, so the announcement checks again
        // that it still belongs to the current game.
        if (outcome.TrickCompleted != null && IsCurrentGame(generation))
        {
            TrickCompleted?.Invoke(this, outcome.TrickCompleted);
        }

        return true;
    }



    /// <summary>
    /// Lets the AI seats play, in turn, until it is the human's turn or the round ends.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> when the human is next to play; <see langword="false"/> when
    /// the round or the game ended, it is not trick play, or a new game was started or a
    /// newer <see cref="AdvanceAsync"/> call took over while it ran.
    /// </returns>
    public Task<bool> AdvanceAiPlaysAsync() => AdvanceAiPlaysAsync(CurrentLoop());



    private async Task<bool> AdvanceAiPlaysAsync(LoopId loop)
    {
        while (true)
        {
            // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
            await ShowFinishedTrickAsync(loop).ConfigureAwait(false);

            if (NextToPlay(loop) is not { } player)
            {
                return false;
            }

            if (player == HumanPosition)
            {
                return true;
            }

            // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
            await PauseAsync(400).ConfigureAwait(false);

            var outcome = PlayAiCard(loop, player);

            if (outcome == null)
            {
                return false;
            }

            StateChanged?.Invoke(this, EventArgs.Empty);

            if (outcome.TrickCompleted != null)
            {
                // New Game since the card was played (from a StateChanged handler, or on
                // another thread): the old game's trick must not be announced into it.
                if (!IsCurrentGame(loop.Game))
                {
                    return false;
                }

                TrickCompleted?.Invoke(this, outcome.TrickCompleted);
                // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
                await ShowFinishedTrickAsync(loop).ConfigureAwait(false);

                // New Game during the pause: the finished game's round or game end
                // must not be announced into the new game. A newer loop of the same game
                // doesn't count: only this one knows that its card ended the round.
                if (!IsCurrentGame(loop.Game))
                {
                    return false;
                }
            }

            if (outcome.RoundCompleted || outcome.GameOver != null)
            {
                AnnounceRoundOrGameEnd(outcome);
                return false;
            }
        }
    }



    /// <summary>
    /// Raises <see cref="RoundCompleted"/> or <see cref="GameOver"/> for the card that
    /// ended the round or the game, after that trick's pause.
    /// </summary>
    /// <param name="outcome">The outcome of the card.</param>
    private void AnnounceRoundOrGameEnd(PlayOutcome outcome)
    {
        if (outcome.RoundCompleted)
        {
            RoundCompleted?.Invoke(this, EventArgs.Empty);
        }

        if (outcome.GameOver != null)
        {
            GameOver?.Invoke(this, outcome.GameOver);
        }
    }



    /// <summary>
    /// Pauses on the trick that was just finished, once, so the player can see who won it.
    /// The human's and the AI's tricks both show for this long, also the last of a round.
    /// When the human's card ended the round or the game, that end is announced after the
    /// pause, once, unless a New Game has started since. Returns at once when the trick
    /// has had its pause, the game has moved on since, or <paramref name="loop"/> may no
    /// longer act.
    /// </summary>
    private async Task ShowFinishedTrickAsync(LoopId loop)
    {
        GameState finished;

        lock (_sync)
        {
            if (!IsCurrent(loop) || _trickToShow is not { } trick || !ReferenceEquals(_state, trick))
            {
                return;
            }

            finished = trick;
        }

        // Stryker disable once Boolean : equivalent, the engine and its tests run without a synchronization context, so ConfigureAwait(true) resumes the same way
        await PauseAsync(800).ConfigureAwait(false);

        PlayOutcome? end = null;

        lock (_sync)
        {
            // Only the call that closes the trick's pause takes the end, so two calls
            // that paused on the same trick announce it once.
            if (ReferenceEquals(_trickToShow, finished))
            {
                _trickToShow = null;
                end = _endToAnnounce;
                _endToAnnounce = null;
            }
        }

        // New Game during the pause: the finished game's round or game end must not be
        // announced into the new game. A newer loop of the same game doesn't count.
        if (end != null && IsCurrentGame(loop.Game))
        {
            AnnounceRoundOrGameEnd(end);
        }
    }



    /// <summary>
    /// Deals the next round after a round has been scored. Does nothing in any
    /// other phase.
    /// </summary>
    /// <remarks>
    /// When the human's card ended the round and no <see cref="AdvanceAsync"/> or
    /// <see cref="AdvanceAiPlaysAsync()"/> call has shown its last trick yet,
    /// <see cref="RoundCompleted"/> is raised here first, without the pause, so the
    /// round is still announced once.
    /// </remarks>
    public void StartNextRound()
    {
        PlayOutcome? end = null;
        int generation;

        lock (_sync)
        {
            generation = _generation;

            if (_state is { Phase: GamePhase.RoundScoring } && ReferenceEquals(_trickToShow, _state))
            {
                end = _endToAnnounce;
                _endToAnnounce = null;
            }
        }

        if (end != null && IsCurrentGame(generation))
        {
            AnnounceRoundOrGameEnd(end);
        }

        lock (_sync)
        {
            if (_state is not { Phase: GamePhase.RoundScoring })
            {
                return;
            }

            var state = _engine.StartNextRound(_state, _random);
            _bids.Clear();
            Volatile.Write(ref _state, state);
        }

        StateChanged?.Invoke(this, EventArgs.Empty);
    }



    /// <summary>
    /// The seat that plays the next card for <paramref name="loop"/>, or
    /// <see langword="null"/> when the game is not in trick play or the loop may no
    /// longer act (a New Game started, or a newer <see cref="AdvanceAsync"/> call took over).
    /// </summary>
    private PlayerPosition? NextToPlay(LoopId loop)
    {
        lock (_sync)
        {
            return IsCurrent(loop) && _state is { Phase: GamePhase.TrickPlay, NextToAct: { } next }
                ? next
                : null;
        }
    }



    /// <summary>
    /// Plays <paramref name="player"/>'s AI card under the lock. Returns null when
    /// the game moved on while the AI was "thinking" (new game, a newer loop, or no
    /// longer that player's turn); otherwise what the move completed, so the caller can raise
    /// the events outside the lock. Only the loop that made the transition reports
    /// it, so a round or game end is announced exactly once.
    /// </summary>
    private PlayOutcome? PlayAiCard(LoopId loop, PlayerPosition player)
    {
        lock (_sync)
        {
            // Stryker disable once Logical : not seen by the unit tests Stryker runs. The guard's first two terms disagree in two cases. A New Game's state is in the Bidding phase, so it must reach this phase and seat before this loop wakes (the Coyote tests set that up and fail without the first term). Or a newer AdvanceAsync call took over in the same game, and then that call makes the same move
            if (!IsCurrent(loop) || _state is not { Phase: GamePhase.TrickPlay } || _state.NextToAct != player)
            {
                return null;
            }

            var card = _aiStrategy.DecidePlay(_state, player);
            var state = _engine.PlayCard(_state, player, card);
            Volatile.Write(ref _state, state);
            var outcome = OutcomeOf(state);
            _trickToShow = outcome.TrickCompleted != null ? state : null;
            // The AI loop announces its own card's round or game end, after the pause.
            _endToAnnounce = null;
            return outcome;
        }
    }



    /// <summary>
    /// What a card play completed, read from the state it produced: the trick
    /// winner when a trick just closed, whether the round ended, and the winning
    /// team when the game ended. Shared by the AI and human play paths so both
    /// raise the same events.
    /// </summary>
    private static PlayOutcome OutcomeOf(GameState state)
    {
        // Stryker disable once Equality : equivalent, after any play either the current trick holds a card or a trick has just completed
        var anyTrickCompleted = state.CompletedTricks.Count > 0;
        var trickCompleted = anyTrickCompleted && (state.CurrentTrick == null || state.CurrentTrick.Plays.Count == 0)
            ? new TrickCompletedEventArgs(state.CompletedTricks[state.CompletedTricks.Count - 1].Winner)
            : null;
        // GameState decides the winner, including the bidding-team rule when both
        // teams reach the target in the same round.
        var gameOver = state.Winner is { } winner ? new GameOverEventArgs(winner) : null;

        return new PlayOutcome(trickCompleted, state.Phase == GamePhase.RoundScoring, gameOver);
    }



    /// <summary>
    /// Pauses between a scored round and the next deal, so the player can read the
    /// result. Returns at once when pacing is off.
    /// </summary>
    /// <returns>A task that completes when the pause is over.</returns>
    public Task PauseBeforeNextRoundAsync() => PauseAsync(1500);



    // S2245: System.Random is fine here. It deals cards for a game, which is not
    // security-sensitive (no keys, tokens or secrets).
#pragma warning disable S2245
    private static Random NewRandom() => new();
#pragma warning restore S2245



    /// <summary>
    /// The pause before an AI move, so a person can follow the play. Skipped when
    /// pacing is off (tests).
    /// </summary>
    private Task PauseAsync(int milliseconds) => _pause(milliseconds);



    /// <summary>
    /// Whether <paramref name="hand"/> holds every card in <paramref name="cards"/>,
    /// counting copies (a pinochle deck has two of each card).
    /// </summary>
    private static bool Holds(IReadOnlyList<Card> hand, Card[] cards)
    {
        var remaining = hand.ToList();

        return cards.All(card => remaining.Remove(card));
    }



    private int CurrentGeneration()
    {
        lock (_sync)
        {
            return _generation;
        }
    }



    /// <summary>
    /// Whether game <paramref name="generation"/> is still the one being played: no
    /// New Game has started since that generation was read.
    /// </summary>
    private bool IsCurrentGame(int generation) => generation == CurrentGeneration();



    /// <summary>Which game an AI loop plays, and which <see cref="AdvanceAsync"/> call it belongs to.</summary>
    [StructLayout(LayoutKind.Auto)]
    private readonly record struct LoopId(int Game, int Call);



    /// <summary>Makes the caller the loop that drives the game: any older one stops at its next step.</summary>
    private LoopId StartLoop()
    {
        lock (_sync)
        {
            // Stryker disable once Update : equivalent, any change to the counter invalidates an older loop
            _loop++;
            return new LoopId(_generation, _loop);
        }
    }



    private LoopId CurrentLoop()
    {
        lock (_sync)
        {
            return new LoopId(_generation, _loop);
        }
    }



    /// <summary>Whether <paramref name="loop"/> may still act. Call it under the lock.</summary>
    private bool IsCurrent(LoopId loop) => loop.Game == _generation && loop.Call == _loop;



    /// <summary>
    /// Whether <paramref name="loop"/> may still act and bidding is open, and if so
    /// the state to act on. A Try-method rather than
    /// <c>[MemberNotNullWhen]</c>: that attribute is not in netstandard2.0, and a second
    /// PolySharp polyfill makes the engine build non-reproducible (see the engine's
    /// .csproj).
    /// </summary>
    private bool TryGetOpenBidding(LoopId loop, out GameState state)
    {
        if (IsCurrent(loop) && _state is { Phase: GamePhase.Bidding } openState)
        {
            state = openState;
            return true;
        }

        state = null!;
        return false;
    }



    private sealed record PlayOutcome(TrickCompletedEventArgs? TrickCompleted, bool RoundCompleted, GameOverEventArgs? GameOver);
}
