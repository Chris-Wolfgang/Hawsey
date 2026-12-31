using AngleSharp.Dom;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.UI.Shared.Settings;
using IndexPage = Wolfgang.Hawsey.UI.Shared.Pages.Index;

namespace Wolfgang.Hawsey.UI.Shared.Tests.Unit.Pages;

/// <summary>
/// Choosing house rules on the game page: what the player sees, what is saved, and which
/// rules the next game is played by.
/// </summary>
public sealed class HouseRulesTests : BunitContext
{
    private const string NewGame = "☰ NEW GAME";
    private const string HouseRules = "House rules";
    private const string Dialog = ".house-rules";
    private const string Message = "#house-rules-message";

    private readonly GameSession _session = new(aiPacing: false, randomFactory: () => new Random(42), aiStrategy: new ScriptedAi());
    private readonly JSRuntimeInvocationHandler _save;



    public HouseRulesTests()
    {
        Services.AddSingleton(_session);
        Services.AddScoped<HouseRulesStore>();
        _save = JSInterop.SetupVoid("localStorage.setItem", _ => true);
        _save.SetVoidResult();
    }



    private IRenderedComponent<IndexPage> RenderPage(string? saved = null)
    {
        JSInterop.Setup<string?>("localStorage.getItem", _ => true).SetResult(saved);

        return Render<IndexPage>();
    }



    private static IElement Button(IRenderedComponent<IndexPage> page, string text) =>
        page
            .FindAll("button")
            .Single(b => string.Equals(b.TextContent.Trim(), text, StringComparison.Ordinal));



    private static (bool MustBeat, bool MustTrump, string? MinimumBid, string? PointsToWin) Shown(IRenderedComponent<IndexPage> page) =>
    (
        page.Find("#must-beat").HasAttribute("checked"),
        page.Find("#must-trump").HasAttribute("checked"),
        page.Find("#minimum-bid").GetAttribute("value"),
        page.Find("#points-to-win").GetAttribute("value")
    );



    [Fact]
    public void The_dialog_shows_the_saved_rules()
    {
        var page = RenderPage("""{"mustBeat":false,"mustTrump":true,"minimumBid":8,"pointsToWin":30}""");

        Button(page, HouseRules).Click();

        Assert.Equal((false, true, "8", "30"), Shown(page));
    }



    [Fact]
    public void Saved_rules_are_stored_and_the_next_game_is_played_by_them()
    {
        var page = RenderPage();
        Button(page, HouseRules).Click();

        page.Find("#must-beat").Change(false);
        page.Find("#must-trump").Change(true);
        page.Find("#minimum-bid").Change("8");
        page.Find("#points-to-win").Input("30");
        Button(page, "Save").Click();

        Assert.Empty(page.FindAll(Dialog));
        Assert.Equal
        (
            """{"mustBeat":false,"mustTrump":true,"minimumBid":8,"pointsToWin":30}""",
            Assert.Single(_save.Invocations).Arguments[1]
        );

        Button(page, NewGame).Click();

        var rules = _session.CurrentState!.Rules;
        Assert.Equal((false, true, 8, 30), (rules.MustBeat, rules.MustTrump, rules.MinimumBid, rules.PointsToWin));
        Assert.NotNull(Button(page, "Bid 8"));
    }



    [Fact]
    public void A_new_game_after_a_refresh_uses_the_saved_rules()
    {
        var page = RenderPage("""{"mustBeat":false,"mustTrump":true,"minimumBid":8,"pointsToWin":30}""");

        Button(page, NewGame).Click();

        var rules = _session.CurrentState!.Rules;
        Assert.Equal((false, true, 8, 30), (rules.MustBeat, rules.MustTrump, rules.MinimumBid, rules.PointsToWin));
    }



    [Fact]
    public void Changing_the_rules_during_a_game_leaves_that_game_alone()
    {
        var page = RenderPage();
        Button(page, HouseRules).Click();
        Assert.DoesNotContain("This game keeps its rules", page.Find(Dialog).TextContent, StringComparison.Ordinal);
        Button(page, "Close").Click();
        Button(page, NewGame).Click();
        var before = _session.CurrentState!.Rules;

        Button(page, HouseRules).Click();
        Assert.Contains("This game keeps its rules", page.Find(Dialog).TextContent, StringComparison.Ordinal);
        page.Find("#points-to-win").Input("30");
        Button(page, "Save").Click();

        Assert.Same(before, _session.CurrentState.Rules);

        Button(page, NewGame).Click();

        Assert.Equal(30, _session.CurrentState.Rules.PointsToWin);
    }



    [Fact]
    public void The_dialog_hides_the_bid_picker_until_it_closes()
    {
        var page = RenderPage();
        Button(page, NewGame).Click();
        Assert.Single(page.FindAll("#bid-picker-title"));

        Button(page, HouseRules).Click();
        Assert.Equal("house-rules-title", Assert.Single(page.FindAll("[role=dialog]")).GetAttribute("aria-labelledby"));

        Button(page, "Close").Click();
        Assert.Equal("bid-picker-title", Assert.Single(page.FindAll("[role=dialog]")).GetAttribute("aria-labelledby"));
    }



