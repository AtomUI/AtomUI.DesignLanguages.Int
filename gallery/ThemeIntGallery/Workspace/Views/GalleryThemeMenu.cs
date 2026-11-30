using System.ComponentModel;
using System.Windows.Input;
using AtomUI.Data;
using AtomUI.Desktop.Controls;
using AtomUI.Theme;
using AtomUI.Theme.Resources;
using AtomUI.Toolkits.GalleryBase.Shell;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using ThemeIntGallery.Localization;
using MenuItem = AtomUI.Desktop.Controls.MenuItem;

namespace ThemeIntGallery.Workspace.Views;

/// <summary>
/// Manages the dynamic submenus of the workspace Theme menu: Brand Color swatches, Neutral Color
/// (with disabled tooltip hint when fixed by the language), and Other Themes.
/// </summary>
internal sealed class GalleryThemeMenu : IDisposable
{
    private const string BrandColorGroupName = "ThemeBrandColor";
    private const string NeutralColorGroupName = "ThemeNeutralColor";
    private const string OtherThemeGroupName = "ThemeColor";

    private readonly GalleryWorkspaceViewModel _viewModel;
    private readonly MenuItem _brandColorItem;
    private readonly MenuItem _neutralColorItem;
    private readonly MenuItem _otherThemesItem;
    private readonly StableCommand _switchThemeCommand;
    private readonly StableCommand _setBrandColorCommand;
    private readonly StableCommand _setNeutralColorCommand;
    private readonly PropertyChangedEventHandler _propertyChangedHandler;
    private bool _disposed;
    private bool _rebuildPending;

    public GalleryThemeMenu(
        GalleryWorkspaceViewModel viewModel,
        MenuItem brandColorItem,
        MenuItem neutralColorItem,
        MenuItem otherThemesItem)
    {
        _viewModel              = viewModel;
        _brandColorItem         = brandColorItem;
        _neutralColorItem       = neutralColorItem;
        _otherThemesItem        = otherThemesItem;
        _switchThemeCommand     = new StableCommand(viewModel.SwitchThemeCommand);
        _setBrandColorCommand   = new StableCommand(viewModel.SetBrandColorCommand);
        _setNeutralColorCommand = new StableCommand(viewModel.SetNeutralColorCommand);

        Rebuild();
        _propertyChangedHandler = HandleViewModelPropertyChanged;
        viewModel.PropertyChanged += _propertyChangedHandler;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _viewModel.PropertyChanged -= _propertyChangedHandler;
    }

