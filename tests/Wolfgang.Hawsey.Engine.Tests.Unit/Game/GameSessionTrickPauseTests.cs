using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Cards;
using Wolfgang.Hawsey.Engine.Game;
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
        var humanIsPlaying = false;
        var finishedByHuman = 0;
        session.TrickCompleted += (_, _) =>
        {
            pausesAfterTrick.Add(new List<int>());
            finishedByHuman += humanIsPlaying ? 1 : 0;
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
                    // The stuck dealer may not pass.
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
                    humanIsPlaying = true;
                    session.PlayHumanCard(state.GetLegalPlays()[0]);
                    humanIsPlaying = false;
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
}
