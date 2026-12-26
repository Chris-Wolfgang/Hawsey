using System.Collections.Generic;
using System.Threading.Tasks;
using Wolfgang.Hawsey.Engine.Bidding;
using Wolfgang.Hawsey.Engine.Cards;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Game;

/// <summary>
/// Only the newest <see cref="GameSession.AdvanceAsync"/> call drives a game. The human can
/// play while the loop is still pausing on a won trick, and the UI then calls it again.
/// </summary>
public class GameSessionOneLoopTests
{
    [Fact]
    public async Task A_card_played_while_a_won_trick_still_shows_leaves_only_the_new_loop_running()
    {
        var session = TestGameSessions.Unpaced();
        session.StartNewGame();
        var newer = new List<Task<WaitingFor>>();
        var humanIsPlaying = false;

        // Raised at the start of the pause after a trick. When an AI's card gave the human
        // the trick, play the lead at once and start the next loop, as the UI does.
        session.TrickCompleted += (_, _) =>
        {
            if (!humanIsPlaying && newer.Count == 0 && session.IsHumanTurn)
            {
                Assert.True(session.PlayHumanCard(session.CurrentState!.GetLegalPlays()[0]));
                newer.Add(session.AdvanceAsync());
            }
        };

        var older = await session.AdvanceAsync();

        for (var step = 0; newer.Count == 0; step++)
        {
            Assert.True(step < 500, "No AI card gave the human a trick.");
            humanIsPlaying = true;
            Answer(session, session.CurrentState!, older);
            humanIsPlaying = false;
            older = await session.AdvanceAsync();
        }

        Assert.Equal(WaitingFor.Nothing, older);
        Assert.NotEqual(WaitingFor.Nothing, await Assert.Single(newer));
    }



    /// <summary>Makes the simplest legal move the session is waiting for.</summary>
    private static void Answer(GameSession session, GameState state, WaitingFor waiting)
    {
        switch (waiting)
        {
            case WaitingFor.HumanBid:
                // The stuck dealer may not pass.
                session.PlaceHumanBid(state.IsNextBidderStuck ? new BidAction.NumberBid(state.MinimumLegalBid) : BidAction.PassBid.Instance);
                break;

            case WaitingFor.HumanTrump:
                session.SelectTrump(Suit.Spades);
                break;

            case WaitingFor.HumanCard:
                session.PlayHumanCard(state.GetLegalPlays()[0]);
                break;

            default:
                session.StartNextRound();
                break;
        }
    }
}
