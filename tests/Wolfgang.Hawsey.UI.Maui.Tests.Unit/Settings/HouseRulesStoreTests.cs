using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.UI.Maui.Settings;
using Wolfgang.Hawsey.UI.Maui.Tests.Unit.Helpers;

namespace Wolfgang.Hawsey.UI.Maui.Tests.Unit.Settings;

/// <summary>
/// Saving and loading the house rules against preferences in memory.
/// </summary>
public class HouseRulesStoreTests
{
    private const string MustBeat = "HouseRules.MustBeat";
    private const string MustTrump = "HouseRules.MustTrump";
    private const string MinimumBid = "HouseRules.MinimumBid";
    private const string PointsToWin = "HouseRules.PointsToWin";

    private readonly InMemoryPreferences _preferences = new();
    private readonly HouseRulesStore _store;



    public HouseRulesStoreTests()
    {
        _store = new HouseRulesStore(_preferences);
    }



    private bool SaveOtherRules() =>
        _store.Save(new HouseRules { MustBeat = false, MustTrump = true, MinimumBid = 8, PointsToWin = 30 });



    private void AssertLoads(bool mustBeat, bool mustTrump, int minimumBid, int pointsToWin)
    {
        var rules = _store.Load();

        Assert.Equal
        (
            (mustBeat, mustTrump, minimumBid, pointsToWin),
            (rules.MustBeat, rules.MustTrump, rules.MinimumBid, rules.PointsToWin)
        );
    }



    [Fact]
    public void Saved_rules_come_back_when_loaded()
    {
        Assert.True(SaveOtherRules());

        Assert.All([MustBeat, MustTrump, MinimumBid, PointsToWin], key => Assert.True(_preferences.ContainsKey(key)));
        AssertLoads(false, true, 8, 30);
    }



    [Fact]
    public void Without_saved_rules_the_defaults_are_loaded()
    {
        AssertLoads(true, false, 6, 62);

        SaveOtherRules();
        _preferences.Clear();

        AssertLoads(true, false, 6, 62);
    }



    [Theory]
    [InlineData(MustBeat, true, true, 8, 30)]
    [InlineData(MustTrump, false, false, 8, 30)]
    [InlineData(MinimumBid, false, true, 6, 30)]
    [InlineData(PointsToWin, false, true, 8, 62)]
    public void A_missing_or_unreadable_setting_gets_its_default_and_the_others_are_kept
    (
        string key,
        bool mustBeat,
        bool mustTrump,
        int minimumBid,
        int pointsToWin
    )
    {
        SaveOtherRules();

        _preferences.Remove(key);
        AssertLoads(mustBeat, mustTrump, minimumBid, pointsToWin);

        _preferences.Set(key, "another type");
        AssertLoads(mustBeat, mustTrump, minimumBid, pointsToWin);
    }



    [Theory]
    [InlineData(MinimumBid, 0, 6, 30)]
    [InlineData(MinimumBid, 12, 6, 30)]
    [InlineData(PointsToWin, 0, 8, 62)]
    [InlineData(PointsToWin, -5, 8, 62)]
    public void A_number_the_engine_would_refuse_gets_its_default(string key, int saved, int minimumBid, int pointsToWin)
    {
        SaveOtherRules();
        _preferences.Set(key, saved);

        AssertLoads(false, true, minimumBid, pointsToWin);
    }



    [Fact]
    public void When_the_preferences_cannot_be_used_the_defaults_are_loaded_and_saving_reports_it()
    {
        _preferences.IsBroken = true;

        AssertLoads(true, false, 6, 62);
        Assert.False(SaveOtherRules());
    }



    [Fact]
    public void Missing_arguments_throw()
    {
        Assert.Equal("preferences", Assert.Throws<ArgumentNullException>(() => new HouseRulesStore(null!)).ParamName);
        Assert.Equal("rules", Assert.Throws<ArgumentNullException>(() => _store.Save(null!)).ParamName);
    }
}
