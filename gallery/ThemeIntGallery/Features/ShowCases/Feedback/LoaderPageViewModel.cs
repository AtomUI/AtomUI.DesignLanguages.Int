using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="LoaderPage"/> controlling overlay spinner, busy buttons, and live scan status.
/// </summary>
public sealed class LoaderPageViewModel : ShowCasePageViewModel
{
    private bool _isStartupSpinning = true;
    private bool _isCheckingBusy = true;
    private bool _isSyncingBusy = true;
    private bool _isScanning = true;

    public bool IsStartupSpinning
    {
        get => _isStartupSpinning;
        set => this.RaiseAndSetIfChanged(ref _isStartupSpinning, value);
    }

    public bool IsCheckingBusy
    {
        get => _isCheckingBusy;
        private set => this.RaiseAndSetIfChanged(ref _isCheckingBusy, value);
    }

    public bool IsSyncingBusy
    {
        get => _isSyncingBusy;
        private set => this.RaiseAndSetIfChanged(ref _isSyncingBusy, value);
    }

    public bool IsScanning
    {
        get => _isScanning;
        private set
        {
            if (_isScanning == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _isScanning, value);
            this.RaisePropertyChanged(nameof(ScanStatusText));
            this.RaisePropertyChanged(nameof(ScanMatchesText));
            this.RaisePropertyChanged(nameof(ReloadButtonText));
        }
    }

    public string ScanStatusText => _isScanning
        ? "Searching occurrences of IntToken in 119 files..."
        : "Scan finished across 119 files.";

    public string ScanMatchesText => _isScanning ? "42 matches" : "42 matches (done)";
    public string ReloadButtonText => _isScanning ? "Stop Scan" : "Reload";

    public RelayCommand ToggleCheckingCommand { get; }
    public RelayCommand ToggleSyncingCommand { get; }
    public RelayCommand ToggleScanCommand { get; }

    public LoaderPageViewModel(IScreen hostScreen)
        : base(hostScreen, LoaderPage.Route)
    {
        ToggleCheckingCommand = new RelayCommand(() => IsCheckingBusy = !IsCheckingBusy);
        ToggleSyncingCommand  = new RelayCommand(() => IsSyncingBusy = !IsSyncingBusy);
        ToggleScanCommand     = new RelayCommand(() => IsScanning = !IsScanning);
    }
}
