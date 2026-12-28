using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.JSInterop;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Rules;

namespace Wolfgang.Hawsey.UI.Shared.Settings;

/// <summary>
/// Keeps the player's house rules in the browser's <c>localStorage</c>, so they are still
/// there after a refresh. Nothing leaves the browser.
/// </summary>
public sealed class HouseRulesStore
{
    /// <summary>
    /// The storage key. Every site under the same address shares one <c>localStorage</c>,
    /// so it carries the game's name.
    /// </summary>
    private const string Key = "hawsey.house-rules";

    private const string MustBeat = "mustBeat";
    private const string MustTrump = "mustTrump";
    private const string MinimumBid = "minimumBid";
    private const string PointsToWin = "pointsToWin";

    private readonly IJSRuntime _js;



    /// <summary>
    /// Initializes a new instance of the <see cref="HouseRulesStore"/> class.
    /// </summary>
    /// <param name="js">Calls into the browser.</param>
    public HouseRulesStore(IJSRuntime js)
    {
        _js = js;
    }



    /// <summary>
    /// Reads the saved rules. A setting that is missing or invalid gets its default, and
    /// the others are kept. Without readable storage every setting is the default.
    /// </summary>
    /// <returns>The rules to play by.</returns>
    public async Task<HouseRules> LoadAsync()
    {
        try
        {
            return Parse(await _js.InvokeAsync<string?>("localStorage.getItem", Key).ConfigureAwait(false));
        }
        catch (JSException)
        {
            // The browser blocks storage, for example with all cookies turned off.
            return HouseRules.Default;
        }
    }



    /// <summary>
    /// Saves the rules.
    /// </summary>
    /// <param name="rules">The rules to save.</param>
    /// <returns><see langword="false"/> when the browser refused to store them.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rules"/> is <see langword="null"/>.</exception>
    public async Task<bool> SaveAsync(HouseRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        var json = new JsonObject
        {
            [MustBeat] = rules.MustBeat,
            [MustTrump] = rules.MustTrump,
            [MinimumBid] = rules.MinimumBid,
            [PointsToWin] = rules.PointsToWin
        };

        try
        {
            await _js.InvokeVoidAsync("localStorage.setItem", Key, json.ToJsonString()).ConfigureAwait(false);

            return true;
        }
        catch (JSException)
        {
            // Storage is blocked or full.
            return false;
        }
    }



    private static HouseRules Parse(string? json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return HouseRules.Default;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            var saved = document.RootElement;

            if (saved.ValueKind != JsonValueKind.Object)
            {
                return HouseRules.Default;
            }

            return new HouseRules
            {
                MustBeat = ReadBool(saved, MustBeat, HouseRules.Default.MustBeat),
                MustTrump = ReadBool(saved, MustTrump, HouseRules.Default.MustTrump),
                MinimumBid = ReadInt(saved, MinimumBid, GameState.MaximumBid, HouseRules.Default.MinimumBid),
                PointsToWin = ReadInt(saved, PointsToWin, int.MaxValue, HouseRules.Default.PointsToWin)
            };
        }
        catch (JsonException)
        {
            return HouseRules.Default;
        }
    }



    private static bool ReadBool(JsonElement saved, string name, bool fallback) =>
        saved.TryGetProperty(name, out var value) && value.ValueKind is JsonValueKind.True or JsonValueKind.False
            ? value.GetBoolean()
            : fallback;



    // Both numbers start at 1; the engine throws on anything lower.
    private static int ReadInt(JsonElement saved, string name, int maximum, int fallback) =>
        saved.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.Number
        && value.TryGetInt32(out var number)
        && number >= 1
        && number <= maximum
            ? number
            : fallback;
}
