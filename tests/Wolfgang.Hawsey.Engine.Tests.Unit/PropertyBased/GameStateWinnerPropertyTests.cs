using System;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Players;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.PropertyBased;

/// <summary>
/// <see cref="GameState.Winner"/> for generated deals and targets. In this namespace so
/// the weekly fuzz run, which selects by it, gives the rule its long run.
/// </summary>
public class GameStateWinnerPropertyTests
{
    private static GameState PlayFirstRound(int seed, int pointsToWin) =>
        RoundDriver.PlayOneRound
        (
            new GameEngine().StartGame(new HouseRules { PointsToWin = pointsToWin }, PlayerPosition.North, new Random(seed)),
            new TestPlayerStrategy()
        );



    [FuzzProperty]
    public void Winner_follows_the_points_to_win_rule(int seed, int target)
    {
        var state = PlayFirstRound(seed, pointsToWin: 1 + Math.Abs(target % 30));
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