    [Fact]
    public void The_hand_and_the_buttons_behind_the_dialog_are_inert_until_it_closes()
    {
        var page = RenderPage();
        Button(page, NewGame).Click();
        Button(page, "Game log").Click();
        string[] behind = [".hand", ".controls.left", ".ai-log"];
        Assert.All(behind, selector => Assert.False(page.Find(selector).HasAttribute("inert"), selector));

        Button(page, HouseRules).Click();

        Assert.All(behind, selector => Assert.True(page.Find(selector).HasAttribute("inert"), selector));
        Assert.Empty(page.FindAll("[inert] " + Dialog));

        Button(page, "Close").Click();

        Assert.All(behind, selector => Assert.False(page.Find(selector).HasAttribute("inert"), selector));
    }



    [Fact]
    public void NEW_GAME_does_not_start_a_game_from_under_the_dialog()
    {
        var page = RenderPage();
        Button(page, HouseRules).Click();
        page.Find("#points-to-win").Input("30");

        Button(page, NewGame).Click();

        Assert.Null(_session.CurrentState);
        Assert.Single(page.FindAll(Dialog));

        Button(page, "Save").Click();
        Button(page, NewGame).Click();

        Assert.Equal(30, _session.CurrentState!.Rules.PointsToWin);
    }



    [Fact]
    public void A_card_is_not_played_from_under_the_dialog()
    {
        var page = RenderPage();
        Button(page, NewGame).Click();
        Button(page, "Bid 7").Click();
        Button(page, "♠ Spades").Click();
        Button(page, HouseRules).Click();

        page.FindAll(".hand .card.playable")[0].KeyDown(new KeyboardEventArgs { Key = "Enter" });
        page.FindAll(".hand .card.playable")[0].Click();

        Assert.Equal(12, page.FindAll(".hand .card").Count);

        Button(page, "Close").Click();
        page.FindAll(".hand .card.playable")[0].KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal(11, page.FindAll(".hand .card").Count);
    }



    [Fact]
    public void Reset_shows_the_defaults_and_saves_them_only_with_Save()
    {
        var page = RenderPage("""{"mustBeat":false,"mustTrump":true,"minimumBid":8,"pointsToWin":30}""");
        Button(page, HouseRules).Click();

        Button(page, "Reset to defaults").Click();

        Assert.Equal((true, false, "6", "62"), Shown(page));
        Assert.Empty(_save.Invocations);

        Button(page, "Save").Click();

        Assert.Equal
        (
            """{"mustBeat":true,"mustTrump":false,"minimumBid":6,"pointsToWin":62}""",
            Assert.Single(_save.Invocations).Arguments[1]
        );
    }



    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Closing_without_saving_keeps_the_old_rules(bool withEscape)
    {
        var page = RenderPage();
        Button(page, HouseRules).Click();
        page.Find("#points-to-win").Input("30");

        if (withEscape)
        {
            page.Find(Dialog).KeyDown(new KeyboardEventArgs { Key = "a" });
            Assert.Single(page.FindAll(Dialog));
            page.Find(Dialog).KeyDown(new KeyboardEventArgs { Key = "Escape" });
        }
        else
        {
            Button(page, "Close").Click();
        }

        Assert.Empty(page.FindAll(Dialog));
        Assert.Empty(_save.Invocations);
        Button(page, HouseRules).Click();
        Assert.Equal("62", Shown(page).PointsToWin);
    }



    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("1.5")]
    [InlineData("99999999999")]
    public void Points_to_win_that_make_no_sense_cannot_be_saved(string points)
    {
        var page = RenderPage();
        Button(page, HouseRules).Click();

        page.Find("#points-to-win").Input(points);

        Assert.True(Button(page, "Save").HasAttribute("disabled"));
        Assert.Contains("whole number", page.Find(Message).TextContent, StringComparison.Ordinal);

        page.Find("#points-to-win").Input("1");

        Assert.False(Button(page, "Save").HasAttribute("disabled"));
        Assert.Equal("", page.Find(Message).TextContent);
    }



    [Fact]
    public void Rules_the_browser_refuses_to_store_still_count_until_the_page_is_left()
    {
        var page = RenderPage();
        _save.SetException(new JSException("QuotaExceededError"));
        Button(page, HouseRules).Click();
        page.Find("#points-to-win").Input("30");

        Button(page, "Save").Click();

        Assert.Contains("didn't let the game save", page.Find(Message).TextContent, StringComparison.Ordinal);

        Button(page, "Close").Click();
        Button(page, NewGame).Click();

        Assert.Equal(30, _session.CurrentState!.Rules.PointsToWin);
    }



    [Fact]
    public void The_dialog_takes_the_focus_and_gives_it_back_to_its_button()
    {
        var page = RenderPage();
        Button(page, HouseRules).Click();
        Button(page, "Close").Click();

        var focused = JSInterop.Invocations["Blazor._internal.domWrapper.focus"];

        Assert.Equal(2, focused.Count);
        Assert.NotEqual(focused[0].Arguments[0], focused[1].Arguments[0]);
    }
}
