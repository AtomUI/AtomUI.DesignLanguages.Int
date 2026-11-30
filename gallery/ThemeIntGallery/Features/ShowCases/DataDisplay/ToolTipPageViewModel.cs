using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Per-theme interactive state for the 3-step Got It onboarding walkthrough on <see cref="ToolTipPage"/>.
/// </summary>
public sealed class OnboardingWalkthroughViewModel : ReactiveObject
{
    private sealed record StepDefinition(string Title, string Body, string ButtonText);

    private static readonly StepDefinition[] Steps =
    [
        new("Try switching Design Language", "Use the top Theme menu to compare Int UI and Ant Design live across every page.", "Got It"),
        new("Inspect Live Tokens", "Open Design Basics → Tokens to filter resolved GlobalToken values as themes change.", "Next"),
        new("Switch Compact Density", "Enable Compact Mode from the Theme menu to verify 24 DIP fields and compact toolbars.", "Restart")
    ];

    private int _stepIndex;

    public string Title => Steps[_stepIndex].Title;
    public string Body => Steps[_stepIndex].Body;
    public string ButtonText => Steps[_stepIndex].ButtonText;
    public string StepCounterText => $"{_stepIndex + 1} of {Steps.Length}";

    public RelayCommand AdvanceCommand { get; }

    public OnboardingWalkthroughViewModel()
    {
        AdvanceCommand = new RelayCommand(() =>
        {
            _stepIndex = (_stepIndex + 1) % Steps.Length;
            this.RaisePropertyChanged(nameof(Title));
            this.RaisePropertyChanged(nameof(Body));
            this.RaisePropertyChanged(nameof(ButtonText));
            this.RaisePropertyChanged(nameof(StepCounterText));
        });
    }
}

/// <summary>
/// ViewModel for <see cref="ToolTipPage"/> managing Editor quick-fix diagnostics, Got It onboarding cards,
/// and the live AtomUI <see cref="AtomUI.Desktop.Controls.Tour"/> overlay.
/// </summary>
public sealed class ToolTipPageViewModel : ShowCasePageViewModel
{
    private const string DefaultErrorTitle = "Cannot resolve symbol 'IntLanguageToken'";
    private const string DefaultWarningTitle = "Parameter 'density' is never used in this branch";
    private const string DefaultSummaryText = "All 119 control token schemas verified with 0 mismatches.";

    private bool _isErrorFixed;
    private string _warningDiagnosticTitle = DefaultWarningTitle;
    private string _diagnosticSummaryText = DefaultSummaryText;
    private bool _isLiveTourOpen;

    public OnboardingWalkthroughViewModel LightWalkthrough { get; } = new();
    public OnboardingWalkthroughViewModel DarkWalkthrough { get; } = new();

    public string ErrorDiagnosticTitle => _isErrorFixed
        ? "Resolved: Replaced 'IntLanguageToken' with 'IntToken'."
        : DefaultErrorTitle;

    public string ErrorQuickFixLabel => _isErrorFixed
        ? "Undo quick fix"
        : "Quick fix: Replace with 'IntToken' (⌥⏎)";

    public string WarningDiagnosticTitle
    {
        get => _warningDiagnosticTitle;
        private set => this.RaiseAndSetIfChanged(ref _warningDiagnosticTitle, value);
    }

    public string DiagnosticSummaryText
    {
        get => _diagnosticSummaryText;
        private set => this.RaiseAndSetIfChanged(ref _diagnosticSummaryText, value);
    }

    public bool IsLiveTourOpen
    {
        get => _isLiveTourOpen;
        set => this.RaiseAndSetIfChanged(ref _isLiveTourOpen, value);
    }

    public RelayCommand ToggleErrorQuickFixCommand { get; }
    public RelayCommand InspectCompactRuleCommand { get; }
    public RelayCommand<string> ApplyWarningActionCommand { get; }
    public RelayCommand ResetDiagnosticsCommand { get; }
    public RelayCommand StartLiveTourCommand { get; }

    public ToolTipPageViewModel(IScreen hostScreen)
        : base(hostScreen, ToolTipPage.Route)
    {
        ToggleErrorQuickFixCommand = new RelayCommand(() =>
        {
            _isErrorFixed = !_isErrorFixed;
            this.RaisePropertyChanged(nameof(ErrorDiagnosticTitle));
            this.RaisePropertyChanged(nameof(ErrorQuickFixLabel));
            DiagnosticSummaryText = _isErrorFixed
                ? "Quick fix applied: symbol 'IntToken' resolved cleanly."
                : DefaultSummaryText;
        });

        InspectCompactRuleCommand = new RelayCommand(() =>
        {
            DiagnosticSummaryText = "Compact rule: DesignDensity.Compact reduces ControlHeight from 28 DIP to 24 DIP.";
        });

        ApplyWarningActionCommand = new RelayCommand<string>(action =>
        {
            WarningDiagnosticTitle = $"Action applied: {action}";
            DiagnosticSummaryText  = $"Editor inspection updated ({action}).";
        });

        ResetDiagnosticsCommand = new RelayCommand(() =>
        {
            _isErrorFixed = false;
            this.RaisePropertyChanged(nameof(ErrorDiagnosticTitle));
            this.RaisePropertyChanged(nameof(ErrorQuickFixLabel));
            WarningDiagnosticTitle = DefaultWarningTitle;
            DiagnosticSummaryText  = DefaultSummaryText;
        });

        StartLiveTourCommand = new RelayCommand(() =>
        {
            IsLiveTourOpen = true;
        });
    }
}
