using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Represents a source file entry inside the interactive IDE chrome preview on <see cref="WindowPage"/>.
/// </summary>
public sealed record ProjectFileItem(string FileName, string CodePreview);

/// <summary>
/// Per-theme interactive state for one IDE main-window chrome preview pane.
/// </summary>
public sealed class MiniIdeWindowViewModel : ReactiveObject
{
    private readonly string _themeLabel;
    private string _branchName = "release/6.0";
    private ProjectFileItem? _selectedFile;
    private string _editorPreview = string.Empty;

    /// <summary>
    /// Gets the selectable files in the project sidebar.
    /// </summary>
    public IReadOnlyList<ProjectFileItem> Files { get; }

    /// <summary>
    /// Gets the active branch displayed in the title bar dropdown.
    /// </summary>
    public string BranchName
    {
        get => _branchName;
        private set => this.RaiseAndSetIfChanged(ref _branchName, value);
    }

    /// <summary>
    /// Gets or sets the selected project file in the sidebar.
    /// </summary>
    public ProjectFileItem? SelectedFile
    {
        get => _selectedFile;
        set
        {
            if (EqualityComparer<ProjectFileItem?>.Default.Equals(_selectedFile, value))
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedFile, value);
            if (value is not null)
            {
                EditorPreview = value.CodePreview;
            }
        }
    }

    /// <summary>
    /// Gets the live editor snippet displayed beside the project sidebar.
    /// </summary>
    public string EditorPreview
    {
        get => _editorPreview;
        private set => this.RaiseAndSetIfChanged(ref _editorPreview, value);
    }

    /// <summary>
    /// Switches the active branch displayed in the mini title bar.
    /// </summary>
    public RelayCommand<string> SelectBranchCommand { get; }

    /// <summary>
    /// Runs the simulated build/run action for this preview pane.
    /// </summary>
    public RelayCommand RunCommand { get; }

    public MiniIdeWindowViewModel(string themeLabel)
    {
        _themeLabel = themeLabel;
        Files =
        [
            new("IntLanguage.cs", "public sealed class IntLanguage : DesignLanguage<IntToken>"),
            new("IntToken.cs", "public partial class IntToken : LanguageToken"),
            new("IntRecipes.cs", "public static class IntRecipes // Field, Overlay, Table")
        ];

        _selectedFile  = Files[0];
        _editorPreview = _selectedFile.CodePreview;

        SelectBranchCommand = new RelayCommand<string>(branch =>
        {
            BranchName    = branch;
            EditorPreview = $"// Checked out {branch}{Environment.NewLine}{SelectedFile?.CodePreview}";
        });

        RunCommand = new RelayCommand(() =>
        {
            EditorPreview = $"// Running ThemeIntGallery ({_themeLabel}) on {BranchName} · Exit code 0";
        });
    }
}

/// <summary>
/// ViewModel for <see cref="WindowPage"/> managing Light/Dark chrome preview state and the 40 DIP title bar demo.
/// </summary>
public sealed class WindowPageViewModel : ShowCasePageViewModel
{
    private string _headerBranch = "release/6.0";
    private string _headerStatus = "Window content surface uses ColorBgContainer beneath the 40 DIP Int main title bar.";

    /// <summary>
    /// Gets the independent Light-pane IDE chrome ViewModel.
    /// </summary>
    public MiniIdeWindowViewModel LightPreview { get; } = new("Light");

    /// <summary>
    /// Gets the independent Dark-pane IDE chrome ViewModel.
    /// </summary>
    public MiniIdeWindowViewModel DarkPreview { get; } = new("Dark");

    /// <summary>
    /// Gets the branch name shown in the 40 DIP title bar composition preview.
    /// </summary>
    public string HeaderBranch
    {
        get => _headerBranch;
        private set => this.RaiseAndSetIfChanged(ref _headerBranch, value);
    }

    /// <summary>
    /// Gets the status feedback displayed beneath the 40 DIP title bar composition preview.
    /// </summary>
    public string HeaderStatus
    {
        get => _headerStatus;
        private set => this.RaiseAndSetIfChanged(ref _headerStatus, value);
    }

    /// <summary>
    /// Switches the branch in the 40 DIP header preview.
    /// </summary>
    public RelayCommand<string> SelectHeaderBranchCommand { get; }

    /// <summary>
    /// Records an action triggered from the 40 DIP header preview toolbar.
    /// </summary>
    public RelayCommand<string> TriggerHeaderActionCommand { get; }

    public WindowPageViewModel(IScreen hostScreen)
        : base(hostScreen, WindowPage.Route)
    {
        SelectHeaderBranchCommand = new RelayCommand<string>(branch =>
        {
            HeaderBranch = branch;
            HeaderStatus = $"Title bar branch switched to '{branch}'.";
        });

        TriggerHeaderActionCommand = new RelayCommand<string>(action =>
        {
            HeaderStatus = $"{action} triggered from the 40 DIP Int main title bar.";
        });
    }
}
