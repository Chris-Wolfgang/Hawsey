using Microsoft.Maui.Storage;
using Wolfgang.Hawsey.UI.Maui.Settings;
using Wolfgang.Hawsey.UI.Maui.ViewModels;

namespace Wolfgang.Hawsey.UI.Maui.Tests.Unit.Helpers;

/// <summary>A house-rules panel over preferences in memory, empty unless a test fills them.</summary>
internal static class TestHouseRules
{
    public static HouseRulesViewModel Create(IPreferences? preferences = null) =>
        new(new HouseRulesStore(preferences ?? new InMemoryPreferences()));
}



/// <summary>
/// The device's preferences in memory. As on a device, reading a value as another type
/// than it was stored with throws; <see cref="IsBroken"/> makes every access throw.
/// </summary>
internal sealed class InMemoryPreferences : IPreferences
{
    private readonly Dictionary<string, object?> _values = new(StringComparer.Ordinal);



    public bool IsBroken { get; set; }



    private Dictionary<string, object?> Values =>
        IsBroken ? throw new InvalidOperationException("The preferences can't be used.") : _values;



    public bool ContainsKey(string key, string? sharedName = null) => Values.ContainsKey(key);



    public void Remove(string key, string? sharedName = null) => Values.Remove(key);



    public void Clear(string? sharedName = null) => Values.Clear();



    public void Set<T>(string key, T value, string? sharedName = null) => Values[key] = value;



    public T Get<T>(string key, T defaultValue, string? sharedName = null) =>
        Values.TryGetValue(key, out var value) ? (T)value! : defaultValue;
}
