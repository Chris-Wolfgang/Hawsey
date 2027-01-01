using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Cards;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Game;

/// <summary>
/// How long a finished trick stays on the table before the game moves on.
/// </summary>
public class GameSessionTrickPauseTests
{
    private const int TrickPause = 800;



    [Fact]
    public async Task Every_finished_trick_shows_once_for_the_same_time_whoever_finished_it()
    {
        // One list of pauses per finished trick: those between it and the next one.
        var pausesAfterTrick = new List<List<int>>();
        var session = TestGameSessions.RecordingPauses(milliseconds => pausesAfterTrick.LastOrDefault()?.Add(milliseconds));
        var finishedByHuman = 0;
        session.TrickCompleted += (_, _) =>
        {
            pausesAfterTrick.Add(new List<int>());
            finishedByHuman += TestGameSessions.HumanFinishedLastTrick(session) ? 1 : 0;
        };
        session.StartNewGame();
        WaitingFor waiting;

        while ((waiting = await session.AdvanceAsync()) != WaitingFor.GameOver)
        {
            Assert.True(pausesAfterTrick.Count < 5_000, "The game did not finish.");
            var state = session.CurrentState!;

            switch (waiting)
            {
                case WaitingFor.HumanBid:
                    // A stuck dealer bids the minimum, as the UI offers. (The session
                    // would also take a pass, and turn it into the stuck bid.)
                    session.PlaceHumanBid
                    (
                        state.IsNextBidderStuck ? new BidAction.NumberBid(state.MinimumLegalBid) : BidAction.PassBid.Instance
                    );
                    break;

                case WaitingFor.HumanTrump:
                    session.SelectTrump(Suit.Spades);
                    break;

                case WaitingFor.NextRound:
                    session.StartNextRound();
                    break;

                default:
                    session.PlayHumanCard(state.GetLegalPlays()[0]);
                    break;
            }
        }

        Assert.InRange(finishedByHuman, 1, pausesAfterTrick.Count - 1);
        Assert.All(pausesAfterTrick, pauses =>
        {
            Assert.Equal(TrickPause, pauses[0]);
            Assert.DoesNotContain(TrickPause, pauses.Skip(1));
        });
    }



    [Fact]
    public async Task The_last_trick_of_a_round_shows_before_the_round_ends_when_the_human_finishes_it()
    {
        // The deal matters: with this seed everyone passes, North names trump and the human
        // plays the last card of the round.
        var pausesSinceTheLastTrick = new List<int>();
        var session = TestGameSessions.RecordingPauses(pausesSinceTheLastTrick.Add, seed: 3);
        var finishedByHuman = false;
        session.TrickCompleted += (_, _) =>
        {
            if (session.CurrentState!.Phase == GamePhase.RoundScoring)
            {
                finishedByHuman = TestGameSessions.HumanFinishedLastTrick(session);
                pausesSinceTheLastTrick.Clear();
            }
        };
        session.StartNewGame(new HouseRules { PointsToWin = 100 });
        WaitingFor waiting;

        while ((waiting = await session.AdvanceAsync()) != WaitingFor.NextRound)
        {
            var played = waiting == WaitingFor.HumanBid
                ? session.PlaceHumanBid(BidAction.PassBid.Instance)
                : session.PlayHumanCard(session.CurrentState!.GetLegalPlays()[0]);

            Assert.True(played, $"The human's move was refused while waiting for {waiting}.");
        }

        Assert.True(finishedByHuman, "The deal should let the human finish the last trick.");
        Assert.Equal(TrickPause, Assert.Single(pausesSinceTheLastTrick));
    }



    [Fact]
    public async Task The_last_trick_of_a_round_shows_before_the_round_is_announced_when_an_AI_seat_finishes_it()
    {
        // The deal matters: with this seed everyone passes, North names trump and an AI seat
        // plays the last card of the round.
        var sinceTheLastTrick = new List<string>();
        var session = TestGameSessions.RecordingPauses(milliseconds => sinceTheLastTrick.Add($"{milliseconds} ms pause"), seed: 1);
        var finishedByHuman = true;
        session.TrickCompleted += (_, _) =>
        {
            if (session.CurrentState!.Phase == GamePhase.RoundScoring)
            {
                finishedByHuman = TestGameSessions.HumanFinishedLastTrick(session);
                sinceTheLastTrick.Clear();
            }
        };
        session.RoundCompleted += (_, _) => sinceTheLastTrick.Add("round completed");
        session.StartNewGame(new HouseRules { PointsToWin = 100 });
        WaitingFor waiting;

        while ((waiting = await session.AdvanceAsync()) != WaitingFor.NextRound)
        {
            var played = waiting == WaitingFor.HumanBid
                ? session.PlaceHumanBid(BidAction.PassBid.Instance)
                : session.PlayHumanCard(session.CurrentState!.GetLegalPlays()[0]);

            Assert.True(played, $"The human's move was refused while waiting for {waiting}.");
        }

        Assert.False(finishedByHuman, "The deal should let an AI seat finish the last trick.");
        Assert.Equal([$"{TrickPause} ms pause", "round completed"], sinceTheLastTrick);
    }



    [Fact]
    public async Task A_trick_the_human_finishes_shows_before_AdvanceAiPlaysAsync_plays_on()
    {
        // The UI's loop is AdvanceAsync; a caller that drives the steps itself gets the same pause.
        var pausesSinceTheLastTrick = new List<int>();
        var session = TestGameSessions.RecordingPauses(pausesSinceTheLastTrick.Add);
        var finishedByHuman = false;
        session.TrickCompleted += (_, _) =>
        {
            finishedByHuman = TestGameSessions.HumanFinishedLastTrick(session);
            pausesSinceTheLastTrick.Clear();
        };
        session.StartNewGame();
        Assert.True(await session.AdvanceAiBiddingAsync());
        Assert.True(session.PlaceHumanBid(BidAction.PassBid.Instance));
        Assert.False(await session.AdvanceAiBiddingAsync());
        Assert.False(await session.HandleTrumpSelectionAsync());

        while (!finishedByHuman)
        {
            Assert.True(await session.AdvanceAiPlaysAsync(), "The deal should let the human finish a trick.");
            Assert.True(session.PlayHumanCard(session.CurrentState!.GetLegalPlays()[0]));
        }

        Assert.Empty(pausesSinceTheLastTrick);

        await session.AdvanceAiPlaysAsync();

        Assert.Equal(TrickPause, pausesSinceTheLastTrick[0]);
    }
}
