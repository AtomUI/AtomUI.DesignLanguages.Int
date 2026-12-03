using System.Text;
using ReactiveUI;

namespace ThemeIntGallery.Features.Overview;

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
    public string PackageManagerInstallCommand => BuildPackageManagerCommand();
    public string QuickStartSetupSnippet => BuildQuickStartSnippet();

    public Uri UserManualUri { get; } = new(GalleryProjectLinks.UserManual);
    public Uri ApiDocsUri { get; } = new(GalleryProjectLinks.ApiDocs);
    public Uri IntUiKitUri { get; } = new(GalleryProjectLinks.IntUiKitFigma);
    public Uri IntUiIconsUri { get; } = new(GalleryProjectLinks.IntUiIconsFigma);
    public Uri GitHubUri { get; } = new(GalleryProjectLinks.GitHub);
    public Uri AtomUIUri { get; } = new(GalleryProjectLinks.Website);

    public OverviewViewModel(IScreen hostScreen)
    {
        HostScreen = hostScreen ?? throw new ArgumentNullException(nameof(hostScreen));
    }

    private IEnumerable<(string Id, string Version)> SelectedPackages()
    {
        var intVersion = GalleryVersionInfo.Version;
        yield return ("AtomUI.Desktop.Controls.Themes.Int", intVersion);
        if (IncludeColorPicker) yield return ("AtomUI.Desktop.Controls.ColorPicker.Themes.Int", intVersion);
        if (IncludeDataGrid) yield return ("AtomUI.Desktop.Controls.DataGrid.Themes.Int", intVersion);
        if (IncludeIcons) yield return ("AtomUI.Icons.Int", intVersion);
        if (IncludeFonts)
        {
            var fontsVersion = GalleryVersionInfo.AtomUIFontsVersion;
            yield return ("AtomUI.Fonts.Inter", fontsVersion);
            yield return ("AtomUI.Fonts.JetBrainsMono", fontsVersion);
        }
    }

    private string BuildDotNetCliCommand()
    {
        return string.Join(Environment.NewLine, SelectedPackages()
            .Select(package => $"dotnet add package {package.Id} --version {package.Version}"));
    }

    private string BuildPackageReferenceXml()
    {
        return string.Join(Environment.NewLine, SelectedPackages()
            .Select(package => $"<PackageReference Include=\"{package.Id}\" Version=\"{package.Version}\" />"));
    }

    private string BuildPackageManagerCommand()
    {
        return string.Join(Environment.NewLine, SelectedPackages()
            .Select(package => $"Install-Package {package.Id} -Version {package.Version}"));
    }

    private string BuildQuickStartSnippet()
    {
        var sb = new StringBuilder();
        sb.AppendLine("appBuilder");
        if (IncludeFonts)
        {
            sb.AppendLine("    .WithFontInter()");
            sb.AppendLine("    .WithFontJetBrainsMono()");
        }
        sb.AppendLine("    .UseAtomUI(builder =>");
        sb.AppendLine("    {");
        sb.AppendLine("        builder.UseDesktopControls();");
        if (IncludeColorPicker) sb.AppendLine("        builder.UseDesktopColorPicker();");
        if (IncludeDataGrid) sb.AppendLine("        builder.UseDesktopDataGrid();");
        sb.Append("        builder.UseInt(intLang => intLang.AddDesktopControls()");
        if (IncludeColorPicker) sb.Append(".AddDesktopColorPicker()");
        if (IncludeDataGrid) sb.Append(".AddDesktopDataGrid()");
        sb.AppendLine(");");
        sb.Append("    });");
        return sb.ToString();
    }

    private void RaiseCommandsChanged()
    {
        this.RaisePropertyChanged(nameof(DotNetCliInstallCommand));
        this.RaisePropertyChanged(nameof(PackageReferenceInstallCommand));
        this.RaisePropertyChanged(nameof(PackageManagerInstallCommand));
        this.RaisePropertyChanged(nameof(QuickStartSetupSnippet));
    }
}
