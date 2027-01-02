using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Game;

/// <summary>
/// A New Game started while an AI loop is paused must stop that loop: it may not
/// move, or announce a trick, round or game, into the new game. Some tests start an
/// AI step on a paced service (a pause of 400 ms or more) and start a New Game before
/// the pause can end; the others run unpaced and start the New Game from an event
/// handler as a trick completes. Each checks the old loop gives up. The Coyote tests
/// (Wolfgang.Hawsey.Engine.Tests.Concurrency) run a New Game against the pause before
/// an AI bid, trump call, Hawsey exchange and card under many task interleavings,
/// with the new game brought to the phase and seat the old loop is waiting for. They
/// do not cover the pause after a trick; these pin each guard directly.
/// </summary>
public class GameSessionNewGameDuringPauseTests
{
    private readonly GameSession _session = TestGameSessions.Paced();



    /// <summary>
    /// Everyone passes, so North (the dealer) is stuck and is next to name trump.
    /// </summary>
    private async Task ReachNorthNamingTrumpAsync()
    {
        _session.StartNewGame();
        Assert.True(await _session.AdvanceAiBiddingAsync());
        Assert.True(_session.PlaceHumanBid(BidAction.PassBid.Instance));
        Assert.False(await _session.AdvanceAiBiddingAsync());
        Assert.Equal(GamePhase.TrumpSelection, _session.CurrentState!.Phase);
        Assert.Equal(PlayerPosition.North, _session.CurrentState.NextToAct);
    }



    [Fact]
    public async Task AdvanceAiBiddingAsync_stops_when_a_new_game_starts_during_its_pause()
    {
        _session.StartNewGame();

        var bidding = _session.AdvanceAiBiddingAsync();
        Assert.False(bidding.IsCompleted, "The AI step should be paused.");
        _session.StartNewGame();

        Assert.False(await bidding);
        Assert.Equal(PlayerPosition.East, _session.CurrentState!.NextToAct);
    }



    [Fact]
    public async Task HandleTrumpSelectionAsync_stops_when_a_new_game_starts_during_its_pause()
    {
        await ReachNorthNamingTrumpAsync();

        var naming = _session.HandleTrumpSelectionAsync();
        Assert.False(naming.IsCompleted, "The AI step should be paused.");
        _session.StartNewGame();

        Assert.False(await naming);
        Assert.Equal(GamePhase.Bidding, _session.CurrentState!.Phase);
    }



    [Fact]
    public async Task AdvanceAiPlaysAsync_stops_when_a_new_game_starts_during_its_pause()
    {
        await ReachNorthNamingTrumpAsync();
        Assert.False(await _session.HandleTrumpSelectionAsync());

        var playing = _session.AdvanceAiPlaysAsync();
        Assert.False(playing.IsCompleted, "The AI step should be paused.");
        _session.StartNewGame();

        Assert.False(await playing);
        Assert.Equal(GamePhase.Bidding, _session.CurrentState!.Phase);
    }



    [Fact]
    public async Task AdvanceAiPlaysAsync_when_a_new_game_starts_in_the_trick_pause_plays_no_more_of_the_old_round()
    {
        await ReachNorthNamingTrumpAsync();
        Assert.False(await _session.HandleTrumpSelectionAsync());

        // North leads and East follows; then the human plays, and West completes
        // the trick. The New Game lands in the pause after that trick.
        Assert.True(await _session.AdvanceAiPlaysAsync());
        Assert.True(_session.PlayHumanCard(_session.CurrentState!.GetLegalPlays()[0]));

        var newGames = 0;
        _session.TrickCompleted += (_, _) =>
        {
            newGames++;
            _session.StartNewGame();
        };
        var rounds = 0;
        _session.RoundCompleted += (_, _) => rounds++;

        Assert.False(await _session.AdvanceAiPlaysAsync());

        Assert.Equal(1, newGames);
        Assert.Equal(0, rounds);
        Assert.Equal(GamePhase.Bidding, _session.CurrentState.Phase);
    }



