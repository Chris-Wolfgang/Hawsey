using System.Globalization;
using System.Reflection;
using Microsoft.Coyote;
using Microsoft.Coyote.Random;
using Microsoft.Coyote.SystematicTesting;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Cards;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Strategy;

namespace Wolfgang.Hawsey.Engine.Tests.Concurrency;

/// <summary>
/// Coyote systematic tests: each scenario is run under many controlled task
/// interleavings (every <c>Task.Delay</c> and <c>Task.Run</c> becomes a
/// scheduling point), and any exception or failed assertion in any
/// interleaving is a bug. The failure message ends with the reproducible trace, which
/// covers the deal as well as the schedule: to replay it, pass the trace to
/// <c>Configuration.WithReproducibleTrace</c> with the same scenario.
/// </summary>
[Trait("Category", "Concurrency")]
public class GameSessionConcurrencyTests
{
    private const string IterationsVariable = "HAWSEY_COYOTE_ITERATIONS";



    /// <summary>Iterations per test; the weekly Coyote workflow raises this.</summary>
    private static uint Iterations => ParseIterations(Environment.GetEnvironmentVariable(IterationsVariable));



    /// <summary>
    /// 200 when the variable is not set. Anything but a positive whole number throws, so a
    /// mistyped count can't pass as a long run.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The value is set to something other than a positive whole number.
    /// </exception>
    private static uint ParseIterations(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return 200;
        }

