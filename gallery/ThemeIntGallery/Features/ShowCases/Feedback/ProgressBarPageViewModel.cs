using AtomUI.Controls;
using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// ViewModel for <see cref="ProgressBarPage"/> managing interactive progress stepping, cancellation, and reset.
/// </summary>
public sealed class ProgressBarPageViewModel : ShowCasePageViewModel
{
    private double _indexingValue = 64;
    private double _compileValue = 82;
    private bool _indexingStopped;
    private bool _compileCancelled;

    public double IndexingValue
    {
        get => _indexingValue;
        private set
        {
            this.RaiseAndSetIfChanged(ref _indexingValue, value);
            RaiseIndexingProperties();
        }
    }

    public double CompileValue
    {
        get => _compileValue;
        private set
        {
            this.RaiseAndSetIfChanged(ref _compileValue, value);
            RaiseCompileProperties();
        }
    }

    public ProgressStatus IndexingStatus => _indexingStopped
        ? ProgressStatus.Exception
        : _indexingValue >= 100 ? ProgressStatus.Success : ProgressStatus.Normal;

    public string IndexingLabel => _indexingStopped
        ? "Indexing stopped"
        : _indexingValue >= 100 ? "Index up to date" : "Indexing...";

    public ProgressStatus CompileStatus => _compileCancelled
        ? ProgressStatus.Exception
        : _compileValue >= 100 ? ProgressStatus.Success : ProgressStatus.Normal;

    public string CompileTitle => _compileCancelled
        ? "Compilation cancelled"
        : _compileValue >= 100
            ? "Compiled AtomUI.Desktop.Controls.Themes.Int"
            : "Compiling AtomUI.Desktop.Controls.Themes.Int";

    public string CompileHint => _compileCancelled
        ? "Click Stop again to resume token rule compilation."
        : $"{(int)Math.Round(119 * _compileValue / 100.0)} of 119 control token rules evaluated";

    public string StatusBarText => _indexingStopped
        ? "Indexing paused"
        : _indexingValue >= 100 ? "Ready" : "Updating indexes...";

    public RelayCommand ToggleIndexingCommand { get; }
    public RelayCommand ToggleCompileCommand { get; }
    public RelayCommand StepProgressCommand { get; }
    public RelayCommand ResetProgressCommand { get; }

    public ProgressBarPageViewModel(IScreen hostScreen)
        : base(hostScreen, ProgressBarPage.Route)
    {
        ToggleIndexingCommand = new RelayCommand(() =>
        {
            _indexingStopped = !_indexingStopped;
            RaiseIndexingProperties();
        });

        ToggleCompileCommand = new RelayCommand(() =>
        {
            _compileCancelled = !_compileCancelled;
            RaiseCompileProperties();
        });

        StepProgressCommand = new RelayCommand(() =>
        {
            _indexingStopped  = false;
            _compileCancelled = false;
            IndexingValue     = Math.Min(100, _indexingValue + 15);
            CompileValue      = Math.Min(100, _compileValue + 15);
        });

        ResetProgressCommand = new RelayCommand(() =>
        {
            _indexingStopped  = false;
            _compileCancelled = false;
            IndexingValue     = 64;
            CompileValue      = 82;
        });
    }

    private void RaiseIndexingProperties()
    {
        this.RaisePropertyChanged(nameof(IndexingStatus));
        this.RaisePropertyChanged(nameof(IndexingLabel));
        this.RaisePropertyChanged(nameof(StatusBarText));
    }

    private void RaiseCompileProperties()
    {
        this.RaisePropertyChanged(nameof(CompileStatus));
        this.RaisePropertyChanged(nameof(CompileTitle));
        this.RaisePropertyChanged(nameof(CompileHint));
    }
}
