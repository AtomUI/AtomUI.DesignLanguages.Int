using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using AtomUI.Icons.Int;
using ReactiveUI;
using ThemeIntGallery.Commands;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// AtomUI <see cref="BindableTreeItemNode"/> displayed in the project tree of <see cref="SplitterPage"/>.
/// </summary>
public sealed class SplitterWorkspaceNode : BindableTreeItemNode
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SplitterWorkspaceNode"/> class.
    /// </summary>
    public SplitterWorkspaceNode(
        string name,
        IntIconKind iconKind,
        string? previewCode,
        IReadOnlyList<SplitterWorkspaceNode>? children = null,
        bool isExpanded = false)
    {
        Name        = name;
        IconKind    = iconKind;
        PreviewCode = previewCode;
        Header      = name;
        ItemKey     = new EntityKey(name);
        Value       = name;
        IsExpanded  = isExpanded;
        IsLeaf      = children is null || children.Count == 0;
        if (children is not null)
        {
            foreach (var child in children)
            {
                Children.Add(child);
            }
        }
    }

    /// <summary>
    /// Gets the node display name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the Int UI icon kind for this node.
    /// </summary>
    public IntIconKind IconKind { get; }

    /// <summary>
    /// Gets the optional source preview displayed in the adjacent editor pane.
    /// </summary>
    public string? PreviewCode { get; }
}

/// <summary>
/// ViewModel for <see cref="SplitterPage"/> coordinating project tree selection, editor preview,
/// and tool-window option menu commands.
/// </summary>
public sealed class SplitterPageViewModel : ShowCasePageViewModel
{
    private readonly SplitterWorkspaceNode _appAxamlNode;
    private readonly SplitterWorkspaceNode _programCsNode;
    private readonly SplitterWorkspaceNode _workspaceRootNode;
    private SplitterWorkspaceNode? _selectedNode;
    private string _toolWindowStatusText = "Select a file in the Project tree or drag the 16 DIP splitter rail.";

    /// <summary>
    /// Initializes a new instance of the <see cref="SplitterPageViewModel"/> class.
    /// </summary>
    public SplitterPageViewModel(IScreen hostScreen)
        : base(hostScreen, SplitterPage.Route)
    {
        _appAxamlNode = new SplitterWorkspaceNode(
            "App.axaml",
            IntIconKind.FileTypesText,
            "<Application xmlns=\"https://github.com/avaloniaui\"\n" +
            "             xmlns:atom=\"https://atomui.net\">\n" +
            "    <Application.Styles>\n" +
            "        <atom:AtomUITheme DesignLanguage=\"Int\" />\n" +
            "    </Application.Styles>\n" +
            "</Application>");

        _programCsNode = new SplitterWorkspaceNode(
            "Program.cs",
            IntIconKind.ActionsReformatCode,
            "appBuilder.WithFontInter()\n" +
            "    .WithFontJetBrainsMono()\n" +
            "    .UseAtomUI(builder =>\n" +
            "    {\n" +
            "        builder.UseDesktopControls();\n" +
            "        builder.UseInt(language => language.AddDesktopControls());\n" +
            "    });");

        _workspaceRootNode = new SplitterWorkspaceNode(
            "Workspace",
            IntIconKind.NodesFolder,
            "// Workspace root — 2 source files configured for AtomUI Int UI.\n" +
            "// Select App.axaml or Program.cs to inspect its code.",
            [_appAxamlNode, _programCsNode],
            isExpanded: true);

        _programCsNode.IsSelected = true;
        WorkspaceNodes            = [_workspaceRootNode];
        _selectedNode             = _programCsNode;

        InvokeOptionCommand = new RelayCommand<string>(HandleOption);
    }

    /// <summary>
    /// Gets the root items bound to the project <see cref="TreeView"/>.
    /// </summary>
    public IReadOnlyList<SplitterWorkspaceNode> WorkspaceNodes { get; }

    /// <summary>
    /// Gets or sets the currently selected node in the project tree.
    /// </summary>
    public SplitterWorkspaceNode? SelectedNode
    {
        get => _selectedNode;
        set
        {
            if (!ReferenceEquals(_selectedNode, value))
            {
                this.RaiseAndSetIfChanged(ref _selectedNode, value);
                this.RaisePropertyChanged(nameof(ActiveDocumentTitle));
                this.RaisePropertyChanged(nameof(ActiveDocumentCode));
                if (value is not null)
                {
                    ToolWindowStatusText = $"Opened {value.Name} in editor pane.";
                }
            }
        }
    }

    /// <summary>
    /// Gets the active editor header title.
    /// </summary>
    public string ActiveDocumentTitle => _selectedNode?.Name ?? "Program.cs";

    /// <summary>
    /// Gets the active editor preview code.
    /// </summary>
    public string ActiveDocumentCode => _selectedNode?.PreviewCode ?? _programCsNode.PreviewCode!;

    /// <summary>
    /// Gets the live status caption for the horizontal tool-window demo.
    /// </summary>
    public string ToolWindowStatusText
    {
        get => _toolWindowStatusText;
        private set => this.RaiseAndSetIfChanged(ref _toolWindowStatusText, value);
    }

    /// <summary>
    /// Gets the command invoked by the tool-window options dropdown menu.
    /// </summary>
    public RelayCommand<string> InvokeOptionCommand { get; }

    private void HandleOption(string option)
    {
        switch (option)
        {
            case "ExpandAll":
                _workspaceRootNode.IsExpanded = true;
                ToolWindowStatusText          = "Tool window option: expanded Workspace tree.";
                break;
            case "CollapseAll":
                _workspaceRootNode.IsExpanded = false;
                ToolWindowStatusText          = "Tool window option: collapsed Workspace tree.";
                break;
            case "OpenEntryPoint":
                _workspaceRootNode.IsExpanded = true;
                SelectedNode                  = _programCsNode;
                ToolWindowStatusText          = "Tool window option: focused entry point Program.cs.";
                break;
            default:
                ToolWindowStatusText = $"Tool window option: {option}.";
                break;
        }
    }
}
