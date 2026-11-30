using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace ThemeIntGallery.Controls;

/// <summary>
/// Renders paired live AtomUI controls inside isolated <see cref="ThemeConfigProvider"/> scopes
/// for Int Light and Int Dark, reading surface and border values exclusively from AtomUI tokens.
/// Supports either a single shared <see cref="ShowcaseTemplate"/> (with optional per-pane
/// <see cref="LightDataContext"/> and <see cref="DarkDataContext"/>) or explicit
/// <see cref="LightContent"/> / <see cref="DarkContent"/> subtrees.
/// </summary>
public partial class DualThemeShowcase : UserControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ShowcaseTemplate"/> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ShowcaseTemplateProperty =
        AvaloniaProperty.Register<DualThemeShowcase, IDataTemplate?>(nameof(ShowcaseTemplate));

    /// <summary>
    /// Identifies the <see cref="LightDataContext"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> LightDataContextProperty =
        AvaloniaProperty.Register<DualThemeShowcase, object?>(nameof(LightDataContext));

    /// <summary>
    /// Identifies the <see cref="DarkDataContext"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> DarkDataContextProperty =
        AvaloniaProperty.Register<DualThemeShowcase, object?>(nameof(DarkDataContext));

    /// <summary>
    /// Identifies the <see cref="LightContent"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> LightContentProperty =
        AvaloniaProperty.Register<DualThemeShowcase, object?>(nameof(LightContent));

    /// <summary>
    /// Identifies the <see cref="DarkContent"/> property.
    /// </summary>
    public static readonly StyledProperty<object?> DarkContentProperty =
        AvaloniaProperty.Register<DualThemeShowcase, object?>(nameof(DarkContent));

    /// <summary>
    /// Identifies the <see cref="Orientation"/> property.
    /// </summary>
    public static readonly StyledProperty<Orientation> OrientationProperty =
        AvaloniaProperty.Register<DualThemeShowcase, Orientation>(nameof(Orientation), Orientation.Horizontal);

    /// <summary>
    /// Identifies the <see cref="PanePadding"/> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> PanePaddingProperty =
        AvaloniaProperty.Register<DualThemeShowcase, Thickness>(nameof(PanePadding), new Thickness(20));

    /// <summary>
    /// Gets or sets a shared template materialized independently inside both the Light and Dark theme scopes.
    /// </summary>
    public IDataTemplate? ShowcaseTemplate
    {
        get => GetValue(ShowcaseTemplateProperty);
        set => SetValue(ShowcaseTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the data context supplied to the Light pane when <see cref="ShowcaseTemplate"/> is set.
    /// Falls back to the inherited <see cref="StyledElement.DataContext"/> when <see langword="null"/>.
    /// </summary>
    public object? LightDataContext
    {
        get => GetValue(LightDataContextProperty);
        set => SetValue(LightDataContextProperty, value);
    }

    /// <summary>
    /// Gets or sets the data context supplied to the Dark pane when <see cref="ShowcaseTemplate"/> is set.
    /// Falls back to the inherited <see cref="StyledElement.DataContext"/> when <see langword="null"/>.
    /// </summary>
    public object? DarkDataContext
    {
        get => GetValue(DarkDataContextProperty);
        set => SetValue(DarkDataContextProperty, value);
    }

    /// <summary>
    /// Gets or sets direct content for the Light pane when <see cref="ShowcaseTemplate"/> is not used.
    /// </summary>
    public object? LightContent
    {
        get => GetValue(LightContentProperty);
        set => SetValue(LightContentProperty, value);
    }

    /// <summary>
    /// Gets or sets direct content for the Dark pane when <see cref="ShowcaseTemplate"/> is not used.
    /// </summary>
    public object? DarkContent
    {
        get => GetValue(DarkContentProperty);
        set => SetValue(DarkContentProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the Light and Dark panes are arranged side-by-side or stacked vertically.
    /// </summary>
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    /// <summary>
    /// Gets or sets the inner padding applied to both the Light and Dark panes.
    /// </summary>
    public Thickness PanePadding
    {
        get => GetValue(PanePaddingProperty);
        set => SetValue(PanePaddingProperty, value);
    }

    #endregion

    private static readonly object StatelessTemplateToken = new();

    public DualThemeShowcase()
    {
        InitializeComponent();
        LightProvider.Config = GalleryThemeConfigs.IntLight;
        DarkProvider.Config  = GalleryThemeConfigs.IntDark;
        ApplyOrientation(Orientation);
        SyncPresenters();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == OrientationProperty && PaneGrid is not null)
        {
            ApplyOrientation(Orientation);
        }
        else if (change.Property == ShowcaseTemplateProperty ||
                 change.Property == LightDataContextProperty ||
                 change.Property == DarkDataContextProperty ||
                 change.Property == LightContentProperty ||
                 change.Property == DarkContentProperty ||
                 change.Property == DataContextProperty)
        {
            SyncPresenters();
        }
    }

    private void SyncPresenters()
    {
        if (LightPresenter is null || DarkPresenter is null)
        {
            return;
        }

        if (ShowcaseTemplate is not null)
        {
            LightPresenter.ContentTemplate = ShowcaseTemplate;
            LightPresenter.Content         = ResolveTemplateContent(LightDataContext);
            DarkPresenter.ContentTemplate  = ShowcaseTemplate;
            DarkPresenter.Content          = ResolveTemplateContent(DarkDataContext);
        }
        else
        {
            LightPresenter.ContentTemplate = null;
            LightPresenter.Content         = LightContent;
            DarkPresenter.ContentTemplate  = null;
            DarkPresenter.Content          = DarkContent;
        }
    }

    private object? ResolveTemplateContent(object? explicitDataContext)
    {
        var context = explicitDataContext ?? DataContext;
        if (context is not null)
        {
            return context;
        }

        return ShowcaseTemplate?.Match(StatelessTemplateToken) == true
            ? StatelessTemplateToken
            : null;
    }

    private void ApplyOrientation(Orientation orientation)
    {
        PaneGrid.ColumnDefinitions.Clear();
        PaneGrid.RowDefinitions.Clear();

        if (orientation == Orientation.Horizontal)
        {
            PaneGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            PaneGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Grid.SetColumn(LightProvider, 0);
            Grid.SetRow(LightProvider, 0);
            Grid.SetColumn(DarkProvider, 1);
            Grid.SetRow(DarkProvider, 0);
        }
        else
        {
            PaneGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            PaneGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetColumn(LightProvider, 0);
            Grid.SetRow(LightProvider, 0);
            Grid.SetColumn(DarkProvider, 0);
            Grid.SetRow(DarkProvider, 1);
        }
    }
}
