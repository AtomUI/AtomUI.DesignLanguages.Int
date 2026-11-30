using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="ButtonPage"/> providing loading state toggling, Tip of the Day navigation,
/// and interactive Search &amp; Replace button feedback.
/// </summary>
public sealed class ButtonPageViewModel : ShowCasePageViewModel
{
    private static readonly string[] Tips =
    [
        "Tip 1 of 3 · Press ⇧⇧ (Search Everywhere) to jump to classes, files, symbols, or actions.",
        "Tip 2 of 3 · Switch between Int UI Light, Dark, and Compact density from the top Theme menu.",
        "Tip 3 of 3 · Press ⌥⏎ on any highlighted inspection to apply context-aware quick fixes."
    ];

    private bool _isLoadingButtonActive;
    private bool _dontShowTipsOnStartup;
    private bool _isTipCardVisible = true;
    private int _tipIndex;
    private string _replaceQuery = "IntToken";
    private int _remainingMatches = 12;
    private string _exampleStatus = "Click any Tip of the Day or Search & Replace action to test live feedback.";

    public bool IsLoadingButtonActive
    {
        get => _isLoadingButtonActive;
        private set => this.RaiseAndSetIfChanged(ref _isLoadingButtonActive, value);
    }

    public bool DontShowTipsOnStartup
    {
        get => _dontShowTipsOnStartup;
        set => this.RaiseAndSetIfChanged(ref _dontShowTipsOnStartup, value);
    }

    public bool IsTipCardVisible
    {
        get => _isTipCardVisible;
        private set => this.RaiseAndSetIfChanged(ref _isTipCardVisible, value);
    }

    public string CurrentTipText => Tips[_tipIndex];

    public string ReplaceQuery
    {
        get => _replaceQuery;
        set => this.RaiseAndSetIfChanged(ref _replaceQuery, value);
    }

    public string ExampleStatus
    {
        get => _exampleStatus;
        private set => this.RaiseAndSetIfChanged(ref _exampleStatus, value);
    }

    public RelayCommand ToggleLoadingCommand { get; }
    public RelayCommand PreviousTipCommand { get; }
    public RelayCommand NextTipCommand { get; }
    public RelayCommand CloseTipCommand { get; }
    public RelayCommand RestoreTipCommand { get; }
    public RelayCommand ReplaceOneCommand { get; }
    public RelayCommand ReplaceAllCommand { get; }
    public RelayCommand ExcludeMatchCommand { get; }
    public RelayCommand<string> RecordActionCommand { get; }

    public ButtonPageViewModel(IScreen hostScreen)
        : base(hostScreen, ButtonPage.Route)
    {
        ToggleLoadingCommand = new RelayCommand(() =>
        {
            IsLoadingButtonActive = !IsLoadingButtonActive;
        });

        PreviousTipCommand = new RelayCommand(() =>
        {
            _tipIndex = (_tipIndex - 1 + Tips.Length) % Tips.Length;
            this.RaisePropertyChanged(nameof(CurrentTipText));
            ExampleStatus = $"Viewing tip {_tipIndex + 1} of {Tips.Length}.";
        });

        NextTipCommand = new RelayCommand(() =>
        {
            _tipIndex = (_tipIndex + 1) % Tips.Length;
            this.RaisePropertyChanged(nameof(CurrentTipText));
            ExampleStatus = $"Viewing tip {_tipIndex + 1} of {Tips.Length}.";
        });

        CloseTipCommand = new RelayCommand(() =>
        {
            IsTipCardVisible = false;
            ExampleStatus = DontShowTipsOnStartup
                ? "Tip of the Day closed (startup tips disabled)."
                : "Tip of the Day closed.";
        });

        RestoreTipCommand = new RelayCommand(() =>
        {
            IsTipCardVisible = true;
            ExampleStatus = "Tip of the Day restored.";
        });

        ReplaceOneCommand = new RelayCommand(() =>
        {
            if (_remainingMatches > 0)
            {
                _remainingMatches--;
            }
            ExampleStatus = $"Replaced 1 occurrence with '{ReplaceQuery}' ({_remainingMatches} remaining).";
        });

        ReplaceAllCommand = new RelayCommand(() =>
        {
            var replaced = _remainingMatches;
            _remainingMatches = 12;
            ExampleStatus = $"Replaced all {replaced} occurrence(s) with '{ReplaceQuery}' (counter reset to 12).";
        });

        ExcludeMatchCommand = new RelayCommand(() =>
        {
            if (_remainingMatches > 0)
            {
                _remainingMatches--;
            }
            ExampleStatus = $"Excluded current match ({_remainingMatches} remaining).";
        });

        RecordActionCommand = new RelayCommand<string>(action =>
        {
            ExampleStatus = $"Invoked button action: {action}.";
        });
    }
}
