using AtomUI.Desktop.Controls;
using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="BannerPage"/> driving banner actions, dismissal/restore, and JDK configuration toggle.
/// </summary>
public sealed class BannerPageViewModel : ShowCasePageViewModel
{
    private bool _isLessonBannerVisible = true;
    private bool _isJdkConfigured;
    private string _statusText = "Click any banner action link, dropdown, or close button.";

    public bool IsLessonBannerVisible
    {
        get => _isLessonBannerVisible;
        private set => this.RaiseAndSetIfChanged(ref _isLessonBannerVisible, value);
    }

    public AlertType EditorJdkBannerType => _isJdkConfigured ? AlertType.Success : AlertType.Error;

    public string EditorJdkBannerMessage => _isJdkConfigured
        ? "JDK 21 configured for module"
        : "No JDK defined";

    public string SetupJdkLinkText => _isJdkConfigured ? "Reset" : "Setup JDK";

    public string StatusText
    {
        get => _statusText;
        private set => this.RaiseAndSetIfChanged(ref _statusText, value);
    }

    public RelayCommand<string> InvokeActionCommand { get; }
    public RelayCommand DismissLessonBannerCommand { get; }
    public RelayCommand RestoreLessonBannerCommand { get; }
    public RelayCommand ToggleJdkCommand { get; }

    public BannerPageViewModel(IScreen hostScreen)
        : base(hostScreen, BannerPage.Route)
    {
        InvokeActionCommand = new RelayCommand<string>(message => StatusText = message);

        DismissLessonBannerCommand = new RelayCommand(() =>
        {
            IsLessonBannerVisible = false;
            StatusText            = "Dismissed lesson banner (Don't show again).";
        });

        RestoreLessonBannerCommand = new RelayCommand(() =>
        {
            IsLessonBannerVisible = true;
            StatusText            = "Restored lesson banner.";
        });

        ToggleJdkCommand = new RelayCommand(() =>
        {
            _isJdkConfigured = !_isJdkConfigured;
            this.RaisePropertyChanged(nameof(EditorJdkBannerType));
            this.RaisePropertyChanged(nameof(EditorJdkBannerMessage));
            this.RaisePropertyChanged(nameof(SetupJdkLinkText));
            StatusText = _isJdkConfigured
                ? "Configured JDK 21 for the active editor module."
                : "Cleared module JDK configuration.";
        });
    }
}
