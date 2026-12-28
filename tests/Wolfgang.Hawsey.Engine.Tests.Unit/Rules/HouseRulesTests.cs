using System;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.Engine.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.Engine.Tests.Unit.Rules;

public class HouseRulesTests
{
    [Fact]
    public void Default_when_read_has_the_expected_values()
    {
        var rules = HouseRules.Default;

        Assert.True(rules.MustBeat);
        Assert.False(rules.MustTrump);
        Assert.Equal(6, rules.MinimumBid);
        Assert.Equal(62, rules.PointsToWin);
    }



    [Fact]
    public void Init_when_properties_are_set_overrides_the_defaults()
    {
        var rules = new HouseRules
        {
            MustBeat = false,
            MustTrump = true,
            MinimumBid = 7,
            PointsToWin = 100
        };

        Assert.False(rules.MustBeat);
        Assert.True(rules.MustTrump);
        Assert.Equal(7, rules.MinimumBid);
        Assert.Equal(100, rules.PointsToWin);
    }



    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(GameState.MaximumBid + 1)]
    public void MinimumBid_when_out_of_range_throws(int minimumBid)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new HouseRules { MinimumBid = minimumBid });

        // An init accessor's parameter is "value", as for any .NET property setter.
        Assert.Equal("value", ex.ParamName);
        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Theory]
    [InlineData(1)]
    [InlineData(GameState.MaximumBid)]
    public void MinimumBid_at_a_bound_is_accepted(int minimumBid)
    {
        Assert.Equal(minimumBid, new HouseRules { MinimumBid = minimumBid }.MinimumBid);
    }



    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void PointsToWin_when_below_one_throws(int pointsToWin)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new HouseRules { PointsToWin = pointsToWin });

        Assert.Equal("value", ex.ParamName);
        ExceptionMessageAssert.HasOwnMessage(ex);
    }



    [Fact]
    public void PointsToWin_when_one_accepts_it()
    {
        Assert.Equal(1, new HouseRules { PointsToWin = 1 }.PointsToWin);
    }
}