    private void HandleViewModelPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName is nameof(GalleryWorkspaceViewModel.AvailableThemes) or
            nameof(GalleryWorkspaceViewModel.CurrentThemeId) or
            nameof(GalleryWorkspaceViewModel.CurrentDesignLanguage) or
            nameof(GalleryWorkspaceViewModel.CanChooseBrandColor) or
            nameof(GalleryWorkspaceViewModel.BrandColor) or
            nameof(GalleryWorkspaceViewModel.CanChooseNeutralColor) or
            nameof(GalleryWorkspaceViewModel.NeutralColor))
        {
            ScheduleRebuild();
        }
    }

    private void ScheduleRebuild()
    {
        if (_disposed || _rebuildPending)
        {
            return;
        }

        _rebuildPending = true;
        Dispatcher.UIThread.Post(() =>
        {
            _rebuildPending = false;
            if (!_disposed)
            {
                Rebuild();
            }
        });
    }

    private void Rebuild()
    {
        var themes = _viewModel.AvailableThemes;
        RebuildBrandColors(themes);
        RebuildNeutralColors(themes);
        RebuildOtherThemes(themes);
    }

    private void RebuildBrandColors(IReadOnlyList<ThemeInfo> themes)
    {
        _brandColorItem.Items.Clear();
        var canChoose = _viewModel.CanChooseBrandColor;
        _brandColorItem.IsEnabled = canChoose;
        if (!canChoose || _viewModel.CurrentDesignLanguage is not { } language)
        {
            AtomUI.Desktop.Controls.ToolTip.SetShowOnDisabled(_brandColorItem, true);
            var tip = new Avalonia.Controls.TextBlock();
            tip.Bind(
                Avalonia.Controls.TextBlock.TextProperty,
                new DynamicResourceExtension(_viewModel.CurrentDesignLanguage is null
                    ? WorkspaceWindowLangResourceKind.MenuItemBrandColorNoLanguageHint
                    : WorkspaceWindowLangResourceKind.MenuItemBrandColorFixedHint));
            AtomUI.Desktop.Controls.ToolTip.SetTip(_brandColorItem, tip);
            return;
        }

        AtomUI.Desktop.Controls.ToolTip.SetTip(_brandColorItem, null);
        var baseTheme = FindBaseTheme(themes, language);
        var selected  = _viewModel.BrandColor ?? baseTheme?.AccentColor;
        foreach (var swatch in GalleryBrandSwatches.For(language, baseTheme?.Name ?? language, baseTheme?.AccentColor))
        {
            var item = new MenuItem
            {
                ToggleType       = MenuItemToggleType.Radio,
                GroupName        = BrandColorGroupName,
                IsChecked        = selected == swatch.Color,
                Command          = _setBrandColorCommand,
                CommandParameter = swatch.Color,
                Tag              = swatch.Color
            };
            item.Header = CreateHeader(swatch.Color, header => header.Text = swatch.Name);
            _brandColorItem.Items.Add(item);
        }

        _brandColorItem.Items.Add(new MenuSeparator());
        var reset = new MenuItem
        {
            Command          = _setBrandColorCommand,
            CommandParameter = null,
            IsEnabled        = _viewModel.BrandColor is not null
        };
        reset.Bind(
            MenuItem.HeaderProperty,
            new DynamicResourceExtension(WorkspaceWindowLangResourceKind.MenuItemBrandColorReset));
        _brandColorItem.Items.Add(reset);
    }

    private void RebuildNeutralColors(IReadOnlyList<ThemeInfo> themes)
    {
        _neutralColorItem.Items.Clear();
        var canChoose = _viewModel.CanChooseNeutralColor;
        _neutralColorItem.IsEnabled = canChoose;
        if (!canChoose || _viewModel.CurrentDesignLanguage is not { } language)
        {
            AtomUI.Desktop.Controls.ToolTip.SetShowOnDisabled(_neutralColorItem, true);
            var tip = new Avalonia.Controls.TextBlock();
            tip.Bind(
                Avalonia.Controls.TextBlock.TextProperty,
                new DynamicResourceExtension(_viewModel.CurrentDesignLanguage is null
                    ? WorkspaceWindowLangResourceKind.MenuItemNeutralColorNoLanguageHint
                    : WorkspaceWindowLangResourceKind.MenuItemNeutralColorFixedHint));
            AtomUI.Desktop.Controls.ToolTip.SetTip(_neutralColorItem, tip);
            return;
        }

        AtomUI.Desktop.Controls.ToolTip.SetTip(_neutralColorItem, null);
        var baseTheme = FindBaseTheme(themes, language);
        var selected  = _viewModel.NeutralColor;
        foreach (var swatch in GalleryNeutralSwatches.For(language, null))
        {
            var item = new MenuItem
            {
                ToggleType       = MenuItemToggleType.Radio,
                GroupName        = NeutralColorGroupName,
                IsChecked        = selected == swatch.Color,
                Command          = _setNeutralColorCommand,
                CommandParameter = swatch.Color,
                Tag              = swatch.Color
            };
            item.Header = CreateHeader(
                swatch.Color,
                header => header.Text = swatch.Name.Length > 0 ? swatch.Name : baseTheme?.Name ?? language);
            _neutralColorItem.Items.Add(item);
        }

        _neutralColorItem.Items.Add(new MenuSeparator());
        var reset = new MenuItem
        {
            Command          = _setNeutralColorCommand,
            CommandParameter = null,
            IsEnabled        = _viewModel.NeutralColor is not null
        };
        reset.Bind(
            MenuItem.HeaderProperty,
            new DynamicResourceExtension(WorkspaceWindowLangResourceKind.MenuItemNeutralColorReset));
        _neutralColorItem.Items.Add(reset);
    }

    private void RebuildOtherThemes(IReadOnlyList<ThemeInfo> themes)
    {
        _otherThemesItem.Items.Clear();
        foreach (var theme in themes)
        {
            if (theme.IsLanguageDefault)
            {
                continue;
            }

            if (theme.Language is not null &&
                !string.Equals(theme.Language, GalleryBrandSwatches.IntLanguageId, StringComparison.Ordinal))
            {
                continue;
            }

            var item = new MenuItem
            {
                ToggleType       = MenuItemToggleType.Radio,
                GroupName        = OtherThemeGroupName,
                IsChecked        = string.Equals(theme.Id, _viewModel.CurrentThemeId, StringComparison.Ordinal),
                Command          = _switchThemeCommand,
                CommandParameter = theme.Id,
                Tag              = theme.Id
            };
            item.Header = CreateHeader(theme.AccentColor, header => header.Text = theme.Name);
            _otherThemesItem.Items.Add(item);
        }

        _otherThemesItem.IsVisible = _otherThemesItem.Items.Count > 0;
    }

    private static ThemeInfo? FindBaseTheme(IReadOnlyList<ThemeInfo> themes, string key)
    {
        var separator = key.IndexOf('.');
        var language  = separator < 0 ? key : key[..separator];
        var defaultId = ThemeInfo.LanguageDefaultId(language);
        return themes.FirstOrDefault(theme => theme.Id == defaultId) ??
               themes.FirstOrDefault(theme => string.Equals(theme.Language, language, StringComparison.Ordinal));
    }

    private static Grid CreateHeader(Color? color, Action<Avalonia.Controls.TextBlock> configureText)
    {
        var header = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("*,Auto")
        };
        var text = new Avalonia.Controls.TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center
        };
        configureText(text);
        header.Children.Add(text);

        if (color is { } accent)
        {
            var swatch = new Border
            {
                Width               = 12,
                Height              = 12,
                Background          = new SolidColorBrush(accent),
                Margin              = new Thickness(12, 0, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment   = VerticalAlignment.Center,
                IsHitTestVisible    = false
            };
            TokenResourceBinder.CreateGlobalTokenBinding(swatch, Border.CornerRadiusProperty, SharedTokenKind.BorderRadiusXS);
            Grid.SetColumn(swatch, 1);
            header.Children.Add(swatch);
        }

        return header;
    }

    internal sealed class StableCommand(ICommand innerCommand) : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        public bool CanExecute(object? parameter) => innerCommand.CanExecute(parameter);

        public void Execute(object? parameter)
        {
            if (innerCommand.CanExecute(parameter))
            {
                innerCommand.Execute(parameter);
            }
        }
    }
}