    [Theory]
    [InlineData(100, GamePhase.RoundScoring)]
    [InlineData(1, GamePhase.GameOver)]
    public async Task A_new_game_in_the_pause_after_the_last_trick_is_not_told_the_old_round_or_game_ended(int pointsToWin, GamePhase oldGamePhase)
    {
        // Only the last trick ends a round or a game, so only there does the guard after
        // the pause decide anything. The deal matters: with this seed an AI seat completes
        // the last trick, so AdvanceAiPlaysAsync announces it, pauses and then checks. (A
        // trick the human completes is announced by PlayHumanCard, before any pause.)
        var session = TestGameSessions.Unpaced(seed: 1);
        var endedIn = new List<GamePhase>();
        var announcements = 0;
        session.TrickCompleted += (_, _) =>
        {
            if (session.CurrentState!.Phase != GamePhase.TrickPlay)
            {
                endedIn.Add(session.CurrentState.Phase);
                session.StartNewGame();
            }
        };
        session.RoundCompleted += (_, _) => announcements++;
        session.GameOver += (_, _) => announcements++;

        session.StartNewGame(new HouseRules { PointsToWin = pointsToWin });
        Assert.True(await session.AdvanceAiBiddingAsync());
        Assert.True(session.PlaceHumanBid(BidAction.PassBid.Instance));
        Assert.False(await session.AdvanceAiBiddingAsync());
        Assert.False(await session.HandleTrumpSelectionAsync());

        while (await session.AdvanceAiPlaysAsync())
        {
            Assert.True(session.PlayHumanCard(session.CurrentState!.GetLegalPlays()[0]));
        }

        Assert.Equal(oldGamePhase, Assert.Single(endedIn));
        Assert.Equal(0, announcements);
        Assert.Equal(GamePhase.Bidding, session.CurrentState!.Phase);
    }



    /// <summary>
    /// Everyone passes and North, stuck as dealer, names trump: <paramref name="session"/>
    /// is left at North's lead of the first trick.
    /// </summary>
    private static async Task ReachTheFirstLeadAsync(GameSession session, HouseRules rules)
    {
        session.StartNewGame(rules);
        Assert.True(await session.AdvanceAiBiddingAsync());
        Assert.True(session.PlaceHumanBid(BidAction.PassBid.Instance));
        Assert.False(await session.AdvanceAiBiddingAsync());
        Assert.False(await session.HandleTrumpSelectionAsync());
        Assert.Equal(GamePhase.TrickPlay, session.CurrentState!.Phase);
    }



    [Fact]
    public async Task A_new_game_started_as_an_AI_seat_completes_a_trick_is_not_told_who_won_the_old_trick()
    {
        // North leads and East follows; then the human plays, and West completes the
        // trick. The New Game comes from the StateChanged raised for West's card, before
        // the trick is announced.
        var session = TestGameSessions.Unpaced();
        await ReachTheFirstLeadAsync(session, HouseRules.Default);
        Assert.True(await session.AdvanceAiPlaysAsync());
        Assert.True(session.PlayHumanCard(session.CurrentState!.GetLegalPlays()[0]));

        var newGames = 0;
        session.StateChanged += (_, _) =>
        {
            if (session.CurrentState is { Phase: GamePhase.TrickPlay, CompletedTricks.Count: 1 })
            {
                newGames++;
                session.StartNewGame();
            }
        };
        var tricks = 0;
        session.TrickCompleted += (_, _) => tricks++;

        Assert.False(await session.AdvanceAiPlaysAsync());

        Assert.Equal(1, newGames);
        Assert.Equal(0, tricks);
        Assert.Equal(GamePhase.Bidding, session.CurrentState.Phase);
    }



