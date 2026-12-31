using System;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.PropertyBased;

/// <summary>
/// <see cref="GameState.Winner"/> for generated deals, dealers and targets. In this
/// namespace so the weekly fuzz run, which selects by it, gives the rule its long run.
/// </summary>
/// <remarks>
/// Every seat passes, so the dealer is stuck with the bid: the generated dealer is what
/// makes East/West the bidding team in half the cases. With one fixed dealer the
/// bidding-team rule (both teams reach the target in one round) can't be told from
/// "that dealer's team first".
/// </remarks>
public class GameStateWinnerPropertyTests
{
    private static readonly PlayerPosition[] Dealers =
        [PlayerPosition.North, PlayerPosition.East, PlayerPosition.South, PlayerPosition.West];



    private static GameState PlayFirstRound(int seed, int dealer, int pointsToWin) =>
        RoundDriver.PlayOneRound
        (
            new GameEngine().StartGame
            (
                new HouseRules { PointsToWin = pointsToWin },
                Dealers[Math.Abs(dealer % Dealers.Length)],
                new Random(seed)
            ),
            new TestPlayerStrategy()
        );



    [FuzzProperty]
    public void Winner_follows_the_points_to_win_rule(int seed, int dealer, int target)
    {
        var state = PlayFirstRound(seed, dealer, pointsToWin: 1 + Math.Abs(target % 30));
        var northSouth = state.NorthSouthScore >= state.Rules.PointsToWin;
        var eastWest = state.EastWestScore >= state.Rules.PointsToWin;

        Team? expected = (northSouth, eastWest) switch
        {
            (true, true) => state.BiddingResult!.Winner.GetTeam(),
            (true, false) => Team.NorthSouth,
            (false, true) => Team.EastWest,
            _ => null,
        };

        Assert.Equal(expected, state.Winner);
    }
}
