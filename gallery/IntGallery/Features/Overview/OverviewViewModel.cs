using System.Text;
using ReactiveUI;

namespace IntGallery.Features.Overview;

public sealed class OverviewViewModel : ReactiveObject, IRoutableViewModel
{
    public const string ID = "Overview";

    private bool _includeColorPicker = true;
    private bool _includeDataGrid = true;
    private bool _includeIcons = true;
    private bool _includeFonts = true;

    public IScreen HostScreen { get; }
    public string UrlPathSegment => ID;

    public bool IncludeColorPicker
    {
        get => _includeColorPicker;
        set
        {
            if (_includeColorPicker != value)
            {
                this.RaiseAndSetIfChanged(ref _includeColorPicker, value);
                RaiseCommandsChanged();
            }
        }
    }

    public bool IncludeDataGrid
    {
        get => _includeDataGrid;
        set
        {
            if (_includeDataGrid != value)
            {
                this.RaiseAndSetIfChanged(ref _includeDataGrid, value);
                RaiseCommandsChanged();
            }
        }
    }

    public bool IncludeIcons
    {
        get => _includeIcons;
        set
        {
            if (_includeIcons != value)
            {
                this.RaiseAndSetIfChanged(ref _includeIcons, value);
                RaiseCommandsChanged();
            }
        }
    }

    public bool IncludeFonts
    {
        get => _includeFonts;
        set
        {
            if (_includeFonts != value)
            {
                this.RaiseAndSetIfChanged(ref _includeFonts, value);
                RaiseCommandsChanged();
            }
        }
    }

    public string DotNetCliInstallCommand => BuildDotNetCliCommand();
    public string PackageReferenceInstallCommand => BuildPackageReferenceXml();
    public string QuickStartSetupSnippet => BuildQuickStartSnippet();

    public Uri IntUiKitUri { get; } = new(GalleryProjectLinks.IntUiKitFigma);
    public Uri IntUiIconsUri { get; } = new(GalleryProjectLinks.IntUiIconsFigma);
    public Uri GitHubUri { get; } = new(GalleryProjectLinks.GitHub);
    public Uri AtomUIUri { get; } = new(GalleryProjectLinks.Website);

    public IReadOnlyList<PackageMatrixRow> PackageRows { get; } =
    [
        new("AtomUI.DesignLanguages.Int", "Language core, tokens & UseInt()", "Scaffold"),
        new("AtomUI.Controls.Themes.Int", "Shared control token rules", "Scaffold"),
        new("AtomUI.Desktop.Controls.Themes.Int", "Desktop control token rules", "Scaffold"),
        new("AtomUI.Desktop.Controls.ColorPicker.Themes.Int", "Optional ColorPicker rules (Grade B)", "Scaffold"),
        new("AtomUI.Desktop.Controls.DataGrid.Themes.Int", "Optional DataGrid rules (Grade A/B)", "Scaffold"),
        new("AtomUI.Icons.Int", "Int UI vector icons (955:20814)", "Active"),
        new("AtomUI.Fonts.Inter", "Embedded Inter UI static TTF (OFL 1.1)", "Active"),
        new("AtomUI.Fonts.JetBrainsMono", "Embedded JetBrains Mono TTF (OFL 1.1)", "Active")
    ];

    public OverviewViewModel(IScreen hostScreen)
    {
        HostScreen = hostScreen ?? throw new ArgumentNullException(nameof(hostScreen));
    }

    private IEnumerable<string> SelectedPackages()
    {
        yield return "AtomUI.Desktop.Controls.Themes.Int";
        if (IncludeColorPicker) yield return "AtomUI.Desktop.Controls.ColorPicker.Themes.Int";
        if (IncludeDataGrid) yield return "AtomUI.Desktop.Controls.DataGrid.Themes.Int";
        if (IncludeIcons) yield return "AtomUI.Icons.Int";
        if (IncludeFonts)
        {
            yield return "AtomUI.Fonts.Inter";
            yield return "AtomUI.Fonts.JetBrainsMono";
        }
    }

    private string BuildDotNetCliCommand()
    {
        var version = GalleryVersionInfo.Version;
        return string.Join(Environment.NewLine, SelectedPackages().Select(pkg => $"dotnet add package {pkg} --version {version}"));
    }

    private string BuildPackageReferenceXml()
    {
        var version = GalleryVersionInfo.Version;
        return string.Join(Environment.NewLine, SelectedPackages().Select(pkg => $"<PackageReference Include=\"{pkg}\" Version=\"{version}\" />"));
    }

    private string BuildQuickStartSnippet()
    {
        var sb = new StringBuilder();
        sb.AppendLine("builder.UseDesktopControls();");
        if (IncludeColorPicker) sb.AppendLine("builder.UseDesktopColorPicker();");
        if (IncludeDataGrid) sb.AppendLine("builder.UseDesktopDataGrid();");
        if (IncludeFonts)
        {
            sb.AppendLine("builder.UseAtomUIInterFont();");
            sb.AppendLine("builder.UseJetBrainsMonoFont();");
        }
        sb.Append("builder.UseInt();");
        return sb.ToString();
    }

    private void RaiseCommandsChanged()
    {
        this.RaisePropertyChanged(nameof(DotNetCliInstallCommand));
        this.RaisePropertyChanged(nameof(PackageReferenceInstallCommand));
        this.RaisePropertyChanged(nameof(QuickStartSetupSnippet));
    }
}

public sealed record PackageMatrixRow(string Package, string Role, string Status);
