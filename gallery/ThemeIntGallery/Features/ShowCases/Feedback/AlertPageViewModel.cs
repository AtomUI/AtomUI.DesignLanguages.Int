using AtomUI.Desktop.Controls;
using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Request payload specifying a live modal <see cref="MessageBox"/> to open from <see cref="AlertPage"/>.
/// </summary>
public sealed record ModalAlertRequest(
    string Title,
    string Message,
    MessageBoxStyle Style,
    string? OkText = null,
    string? CancelText = null);

/// <summary>
/// Per-theme interactive state for the Light/Dark confirmation alert cards on <see cref="AlertPage"/>.
/// </summary>
public sealed class AlertThemeBoardViewModel : ReactiveObject
{
    private readonly string _themeLabel;
    private readonly Action<string> _reportResponse;
    private bool _dontAskAgain;

    public bool DontAskAgain
    {
        get => _dontAskAgain;
        set => this.RaiseAndSetIfChanged(ref _dontAskAgain, value);
    }

    public RelayCommand ConfirmExitOkCommand { get; }
    public RelayCommand<string> RecordInlineActionCommand { get; }

    public AlertThemeBoardViewModel(string themeLabel, Action<string> reportResponse)
    {
        _themeLabel     = themeLabel;
        _reportResponse = reportResponse;

        ConfirmExitOkCommand = new RelayCommand(() =>
        {
            var suffix = DontAskAgain ? " (Do not ask again: checked)" : string.Empty;
            _reportResponse($"{_themeLabel} Confirm Exit · OK{suffix}");
        });

        RecordInlineActionCommand = new RelayCommand<string>(action =>
        {
            _reportResponse($"{_themeLabel} {action}");
        });
    }
}

/// <summary>
/// ViewModel for <see cref="AlertPage"/> managing modal <see cref="MessageBox"/> requests and inline alert cards.
/// </summary>
public sealed class AlertPageViewModel : ShowCasePageViewModel
{
    private string _resultText = "Last alert response: None — click any modal launcher or alert button below.";

    public AlertThemeBoardViewModel LightBoard { get; }
    public AlertThemeBoardViewModel DarkBoard { get; }

    public string ResultText
    {
        get => _resultText;
        private set => this.RaiseAndSetIfChanged(ref _resultText, value);
    }

    public RelayCommand LaunchConfirmModalCommand { get; }
    public RelayCommand LaunchErrorModalCommand { get; }
    public RelayCommand LaunchWarningModalCommand { get; }
    public RelayCommand LaunchInfoModalCommand { get; }
    public RelayCommand<string> RecordInlineActionCommand { get; }

    public event EventHandler<ModalAlertRequest>? ModalAlertRequested;

    public AlertPageViewModel(IScreen hostScreen)
        : base(hostScreen, AlertPage.Route)
    {
        LightBoard = new AlertThemeBoardViewModel("Light", ReportInlineResponse);
        DarkBoard  = new AlertThemeBoardViewModel("Dark", ReportInlineResponse);

        LaunchConfirmModalCommand = new RelayCommand(() => RequestModal(new ModalAlertRequest(
            "Confirm Exit",
            "Are you sure you want to exit? Unsaved changes in active tool windows will be preserved.",
            MessageBoxStyle.Confirm,
            OkText: "Exit",
            CancelText: "Cancel")));

        LaunchErrorModalCommand = new RelayCommand(() => RequestModal(new ModalAlertRequest(
            "Select Home Directory for JDK",
            "The selected directory is not a valid home for JDK. Choose a directory containing bin/java.",
            MessageBoxStyle.Error)));

        LaunchWarningModalCommand = new RelayCommand(() => RequestModal(new ModalAlertRequest(
            "Install Required Plugins",
            "The selected plugin requires dependencies to be installed before it can be enabled.",
            MessageBoxStyle.Warning,
            OkText: "Install")));

        LaunchInfoModalCommand = new RelayCommand(() => RequestModal(new ModalAlertRequest(
            "Project Model Synced",
            "All 119 Int UI control token rules passed schema verification with zero mismatches.",
            MessageBoxStyle.Information)));

        RecordInlineActionCommand = new RelayCommand<string>(ReportInlineResponse);
    }

    /// <summary>
    /// Updates <see cref="ResultText"/> when a live modal <see cref="MessageBox"/> completes.
    /// </summary>
    public void ReportModalResult(string title, object? result)
    {
        ResultText = $"Last alert response: Modal \"{title}\" closed with {result ?? "Dismissed"}.";
    }

    private void ReportInlineResponse(string response)
    {
        ResultText = $"Last alert response: {response}.";
    }

    private void RequestModal(ModalAlertRequest request)
    {
        ModalAlertRequested?.Invoke(this, request);
    }
}
