using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="GroupBoxPage"/> managing expandable section state and Reset Layout action.
/// </summary>
public sealed class GroupBoxPageViewModel : ShowCasePageViewModel
{
    private bool _isAdvancedExpanded = true;
    private bool _enableTrimming = true;
    private bool _logDiagnostics;
    private bool _supportScreenReaders;
    private bool _showIndentGuides = true;
    private bool _smoothScrolling = true;
    private bool _smallerTreeIndents;
    private bool _showToolWindowBars = true;
    private string _statusText = "Expand/collapse or toggle options above; click Reset layout to restore defaults.";

    public bool IsAdvancedExpanded
    {
        get => _isAdvancedExpanded;
        set => this.RaiseAndSetIfChanged(ref _isAdvancedExpanded, value);
    }

    public bool EnableTrimming
    {
        get => _enableTrimming;
        set => this.RaiseAndSetIfChanged(ref _enableTrimming, value);
    }

    public bool LogDiagnostics
    {
        get => _logDiagnostics;
        set => this.RaiseAndSetIfChanged(ref _logDiagnostics, value);
    }

    public bool SupportScreenReaders
    {
        get => _supportScreenReaders;
        set => this.RaiseAndSetIfChanged(ref _supportScreenReaders, value);
    }

    public bool ShowIndentGuides
    {
        get => _showIndentGuides;
        set => this.RaiseAndSetIfChanged(ref _showIndentGuides, value);
    }

    public bool SmoothScrolling
    {
        get => _smoothScrolling;
        set => this.RaiseAndSetIfChanged(ref _smoothScrolling, value);
    }

    public bool SmallerTreeIndents
    {
        get => _smallerTreeIndents;
        set => this.RaiseAndSetIfChanged(ref _smallerTreeIndents, value);
    }

    public bool ShowToolWindowBars
    {
        get => _showToolWindowBars;
        set => this.RaiseAndSetIfChanged(ref _showToolWindowBars, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => this.RaiseAndSetIfChanged(ref _statusText, value);
    }

    public RelayCommand ResetLayoutCommand { get; }

    public GroupBoxPageViewModel(IScreen hostScreen)
        : base(hostScreen, GroupBoxPage.Route)
    {
        ResetLayoutCommand = new RelayCommand(() =>
        {
            IsAdvancedExpanded   = true;
            EnableTrimming       = true;
            LogDiagnostics       = false;
            SupportScreenReaders = false;
            ShowIndentGuides     = true;
            SmoothScrolling      = true;
            SmallerTreeIndents   = false;
            ShowToolWindowBars   = true;
            StatusText           = "Layout and section preferences restored to Int UI defaults.";
        });
    }
}