    [Fact]
    public async Task A_new_game_started_as_the_human_completes_a_trick_is_not_told_who_won_the_old_trick()
    {
        var session = TestGameSessions.Unpaced();
        await ReachTheFirstLeadAsync(session, HouseRules.Default);

        var humanCompletesTheTrick = new StrongBox<bool>();
        var newGames = 0;
        session.StateChanged += (_, _) =>
        {
            if (humanCompletesTheTrick.Value && newGames == 0)
            {
                newGames++;
                session.StartNewGame();
            }
        };
        var tricks = 0;
        session.TrickCompleted += (_, _) => tricks++;

        // Play on until the human is the last to play to a trick; the New Game comes
        // from the StateChanged raised for that card, before the trick is announced.
        while (!humanCompletesTheTrick.Value && await session.AdvanceAiPlaysAsync())
        {
            humanCompletesTheTrick.Value = session.CurrentState!.CurrentTrick is { Plays.Count: 3 };
            var tricksBefore = tricks;

            Assert.True(session.PlayHumanCard(session.CurrentState.GetLegalPlays()[0]));

            if (humanCompletesTheTrick.Value)
            {
                Assert.Equal(tricksBefore, tricks);
            }
        }

        Assert.True(humanCompletesTheTrick.Value, "The deal should let the human complete a trick.");
        Assert.Equal(1, newGames);
        Assert.Equal(GamePhase.Bidding, session.CurrentState!.Phase);
    }



    [Theory]
    [InlineData(100, GamePhase.RoundScoring)]
    [InlineData(1, GamePhase.GameOver)]
    public async Task A_new_game_started_when_the_human_wins_the_last_trick_is_not_told_the_old_round_or_game_ended(int pointsToWin, GamePhase oldGamePhase)
    {
        // PlayHumanCard announces the trick without a pause; the round or game end waits
        // for the trick's pause, which the next AdvanceAsync or AdvanceAiPlaysAsync call
        // makes. A New Game started from the trick's announcement leaves nothing to show,
        // so the old round or game is never announced. The deal matters: with this seed
        // the human completes the last trick.
        var session = TestGameSessions.Unpaced(seed: 3);
        var humanIsPlaying = new StrongBox<bool>();
        var endedIn = new List<GamePhase>();
        var endedByTheHuman = false;
        var announcements = 0;
        session.TrickCompleted += (_, _) =>
        {
            if (session.CurrentState!.Phase != GamePhase.TrickPlay)
            {
                endedIn.Add(session.CurrentState.Phase);
                endedByTheHuman = humanIsPlaying.Value;
                session.StartNewGame();
            }
        };
        session.RoundCompleted += (_, _) => announcements++;
        session.GameOver += (_, _) => announcements++;

        await ReachTheFirstLeadAsync(session, new HouseRules { PointsToWin = pointsToWin });

        while (await session.AdvanceAiPlaysAsync())
        {
            humanIsPlaying.Value = true;
            Assert.True(session.PlayHumanCard(session.CurrentState!.GetLegalPlays()[0]));
            humanIsPlaying.Value = false;
        }

        Assert.Equal(oldGamePhase, Assert.Single(endedIn));
        Assert.True(endedByTheHuman, "The deal should let the human complete the last trick.");
        Assert.Equal(0, announcements);
        Assert.Equal(GamePhase.Bidding, session.CurrentState!.Phase);
    }



    [Fact]
    public async Task HandleHawseyExchangeAsync_stops_when_a_new_game_starts_during_its_pause()
    {
        // East calls Hawsey (injected strategy) and names trump; the New Game lands in
        // the pause before East's exchange.
        var session = TestGameSessions.Paced(ai: new TestPlayerStrategy(new Queue<BidAction>([BidAction.HawseyBid.Instance])));
        session.StartNewGame();
        Assert.False(await session.AdvanceAiBiddingAsync());
        Assert.False(await session.HandleTrumpSelectionAsync());
        Assert.Equal(GamePhase.HawseyExchange, session.CurrentState!.Phase);

        var exchanging = session.HandleHawseyExchangeAsync();
        Assert.False(exchanging.IsCompleted, "The AI step should be paused.");
        session.StartNewGame(HouseRules.Default);

        Assert.False(await exchanging);
        Assert.Equal(GamePhase.Bidding, session.CurrentState.Phase);
    }
}
