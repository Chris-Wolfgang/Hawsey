using Microsoft.JSInterop;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.UI.Shared.Settings;

namespace Wolfgang.Hawsey.UI.Shared.Tests.Unit.Settings;

/// <summary>
/// Saving and loading the house rules against a stand-in for the browser's storage.
/// </summary>
public sealed class HouseRulesStoreTests : BunitContext
{
    private const string Key = "hawsey.house-rules";

    private HouseRulesStore Store => new(JSInterop.JSRuntime);



    private Task<HouseRules> LoadAsync(string? saved)
    {
        JSInterop.Setup<string?>("localStorage.getItem", Key).SetResult(saved);

        return Store.LoadAsync();
    }



    private static void AssertRules(bool mustBeat, bool mustTrump, int minimumBid, int pointsToWin, HouseRules actual) =>
        Assert.Equal
        (
            (mustBeat, mustTrump, minimumBid, pointsToWin),
            (actual.MustBeat, actual.MustTrump, actual.MinimumBid, actual.PointsToWin)
        );



    [Fact]
    public async Task Saved_rules_come_back_when_loaded()
    {
        var save = JSInterop.SetupVoid("localStorage.setItem", _ => true).SetVoidResult();

        var stored = await Store.SaveAsync(new HouseRules { MustBeat = false, MustTrump = true, MinimumBid = 7, PointsToWin = 100 });

        Assert.True(stored);
        var arguments = Assert.Single(save.Invocations).Arguments;
        Assert.Equal(Key, arguments[0]);
        AssertRules(false, true, 7, 100, await LoadAsync((string?)arguments[1]));
    }



    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("[1, 2]")]
    [InlineData("{}")]
    public async Task Without_usable_saved_rules_the_defaults_are_loaded(string? saved)
    {
        AssertRules(true, false, 6, 62, await LoadAsync(saved));
    }



    [Theory]
    [InlineData("""{"mustTrump":true,"minimumBid":8,"pointsToWin":30}""", true, true, 8, 30)]
    [InlineData("""{"mustBeat":"no","mustTrump":true,"minimumBid":8,"pointsToWin":30}""", true, true, 8, 30)]
    [InlineData("""{"mustBeat":false,"mustTrump":1,"minimumBid":8,"pointsToWin":30}""", false, false, 8, 30)]
    [InlineData("""{"mustBeat":false,"mustTrump":true,"minimumBid":0,"pointsToWin":30}""", false, true, 6, 30)]
    [InlineData("""{"mustBeat":false,"mustTrump":true,"minimumBid":12,"pointsToWin":30}""", false, true, 6, 30)]
    [InlineData("""{"mustBeat":false,"mustTrump":true,"minimumBid":"8","pointsToWin":30}""", false, true, 6, 30)]
    [InlineData("""{"mustBeat":false,"mustTrump":true,"minimumBid":8,"pointsToWin":0}""", false, true, 8, 62)]
    [InlineData("""{"mustBeat":false,"mustTrump":true,"minimumBid":8,"pointsToWin":1.5}""", false, true, 8, 62)]
    [InlineData("""{"mustBeat":false,"mustTrump":true,"minimumBid":8}""", false, true, 8, 62)]
    public async Task A_missing_or_invalid_setting_gets_its_default_and_the_others_are_kept
    (
        string saved,
        bool mustBeat,
        bool mustTrump,
        int minimumBid,
        int pointsToWin
    )
    {
        AssertRules(mustBeat, mustTrump, minimumBid, pointsToWin, await LoadAsync(saved));
    }



    [Fact]
    public async Task When_storage_cannot_be_read_the_defaults_are_loaded()
    {
        JSInterop.Setup<string?>("localStorage.getItem", Key).SetException(new JSException("SecurityError"));

        AssertRules(true, false, 6, 62, await Store.LoadAsync());
    }



    [Fact]
    public async Task When_storage_refuses_the_rules_saving_reports_it()
    {
        JSInterop.SetupVoid("localStorage.setItem", _ => true).SetException(new JSException("QuotaExceededError"));

        Assert.False(await Store.SaveAsync(HouseRules.Default));
    }



    [Fact]
    public async Task Saving_no_rules_throws()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Store.SaveAsync(null!));
    }
}
