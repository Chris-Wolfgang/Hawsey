using System;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;

namespace Wolfgang.Hawsey.Engine.Strategy;

/// <summary>
/// Convenience wrapper that runs a full Hawsey game to completion
/// using <see cref="IPlayerStrategy"/> for player decisions.
/// </summary>
public sealed class GameRunner
{
    private readonly GameEngine _engine;



    /// <summary>
    /// Initializes a new instance of the <see cref="GameRunner"/> class.
    /// </summary>
    public GameRunner()
    {
        _engine = new GameEngine();
    }



    /// <summary>
    /// Runs a complete game of Hawsey from start to finish.
    /// </summary>
    /// <remarks>
    /// There is no limit on the number of rounds: the game ends only when a team reaches
    /// <see cref="HouseRules.PointsToWin"/>. A strategy that makes only legal moves but keeps
    /// bidding more than it can win may never let either team get there, and this method then
    /// never returns. To limit a strategy you don't trust, count its calls to
    /// <see cref="IPlayerStrategy.DecideBid"/> and throw from it past your limit; the exception
    /// reaches the caller of this method.
    /// </remarks>
    /// <param name="strategy">The strategy to use for all player decisions.</param>
    /// <param name="rules">The house rules.</param>
    /// <param name="firstDealer">The first dealer's position.</param>
    /// <param name="random">The random number generator.</param>
    /// <returns>The final game state after a team has won.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="strategy"/>, <paramref name="rules"/>, or <paramref name="random"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="firstDealer"/> is not a defined <see cref="PlayerPosition"/>.
    /// </exception>
    public GameState RunGame
    (
        IPlayerStrategy strategy,
        HouseRules rules,
        PlayerPosition firstDealer,
        Random random
    )
    {
        if (strategy == null)
        {
            throw new ArgumentNullException(nameof(strategy));
        }

        // Stryker disable once Statement,Block : equivalent, GameEngine.StartGame throws the same exception for the same parameter before any other work
        if (rules == null)
        {
            throw new ArgumentNullException(nameof(rules));
        }

        // Stryker disable once Statement,Block : equivalent, GameEngine.StartGame throws the same exception for the same parameter before any other work
        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        var state = _engine.StartGame(rules, firstDealer, random);

        while (state.Phase != GamePhase.GameOver)
        {
            state = AdvanceState(state, strategy, random);
        }

        return state;
    }



    private GameState AdvanceState(GameState state, IPlayerStrategy strategy, Random random)
    {
        switch (state.Phase)
        {
            case GamePhase.Bidding:
                return RunBidding(state, strategy);

            case GamePhase.TrumpSelection:
                var trump = strategy.DecideTrump(state, state.NextToAct!.Value);
                return _engine.SelectTrump(state, trump);

            case GamePhase.HawseyExchange:
                strategy.DecideHawseyExchange
                (
                    state,
                    state.HawseyBidder!.Value,
                    out var discard,
                    out var fromPartner
                );
                return _engine.ExchangeHawseyCards(state, discard, fromPartner);

            case GamePhase.TrickPlay:
                var card = strategy.DecidePlay(state, state.NextToAct!.Value);
                // Second `.Value` doesn't need `!` — flow analysis carries the
                // non-null proof from the preceding dereference on this arm.
                return _engine.PlayCard(state, state.NextToAct.Value, card);

            case GamePhase.RoundScoring:
                return _engine.StartNextRound(state, random);

            default:
                throw new InvalidOperationException($"Unexpected game phase: {state.Phase}");
        }
    }



    private GameState RunBidding(GameState state, IPlayerStrategy strategy)
    {
        while (state is { Phase: GamePhase.Bidding, NextToAct: { } bidder })
        {
            var action = strategy.DecideBid(state, bidder);
            state = _engine.PlaceBid(state, bidder, action);
        }

        return state;
    }
}
