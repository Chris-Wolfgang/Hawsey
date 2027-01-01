using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Rules;

namespace Wolfgang.Hawsey.UI.Maui.Settings;

/// <summary>
/// Keeps the player's house rules in the device's preferences, so they are still there
/// when the app is opened again. Nothing leaves the device.
/// </summary>
public sealed class HouseRulesStore
{
    private const string MustBeat = "HouseRules.MustBeat";
    private const string MustTrump = "HouseRules.MustTrump";
    private const string MinimumBid = "HouseRules.MinimumBid";
    private const string PointsToWin = "HouseRules.PointsToWin";

    private readonly IPreferences _preferences;



    public HouseRulesStore(IPreferences preferences)
    {
        ArgumentNullException.ThrowIfNull(preferences);

        _preferences = preferences;
    }



    /// <summary>The rules of the table this game is built for, used until the player changes them.</summary>
    public static HouseRules Defaults { get; } = new() { MustBeat = true };



    /// <summary>
    /// Reads the saved rules. A setting that is missing or invalid gets its default, and
    /// the others are kept.
    /// </summary>
    public HouseRules Load() => new()
    {
        MustBeat = Read(MustBeat, Defaults.MustBeat),
        MustTrump = Read(MustTrump, Defaults.MustTrump),
        MinimumBid = ReadNumber(MinimumBid, GameState.MaximumBid, Defaults.MinimumBid),
        PointsToWin = ReadNumber(PointsToWin, int.MaxValue, Defaults.PointsToWin)
    };



    /// <summary>Saves the rules; <see langword="false"/> when the device refused to store them.</summary>
    public bool Save(HouseRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        try
        {
            _preferences.Set(MustBeat, rules.MustBeat);
            _preferences.Set(MustTrump, rules.MustTrump);
            _preferences.Set(MinimumBid, rules.MinimumBid);
            _preferences.Set(PointsToWin, rules.PointsToWin);

            return true;
        }
        // Each platform throws its own type, and none of them may stop the game.
        catch (Exception)
        {
            return false;
        }
    }



    private T Read<T>(string key, T fallback)
    {
        try
        {
            return _preferences.Get(key, fallback);
        }
        // Each platform throws its own type, for example when the stored value has another
        // type, and none of them may stop the game.
        catch (Exception)
        {
            return fallback;
        }
    }



    // Both numbers start at 1; the engine throws on anything lower.
    private int ReadNumber(string key, int maximum, int fallback)
    {
        var number = Read(key, fallback);

        return number >= 1 && number <= maximum ? number : fallback;
    }
}