        if (!uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var iterations) || iterations == 0)
        {
            throw new InvalidOperationException($"{IterationsVariable} must be a positive whole number in digits only, but is '{value}'.");
        }

        return iterations;
    }



    [Theory]
    [InlineData(null, 200u)]
    [InlineData("", 200u)]
    [InlineData("10000", 10000u)]
    public void The_iteration_count_is_read_from_the_environment_or_is_200(string? value, uint expected)
    {
        Assert.Equal(expected, ParseIterations(value));
    }



    [Theory]
    [InlineData("10,000")]
    [InlineData("1e6")]
    [InlineData(" 10000")]
    [InlineData("0")]
    [InlineData("-5")]
    public void An_iteration_count_that_is_no_positive_whole_number_throws(string value)
    {
        var exception = Assert.Throws<InvalidOperationException>(() => ParseIterations(value));

        Assert.Contains($"'{value}'", exception.Message, StringComparison.Ordinal);
    }



    /// <summary>
    /// Runs <paramref name="scenario"/> under Coyote. A long scenario (a whole game)
    /// passes a <paramref name="costFactor"/> so it gets a proportionally smaller share
    /// of the iteration budget and stays quick on every PR run.
    /// </summary>
    /// <param name="scenario">The scenario to run under each interleaving.</param>
    /// <param name="costFactor">How many times longer than a short scenario this one runs.</param>
    /// <param name="maxSchedulingSteps">
    /// Coyote's bound on the scheduling steps of one iteration. These scenarios run under
    /// the fair strategy, which gets ten times this many steps before Coyote cuts the
    /// iteration off. A cut-off iteration never reaches the scenario's assertions and is no
    /// bug to Coyote, so it fails the test here: a scenario that needs more steps passes a
    /// higher bound.
    /// </param>
    /// <remarks>
    /// The iterations run in batches, each in a new <see cref="TestingEngine"/>. An engine
    /// keeps data for every iteration it explores until it is disposed (about 0.5 MB per
    /// whole game), so one engine for the monthly soak's budget ran a GitHub runner out of
    /// memory. Measured with a forced collection after each disposed engine, the live
    /// heap stays flat from batch to batch: the growth is the engine's, not a leak.
    /// </remarks>
    private static void RunSystematicTest(Func<Task> scenario, uint costFactor = 1, uint maxSchedulingSteps = 5000)
    {
        const uint IterationsPerEngine = 5000;
        const uint DeadlockTimeoutMilliseconds = 10_000;

        var batch = Math.Max(1u, IterationsPerEngine / costFactor);
        var remaining = Math.Max(10u, Iterations / costFactor);

        while (remaining > 0)
        {
            var iterations = Math.Min(batch, remaining);
            remaining -= iterations;

            var configuration = Configuration
                .Create()
                .WithTestingIterations(iterations)
                .WithMaxSchedulingSteps(maxSchedulingSteps)
                // Coyote reports a potential deadlock when a test makes no progress for this
                // long on the wall clock. The default, one second, is within reach of a single
                // slow iteration on a busy runner (#1462); a real deadlock is still reported.
                .WithDeadlockTimeout(DeadlockTimeoutMilliseconds);
            using var engine = TestingEngine.Create(configuration, scenario);

            engine.Run();

            Assert.True
            (
                engine.TestReport.NumOfFoundBugs == 0,
                string.Join(Environment.NewLine, engine.TestReport.BugReports)
                    + Environment.NewLine + "Reproducible trace:" + Environment.NewLine + engine.ReproducibleTrace
            );
            Assert.True
            (
                engine.TestReport.NumOfTruncatedPaths == 0,
                $"Coyote cut off {engine.TestReport.NumOfTruncatedPaths} of {iterations} iterations at the scheduling-step bound"
                    + $" ({maxSchedulingSteps}, ten times that for a fair path), so they never reached the scenario's assertions."
                    + $" The longest path took {engine.TestReport.MaxExploredFairSteps} steps."
            );
        }
    }



    /// <summary>
    /// A session paced like the app's, whose deals are seeded from Coyote's generator.
    /// Coyote records those seeds in its trace, so replaying a trace deals the same cards.
    /// </summary>
    private static GameSession NewSession() => NewSession(new SimpleAiStrategy());



    /// <summary>
    /// As <see cref="NewSession()"/>, with <paramref name="ai"/> playing the three AI seats.
    /// </summary>
    private static GameSession NewSession(IPlayerStrategy ai) => new
    (
        aiPacing: true,
        randomFactory: () => new Random(Generator.Create().NextInteger(int.MaxValue)),
        aiStrategy: ai
    );



    [Fact]
    public void Replaying_a_reported_trace_deals_the_same_cards()
    {
        var deals = new List<string>();
        Func<Task> alwaysFails = async () =>
        {
            var service = NewSession();
            service.StartNewGame();
            deals.Add(string.Join(",", service.CurrentState!.Hands[GameSession.HumanPosition]));
            await service.AdvanceAiBiddingAsync();
            throw new InvalidOperationException("Deliberate failure.");
        };

        using var first = TestingEngine.Create(Configuration.Create().WithTestingIterations(1), alwaysFails);
        first.Run();
        using var replay = TestingEngine.Create(Configuration.Create().WithReproducibleTrace(first.ReproducibleTrace), alwaysFails);
        replay.Run();

        Assert.Equal(1, first.TestReport.NumOfFoundBugs);
        Assert.Equal(2, deals.Count);
        Assert.Equal(deals[0], deals[1]);
    }



    /// <summary>
    /// Drives a fresh game until it is South's (the human's) turn to play a card and
    /// South's card will not complete the trick, passing every human bid. South is never
    /// asked to name trump, which is asserted. The AI bids, so the leader varies: when
    /// South plays last and wins, South leads again, and a second tap would be a
    /// legitimate move rather than a stale one. Such turns are played (first legal card)
    /// and skipped. An assertion fails when the game never reaches such a turn within
    /// the step limit.
    /// </summary>
    private static async Task<GameSession> ReachHumanCardTurnAsync()
    {
        var service = NewSession();
        service.StartNewGame();

        // Every line here runs on a passing run (the test assembly is held to 100% line
        // coverage): the step limit is an assertion inside the loop rather than a throw
        // after it, and the phases that can't occur are left to the default case.
        var steps = 0;

        while (true)
        {
            Assert.True(++steps <= 200, "Never reached South's turn to play.");

            // Deals the next round if the last one has just been scored, and does nothing
            // otherwise. Called on every step, not in a case of its own: a round only
            // ends here in the rare schedule where South never gets an early turn, and a
            // line that runs only in some schedules would make coverage flaky.
            service.StartNextRound();
            var state = service.CurrentState!;

            switch (state.Phase)
            {
                case GamePhase.Bidding:
                    if (await service.AdvanceAiBiddingAsync())
                    {
                        service.PlaceHumanBid(BidAction.PassBid.Instance);
                    }

                    break;
                case GamePhase.TrumpSelection:
                    // South passed, and North deals the first round, so an AI seat
                    // names trump: South never has to.
                    Assert.False(await service.HandleTrumpSelectionAsync());
                    break;
                case GamePhase.TrickPlay:
                    if (await service.AdvanceAiPlaysAsync())
                    {
                        // Four-card tricks: the AI never calls Hawsey.
                        if (service.CurrentState!.CurrentTrick!.Plays.Count < 3)
                        {
                            return service;
                        }

                        service.PlayHumanCard(service.CurrentState.GetLegalPlays()[0]);
                    }

                    break;

                // No Hawsey exchange (the AI never bids Hawsey and South always passes),
                // and a scored round is dealt at the top of the loop.
            }
        }
    }



    [Fact]
    public void PlayHumanCard_when_the_human_double_taps_plays_exactly_one_card()
    {
        RunSystematicTest(async () =>
        {
            var service = await ReachHumanCardTurnAsync();
            var handBefore = service.CurrentState!.Hands[GameSession.HumanPosition].Count;
            var legal = service.CurrentState.GetLegalPlays();

            // Two taps racing each other, as when the second tap lands before the
            // UI has refreshed the hand.
            var first = Task.Run(() => service.PlayHumanCard(legal[0]));
            var second = Task.Run(() => service.PlayHumanCard(legal[legal.Count - 1]));
            await Task.WhenAll(first, second);

            var handAfter = service.CurrentState.Hands[GameSession.HumanPosition].Count;
            Assert.Equal(handBefore - 1, handAfter);
        });
    }



    [Fact]
    public void StartNewGame_when_an_AI_turn_is_running_leaves_the_bidding_waiting_for_the_human()
    {
        RunSystematicTest(async () =>
        {
            var service = NewSession();
            service.StartNewGame();

            // Scenario: the first game's AI bidding loop is sleeping when New Game is
            // pressed, and the new game starts its own loop. However the two loops
            // interleave, East bids once and the bidding stops at the human. This can't
            // tell which loop made East's bid: the scenarios below, where the new game
            // has no loop of its own, check that the old loop stays out of it.
            var oldLoop = Task.Run(service.AdvanceAiBiddingAsync);
            var restart = Task.Run(async () =>
            {
                service.StartNewGame();
                await service.AdvanceAiBiddingAsync();
            });

            await Task.WhenAll(oldLoop, restart);

            var state = service.CurrentState!;
            Assert.True
            (
                state.Phase != GamePhase.Bidding || state.NextToAct == GameSession.HumanPosition,
                $"Bidding stopped at {state.NextToAct} instead of waiting for the human."
            );
        });
    }



    /// <summary>
    /// Deals a game in which East, first to bid, bids Hawsey: the bidding is over and
    /// East is next to name trump. One AI move, so a second game gets here quickly.
    /// </summary>
    private static async Task StartGameWithEastToNameTrumpAsync(GameSession service)
    {
        service.StartNewGame();
        Assert.False(await service.AdvanceAiBiddingAsync());
    }



    /// <summary>
    /// As <see cref="StartGameWithEastToNameTrumpAsync"/>, then East names trump: East
    /// is next to make the Hawsey exchange.
    /// </summary>
    private static async Task StartGameWithEastToExchangeAsync(GameSession service)
    {
        await StartGameWithEastToNameTrumpAsync(service);
        Assert.False(await service.HandleTrumpSelectionAsync());
    }



    /// <summary>
    /// Deals a game in which East passes and South, the human, bids Hawsey, names
    /// hearts, makes the exchange and leads: an AI seat is next to play to the first
    /// trick. The human's moves have no pause, so this too takes one AI move.
    /// </summary>
    private static async Task StartGameWithSouthHavingLedAsync(GameSession service)
    {
        service.StartNewGame();
        Assert.True(await service.AdvanceAiBiddingAsync());
        Assert.True(service.PlaceHumanBid(BidAction.HawseyBid.Instance));
        Assert.True(service.SelectTrump(Suit.Hearts));
        var hand = service.CurrentState!.Hands[GameSession.HumanPosition];
        Assert.True(service.PerformHumanHawseyExchange([hand[0], hand[1]]));
        Assert.True(service.PlayHumanCard(service.CurrentState.GetLegalPlays()[0]));
    }



    // The New Game scenarios below share one shape. The old game's AI step is called, not
    // passed to Task.Run: it takes its generation from the old game and runs up to its
    // first pause before the New Game task exists. (Started by Task.Run it could first
    // run after the New Game, and would then rightly be a loop of the new game.) Nothing
    // asks the AI to move in the new game, so a move there was made by the old loop.
    // Where one AI move can get it there, the new game is brought to the phase and seat
    // the old loop is waiting for: then only the generation tells the two games apart.

    [Fact]
    public void A_new_game_during_the_AI_bidding_pause_gets_no_bid_from_the_old_games_loop()
    {
        RunSystematicTest(async () =>
        {
            var service = NewSession();
            service.StartNewGame();

            var oldLoop = service.AdvanceAiBiddingAsync();
            var restart = Task.Run(() => service.StartNewGame());

            await Task.WhenAll(oldLoop, restart);

            // Both games open with East to bid, so the turn alone can't tell them apart:
            // the bid list, cleared by the New Game, can.
            Assert.Empty(service.Bids);
            Assert.Equal(PlayerPosition.East, service.CurrentState!.NextToAct);
        });
    }



    [Fact]
    public void A_new_game_waiting_for_the_same_seat_to_name_trump_is_not_given_it_by_the_old_games_loop()
    {
        RunSystematicTest(async () =>
        {
            var service = NewSession(new ScriptedBidAi(eastBidsHawsey: true));
            await StartGameWithEastToNameTrumpAsync(service);

            // The new game is bid out to the same point, East to name trump, so the
            // phase and the seat match what the old loop is waiting for: only the
            // generation tells the games apart.
            var oldLoop = service.HandleTrumpSelectionAsync();
            var restart = Task.Run(() => StartGameWithEastToNameTrumpAsync(service));

            await Task.WhenAll(oldLoop, restart);

            var state = service.CurrentState!;
            Assert.True
            (
                state is { Phase: GamePhase.TrumpSelection, NextToAct: PlayerPosition.East },
                $"The new game is in {state.Phase} with {state.NextToAct} to act: the old loop named its trump."
            );
        });
    }



    [Fact]
    public void A_new_game_waiting_for_the_same_Hawsey_exchange_is_not_given_it_by_the_old_games_loop()
    {
        RunSystematicTest(async () =>
        {
            var service = NewSession(new ScriptedBidAi(eastBidsHawsey: true));
            await StartGameWithEastToExchangeAsync(service);

            var oldLoop = service.HandleHawseyExchangeAsync();
            var restart = Task.Run(() => StartGameWithEastToExchangeAsync(service));

            await Task.WhenAll(oldLoop, restart);

            var state = service.CurrentState!;
            Assert.True
            (
                state is { Phase: GamePhase.HawseyExchange, HawseyBidder: PlayerPosition.East },
                $"The new game is in {state.Phase}: the old loop made its Hawsey exchange."
            );
        });
    }



    [Fact]
    public void A_new_game_waiting_for_the_same_seat_to_play_is_not_played_into_by_the_old_games_loop()
    {
        RunSystematicTest(async () =>
        {
            var service = NewSession(new ScriptedBidAi(eastBidsHawsey: false));
            await StartGameWithSouthHavingLedAsync(service);

            var oldLoop = service.AdvanceAiPlaysAsync();
            var restart = Task.Run(() => StartGameWithSouthHavingLedAsync(service));

            await Task.WhenAll(oldLoop, restart);

            // South's lead is the only card on the new game's table.
            var state = service.CurrentState!;
            Assert.True
            (
                state is { Phase: GamePhase.TrickPlay, CompletedTricks.Count: 0, CurrentTrick.Plays.Count: 1 },
                $"The new game is in {state.Phase} with {state.NextToAct} to act: the old loop played a card into it."
            );
        });
    }



    [Fact]
    public void A_new_game_while_AdvanceAsync_runs_the_AI_seats_gets_no_move_from_the_old_games_loop()
    {
        RunSystematicTest(async () =>
        {
            // East bids Hawsey, names trump, makes the exchange and leads, so the old
            // loop goes through four phases, each with a pause, before it needs South.
            var service = NewSession(new ScriptedBidAi(eastBidsHawsey: true));
            service.StartNewGame();

            var oldLoop = service.AdvanceAsync();
            var restart = Task.Run(() => service.StartNewGame());

            await Task.WhenAll(oldLoop, restart);

            Assert.Empty(service.Bids);
            Assert.Equal(GamePhase.Bidding, service.CurrentState!.Phase);
        });
    }



    [Fact]
    public void Two_loops_never_both_drive_the_same_game()
    {
        RunSystematicTest(async () =>
        {
            // The proxy is both types, but only at run time, so it is held as an object first.
            object proxy = DispatchProxy.Create<IPlayerStrategy, LoopWatchingAi>();
            var strategy = (IPlayerStrategy)proxy;
            var ai = (LoopWatchingAi)proxy;
            var service = NewSession(strategy);
            service.StartNewGame();

            // Unlike the scenarios above, the first loop is started by Task.Run, so the New
            // Game can land anywhere in it, also between AdvanceAsync's own check and the
            // bidding step it calls. Either loop can be the newest, since the first may only
            // get going after the second has started.
            var firstLoop = Task.Run(async () =>
            {
                ai.CurrentLoop.Value = 1;
                await service.AdvanceAsync();
            });
            var restart = Task.Run(async () =>
            {
                ai.CurrentLoop.Value = 2;
                service.StartNewGame();
                var newLoop = service.AdvanceAsync();
                ai.SecondLoopStarted = true;
                return await newLoop;
            });

            await Task.WhenAll(firstLoop, restart);

            // A bid by the first loop means it is the newest, so the second must have stopped.
            Assert.True
            (
                ai.LateBidsByFirstLoop == 0 || await restart == WaitingFor.Nothing,
                "The first loop bid while the second one was driving the game."
            );
        });
    }



    /// <summary>
    /// Passes every decision to <see cref="SimpleAiStrategy"/> and counts those the first loop
    /// asks for after the second has started. Only bids are asked for, since each loop stops at
    /// the human's bid. The session asks under its lock, so the count is exact.
    /// </summary>
    internal class LoopWatchingAi : DispatchProxy
    {
        private readonly SimpleAiStrategy _ai = new();



        /// <summary>Which loop is running; it flows into that loop's continuations.</summary>
        public AsyncLocal<int> CurrentLoop { get; } = new();



        public bool SecondLoopStarted { get; set; }



        public int LateBidsByFirstLoop { get; private set; }



        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            LateBidsByFirstLoop += SecondLoopStarted && CurrentLoop.Value == 1 ? 1 : 0;
            return targetMethod!.Invoke(_ai, args);
        }
    }



    [Fact]
    public void AdvanceAsync_when_a_whole_game_runs_reports_every_trick_winner_and_game_over_once()
    {
        RunSystematicTest(async () =>
        {
            var service = NewSession();
            var wrongTrickWinners = 0;
            var gameOverWinners = new List<Team>();

            // Each event is raised right after the transition that caused it, so the
            // reported winner must be the winner of the trick the state just recorded.
            service.TrickCompleted += (_, e) =>
            {
                var tricks = service.CurrentState!.CompletedTricks;
                wrongTrickWinners += tricks.Count == 0 || tricks[tricks.Count - 1].Winner != e.Winner ? 1 : 0;
            };
            service.GameOver += (_, e) => gameOverWinners.Add(e.Winner);

            // A whole game is far longer than the other scenarios: the longest of some 450
            // measured games took about 11,300 scheduling steps. The bound below allows a
            // fair path 200,000, so a game is only cut off (which fails the test) if it
            // runs many times longer than any seen.
            service.StartNewGame();
            await PlayToGameOverAsync(service);

            var state = service.CurrentState!;
            Assert.Equal(0, wrongTrickWinners);
            var winner = Assert.Single(gameOverWinners);
            var winnerScore = winner == Team.NorthSouth ? state.NorthSouthScore : state.EastWestScore;
            Assert.True(winnerScore >= state.Rules.PointsToWin, $"{winner} was announced with {winnerScore} points.");
        }, costFactor: 20, maxSchedulingSteps: 20_000);
    }



    /// <summary>
    /// Runs <see cref="GameSession.AdvanceAsync"/>, the loop every UI runs, and gives it
    /// what it waits for (passes every bid, names hearts, taps two cards at once on
    /// every turn to play, deals the next round) until the game is over.
    /// </summary>
    private static async Task PlayToGameOverAsync(GameSession service)
    {
        var steps = 0;

        while (true)
        {
            Assert.True(++steps <= 5000, "The game did not finish.");
            var waitingFor = await service.AdvanceAsync();

            switch (waitingFor)
            {
                case WaitingFor.GameOver:
                    return;
                case WaitingFor.HumanBid:
                    service.PlaceHumanBid(BidAction.PassBid.Instance);
                    break;
                case WaitingFor.HumanCard:
                    // Two taps racing each other on every human turn, so each
                    // iteration explores a different order of them. One card is
                    // played, or two when the first tap wins the trick and the
                    // second then leads the next: both are legal moves.
                    await TapTwoCardsAtOnceAsync(service);
                    break;
                default:
                    // A scored round, or South stuck as dealer and asked for trump,
                    // which some games never reach. Each call does nothing in the
                    // other case, so no line here depends on the deal or the schedule.
                    // (No Hawsey exchange: the AI never bids Hawsey and South always
                    // passes.)
                    Assert.True(waitingFor is WaitingFor.NextRound or WaitingFor.HumanTrump, $"Unexpected wait: {waitingFor}.");
                    service.SelectTrump(Suit.Hearts);
                    service.StartNextRound();
                    break;
            }
        }
    }



    private static Task TapTwoCardsAtOnceAsync(GameSession service)
    {
        var legal = service.CurrentState!.GetLegalPlays();
        var lowest = legal[0];
        var highest = legal[legal.Count - 1];
        var first = Task.Run(() => service.PlayHumanCard(lowest));
        var second = Task.Run(() => service.PlayHumanCard(highest));

        return Task.WhenAll(first, second);
    }



    /// <summary>
    /// AI seats whose bidding is the same in every game, so two games can be brought to
    /// the same phase with the same seat to act: every seat passes, or East bids Hawsey.
    /// The rest is <see cref="SimpleAiStrategy"/>'s play.
    /// </summary>
    private sealed class ScriptedBidAi : IPlayerStrategy
    {
        private readonly SimpleAiStrategy _ai = new();
        private readonly bool _eastBidsHawsey;



        public ScriptedBidAi(bool eastBidsHawsey)
        {
            _eastBidsHawsey = eastBidsHawsey;
        }



        public BidAction DecideBid(GameState state, PlayerPosition player) =>
            _eastBidsHawsey && player == PlayerPosition.East ? BidAction.HawseyBid.Instance : BidAction.PassBid.Instance;



        public Suit? DecideTrump(GameState state, PlayerPosition player) => _ai.DecideTrump(state, player);



        public Card DecidePlay(GameState state, PlayerPosition player) => _ai.DecidePlay(state, player);



        public void DecideHawseyExchange(GameState state, PlayerPosition bidder, out Card[] cardsToDiscard, out Card[] cardsFromPartner) =>
            _ai.DecideHawseyExchange(state, bidder, out cardsToDiscard, out cardsFromPartner);
    }
}
