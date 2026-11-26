using AtomUI.Desktop.Controls;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia;

namespace IntGallery.Features.ShowCases;

public sealed record TableSampleRow(string Component, string FigmaNode, string Grade, string Package);

public partial class TableDataGridPage : GalleryReactiveUserControl<ShowCasePageViewModel>
{
    public const string Route = "TableDataGrid";

    public static DataGridFieldId ComponentField { get; } = new(nameof(TableSampleRow.Component));
    public static DataGridFieldId NodeField { get; } = new(nameof(TableSampleRow.FigmaNode));
    public static DataGridFieldId GradeField { get; } = new(nameof(TableSampleRow.Grade));
    public static DataGridFieldId PackageField { get; } = new(nameof(TableSampleRow.Package));

    private static readonly TableSampleRow[] SampleRows =
    [
        new("Button", "733:46953", "Grade A", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Input field", "3622:84458", "Grade A", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Combo box", "3595:81748", "Grade A", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Checkbox", "3590:81582", "Grade A", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Tab", "1114:53696", "Grade A", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Tree", "1113:52835", "Grade A", "AtomUI.Desktop.Controls.Themes.Int"),
        new("Table", "8022:79218", "Grade A", "AtomUI.Desktop.Controls.DataGrid.Themes.Int"),
        new("Popup", "58:8661", "Grade A", "AtomUI.Desktop.Controls.Themes.Int"),
        new("ColorPicker", "Extension", "Grade B", "AtomUI.Desktop.Controls.ColorPicker.Themes.Int"),
        new("Pagination", "Extension", "Grade B", "AtomUI.Desktop.Controls.DataGrid.Themes.Int")
    ];

    public TableDataGridPage()
    {
        InitializeComponent();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        var descriptor = DataGridLocalSourceDescriptor.For<TableSampleRow>(static row => DataGridRowKey.FromString(row.Component))
            .Field(ComponentField, static row => row.Component)
            .Field(NodeField, static row => row.FigmaNode)
            .Field(GradeField, static row => row.Grade)
            .Field(PackageField, static row => row.Package);
        SpecTableGrid.ItemsSource = DataGridLocalSource<TableSampleRow>.Create(SampleRows, descriptor);
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        var source = SpecTableGrid.ItemsSource;
        SpecTableGrid.ItemsSource = null;
        (source as IDisposable)?.Dispose();
        base.OnDetachedFromVisualTree(e);
    }
}
