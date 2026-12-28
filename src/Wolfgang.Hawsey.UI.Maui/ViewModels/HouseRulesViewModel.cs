using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Wolfgang.Hawsey.Engine.Game;
using Wolfgang.Hawsey.Engine.Rules;
using Wolfgang.Hawsey.UI.Maui.Settings;

namespace Wolfgang.Hawsey.UI.Maui.ViewModels;

/// <summary>
/// The house-rules panel, with the same settings and words as the Blazor UI's dialog. What
/// the player saves is kept by <see cref="HouseRulesStore"/> and used by the next new game
/// (<see cref="Current"/>).
/// </summary>
// `partial` is required on the Windows TFM, as on GameViewModel.
// ReSharper disable once PartialTypeWithSinglePart
public partial class HouseRulesViewModel : INotifyPropertyChanged
{
    private readonly HouseRulesStore _store;
    private readonly Command _saveCommand;
    private HouseRules? _current;
    private bool _isVisible;
    private bool _isGameInProgress;
    private bool _mustBeat;
    private bool _mustTrump;
    private int _minimumBidIndex;
    private string _pointsToWin = "";
    private bool _saveFailed;



    public HouseRulesViewModel(HouseRulesStore store)
    {
        ArgumentNullException.ThrowIfNull(store);

        _store = store;
        _saveCommand = new Command(Save, () => ParsedPointsToWin.HasValue);
        ResetCommand = new Command(() => Show(HouseRulesStore.Defaults));
        CloseCommand = new Command(() => IsVisible = false);
    }



    /// <summary>The rules for the next new game: the saved ones, or those saved in this session.</summary>
    public HouseRules Current => _current ??= _store.Load();



    /// <summary>The minimum bids to choose from: 1 up to <see cref="GameState.MaximumBid"/>.</summary>
    public IReadOnlyList<string> MinimumBidChoices { get; } = Enumerable
        .Range(1, GameState.MaximumBid)
        .Select(n => n.ToString(CultureInfo.InvariantCulture))
        .ToArray();



    /// <summary>Whether the panel is open.</summary>
    public bool IsVisible
    {
        get => _isVisible;
        private set => SetProperty(ref _isVisible, value);
    }



    /// <summary>Whether a game is being played, which keeps the rules it started with.</summary>
    public bool IsGameInProgress
    {
        get => _isGameInProgress;
        private set => SetProperty(ref _isGameInProgress, value);
    }



    /// <summary>Whether a player who follows suit must beat the winning card if they can.</summary>
    public bool MustBeat
    {
        get => _mustBeat;
        set => SetProperty(ref _mustBeat, value);
    }



    /// <summary>Whether a player who can't follow suit must play a trump if they have one.</summary>
    public bool MustTrump
    {
        get => _mustTrump;
        set => SetProperty(ref _mustTrump, value);
    }



    /// <summary>The position of the minimum bid in <see cref="MinimumBidChoices"/>.</summary>
    public int MinimumBidIndex
    {
        get => _minimumBidIndex;
        set
        {
            // A picker reports -1 while it has no selection; the bid stays what it was.
            if (value >= 0)
            {
                SetProperty(ref _minimumBidIndex, value);
            }
        }
    }



    /// <summary>The points to win, as typed: the field is empty for a moment while a new number is entered.</summary>
    public string PointsToWin
    {
        get => _pointsToWin;
        set
        {
            if (SetProperty(ref _pointsToWin, value))
            {
                OnPropertyChanged(nameof(Message));
                _saveCommand.ChangeCanExecute();
            }
        }
    }



    /// <summary>What is wrong with the settings, or why they weren't stored; empty when all is well.</summary>
    public string Message
    {
        get
        {
            if (!ParsedPointsToWin.HasValue)
            {
                return "Points to win must be a whole number, 1 or more.";
            }

            return _saveFailed
                ? "Your device didn't let the game save these rules. They last until you close the app."
                : "";
        }
    }



    /// <summary>Saves the settings and closes the panel. It can run only when they make sense.</summary>
    public ICommand SaveCommand => _saveCommand;
    /// <summary>Shows the default rules in the panel; they count once they are saved.</summary>
    public ICommand ResetCommand { get; }
    /// <summary>Closes the panel without saving.</summary>
    public ICommand CloseCommand { get; }



    public event PropertyChangedEventHandler? PropertyChanged;



    private int? ParsedPointsToWin =>
        int.TryParse(_pointsToWin, NumberStyles.None, CultureInfo.InvariantCulture, out var points) && points >= 1
            ? points
            : null;



    /// <summary>Opens the panel on the current rules.</summary>
    public void Open(bool isGameInProgress)
    {
        IsGameInProgress = isGameInProgress;
        SetSaveFailed(value: false);
        Show(Current);
        IsVisible = true;
    }



    private void Show(HouseRules rules)
    {
        MustBeat = rules.MustBeat;
        MustTrump = rules.MustTrump;
        MinimumBidIndex = rules.MinimumBid - 1;
        PointsToWin = rules.PointsToWin.ToString(CultureInfo.InvariantCulture);
    }



    private void Save()
    {
        if (ParsedPointsToWin is not { } points)
        {
            return;
        }

        // Kept here too, so they count for this session even if the device won't store them.
        _current = new HouseRules
        {
            MustBeat = MustBeat,
            MustTrump = MustTrump,
            MinimumBid = MinimumBidIndex + 1,
            PointsToWin = points
        };
        SetSaveFailed(!_store.Save(_current));
        IsVisible = _saveFailed;
    }



    private void SetSaveFailed(bool value)
    {
        _saveFailed = value;
        OnPropertyChanged(nameof(Message));
    }



    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(name);

        return true;
    }



    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
