using AtomUI.Desktop.Controls;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;

namespace ThemeIntGallery.Features.ShowCases;

public sealed record DataGridSampleRow(string Component, string Category, string Tier, string Package);

public partial class DataGridPage : GalleryReactiveUserControl<ShowCasePageViewModel<DataGridPage>>
{
    public const string Route = "DataGrid";

    public static DataGridFieldId ComponentField { get; } = new(nameof(DataGridSampleRow.Component));
    public static DataGridFieldId NodeField { get; } = new(nameof(DataGridSampleRow.Category));
    public static DataGridFieldId GradeField { get; } = new(nameof(DataGridSampleRow.Tier));
    public static DataGridFieldId PackageField { get; } = new(nameof(DataGridSampleRow.Package));

    private static readonly DataGridSampleRow[] SampleRows =
    [
        new("Button", "General", "Core", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Input field", "Data Entry", "Core", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Combo box", "Data Entry", "Core", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Checkbox", "Data Entry", "Core", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Tab", "Navigation", "Core", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Tree", "Data Display", "Core", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Table", "Data Display", "Optional", "AtomUI.Desktop.Controls.DataGrid.Themes.Int"),
        new("Popup", "Feedback", "Core", "AtomUI.Desktop.Controls.Themes.Int"),
        new("ColorPicker", "Data Entry", "Optional", "AtomUI.Desktop.Controls.ColorPicker.Themes.Int"),
        new("Pagination", "Navigation", "Optional", "AtomUI.Desktop.Controls.DataGrid.Themes.Int")
    ];

    public DataGridPage()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        var descriptor = DataGridLocalSourceDescriptor.For<DataGridSampleRow>(static row => DataGridRowKey.FromString(row.Component))
            .Field(ComponentField, static row => row.Component)
            .Field(NodeField, static row => row.Category)
            .Field(GradeField, static row => row.Tier)
            .Field(PackageField, static row => row.Package);
        SpecDataGrid.ItemsSource = DataGridLocalSource<DataGridSampleRow>.Create(SampleRows, descriptor);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        var source = SpecDataGrid.ItemsSource;
        SpecDataGrid.ItemsSource = null;
        (source as IDisposable)?.Dispose();
        base.OnDetachedFromVisualTree(e);
    }
}
