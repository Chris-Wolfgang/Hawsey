using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.UI.Maui.Tests.Unit.Helpers;
using Wolfgang.Hawsey.UI.Maui.ViewModels;

namespace Wolfgang.Hawsey.UI.Maui.Tests.Unit.ViewModels;

/// <summary>
/// Choosing house rules: what the panel shows, what is saved, and which rules the next
/// game is played by.
/// </summary>
public class HouseRulesViewModelTests
{
    private readonly InMemoryPreferences _preferences = new();
    private readonly GameSession _session = TestGameSessions.Unpaced();
    private readonly HouseRulesViewModel _panel;
    private readonly GameViewModel _game;



    public HouseRulesViewModelTests()
    {
        _panel = TestHouseRules.Create(_preferences);
        _game = new GameViewModel(_session, new ImmediateDispatcher(), _panel);
    }



    private (bool MustBeat, bool MustTrump, string MinimumBid, string PointsToWin) Shown =>
        (_panel.MustBeat, _panel.MustTrump, _panel.MinimumBidChoices[_panel.MinimumBidIndex], _panel.PointsToWin);



    private (bool MustBeat, bool MustTrump, int MinimumBid, int PointsToWin) Played
    {
        get
        {
            var rules = _session.CurrentState!.Rules;

            return (rules.MustBeat, rules.MustTrump, rules.MinimumBid, rules.PointsToWin);
        }
    }



    private void SaveOtherRules()
    {
        _game.OpenHouseRulesCommand.Execute(null);
        _panel.MustBeat = false;
        _panel.MustTrump = true;
        _panel.MinimumBidIndex = 7;
        _panel.PointsToWin = "30";
        _panel.SaveCommand.Execute(null);
    }



    [Fact]
    public void The_panel_opens_on_the_default_rules_and_offers_every_minimum_bid()
    {
        Assert.False(_panel.IsVisible);

        _game.OpenHouseRulesCommand.Execute(null);

        Assert.True(_panel.IsVisible);
        Assert.Equal((true, false, "6", "62"), Shown);
        Assert.Equal(["1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11"], _panel.MinimumBidChoices);
        Assert.Equal("", _panel.Message);
    }



    [Fact]
    public void Saved_rules_close_the_panel_and_the_next_game_is_played_by_them()
    {
        SaveOtherRules();

        Assert.False(_panel.IsVisible);

        _game.NewGameCommand.Execute(null);

        Assert.Equal((false, true, 8, 30), Played);
        Assert.Equal("8", _game.BidOptions[0]);
    }



    [Fact]
    public void Saved_rules_are_still_there_when_the_app_is_opened_again()
    {
        SaveOtherRules();

        var reopened = TestHouseRules.Create(_preferences);
        reopened.Open(isGameInProgress: false);

        Assert.Equal((false, true, "8", "30"), (reopened.MustBeat, reopened.MustTrump, reopened.MinimumBidChoices[reopened.MinimumBidIndex], reopened.PointsToWin));
    }



    [Fact]
    public void Changing_the_rules_during_a_game_leaves_that_game_alone()
    {
        _game.OpenHouseRulesCommand.Execute(null);
        Assert.False(_panel.IsGameInProgress);
        _game.NewGameCommand.Execute(null);

        SaveOtherRules();

        Assert.True(_panel.IsGameInProgress);
        Assert.Equal((true, false, 6, 62), Played);

        _game.NewGameCommand.Execute(null);

        Assert.Equal((false, true, 8, 30), Played);
    }



    [Fact]
    public void Reset_shows_the_defaults_and_keeps_them_only_with_Save()
    {
        SaveOtherRules();
        _game.OpenHouseRulesCommand.Execute(null);

        _panel.ResetCommand.Execute(null);

        Assert.Equal((true, false, "6", "62"), Shown);
        Assert.Equal(30, _panel.Current.PointsToWin);

        _panel.SaveCommand.Execute(null);

        Assert.Equal(62, _panel.Current.PointsToWin);
    }



    [Fact]
    public void Closing_without_saving_keeps_the_old_rules()
    {
        _game.OpenHouseRulesCommand.Execute(null);
        _panel.PointsToWin = "30";

        _panel.CloseCommand.Execute(null);

        Assert.False(_panel.IsVisible);
        _game.OpenHouseRulesCommand.Execute(null);
        Assert.Equal("62", _panel.PointsToWin);
    }



    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("1.5")]
    [InlineData("99999999999")]
    public void Points_to_win_that_make_no_sense_cannot_be_saved(string points)
    {
        _game.OpenHouseRulesCommand.Execute(null);
        var changes = new List<string?>();
        _panel.PropertyChanged += (_, e) => changes.Add(e.PropertyName);

        _panel.PointsToWin = points;

        Assert.False(_panel.SaveCommand.CanExecute(null));
        Assert.Contains("whole number", _panel.Message, StringComparison.Ordinal);
        Assert.Contains(nameof(HouseRulesViewModel.Message), changes);

        _panel.SaveCommand.Execute(null);

        Assert.True(_panel.IsVisible);
        Assert.Equal(62, _panel.Current.PointsToWin);
    }



    [Fact]
    public void A_picker_without_a_selection_leaves_the_minimum_bid_alone()
    {
        _game.OpenHouseRulesCommand.Execute(null);

        _panel.MinimumBidIndex = -1;

        Assert.Equal(5, _panel.MinimumBidIndex);
    }



    [Fact]
    public void Rules_the_device_refuses_to_store_still_count_until_the_app_is_closed()
    {
        _preferences.IsBroken = true;

        SaveOtherRules();

        Assert.True(_panel.IsVisible);
        Assert.Contains("didn't let the game save", _panel.Message, StringComparison.Ordinal);

        _panel.CloseCommand.Execute(null);
        _game.NewGameCommand.Execute(null);

        Assert.Equal((false, true, 8, 30), Played);

        _game.OpenHouseRulesCommand.Execute(null);
        Assert.Equal("", _panel.Message);
    }



    [Fact]
    public void Missing_arguments_throw()
    {
        Assert.Equal("store", Assert.Throws<ArgumentNullException>(() => new HouseRulesViewModel(null!)).ParamName);
        Assert.Equal
        (
            "houseRules",
            Assert.Throws<ArgumentNullException>(() => new GameViewModel(_session, new ImmediateDispatcher(), null!)).ParamName
        );
    }
}
