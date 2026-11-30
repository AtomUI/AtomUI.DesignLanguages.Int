using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.DesignLanguages.Int;

/// <summary>Pure-value form-field roles shared across inputs, combo boxes, pickers, and numeric controls.</summary>
public readonly struct IntFieldRecipe
{
    internal IntFieldRecipe(IntToken language, DesignToken global, DesignVariant variant)
    {
        // Figma Input Field (7399:46601), Dropdown (7944:74565), Combobox (7944:74746), Search (7070:146048):
        // Light fill=#FFFFFF / disabled=#F7F8FA / border=#C9CCD6; Dark fill=#2B2D30 / border=#4E5157.
        Background           = variant.IsDark ? language.Gray2 : global.ColorBgContainer;
        HoverBackground      = Background;
        ActiveBackground     = Background;
        DisabledBackground   = variant.IsDark ? language.Gray2 : language.Gray13;
        BorderColor          = global.ColorBorder;
        HoverBorderColor     = variant.IsDark ? language.Gray7 : Color.Parse("#A8ADBD");
        ActiveBorderColor    = language.FocusOutlineColor;
        ErrorBorderColor     = global.ColorError;
        ErrorFocusOutline    = language.ErrorFocusOutlineColor;
        WarningBorderColor   = global.ColorWarning;
        WarningFocusOutline  = language.WarningFocusOutlineColor;
        CornerRadius         = new CornerRadius(language.ControlOutlineRadius);
        ControlHeight        = global.ControlHeight;
        ControlHeightSM      = global.ControlHeightSM;
        ControlHeightLG      = global.ControlHeightLG;
    }

    public Color Background { get; }
    public Color HoverBackground { get; }
    public Color ActiveBackground { get; }
    public Color DisabledBackground { get; }
    public Color BorderColor { get; }
    public Color HoverBorderColor { get; }
    public Color ActiveBorderColor { get; }
    public Color ErrorBorderColor { get; }
    public Color ErrorFocusOutline { get; }
    public Color WarningBorderColor { get; }
    public Color WarningFocusOutline { get; }
    public CornerRadius CornerRadius { get; }
    public double ControlHeight { get; }
    public double ControlHeightSM { get; }
    public double ControlHeightLG { get; }
}

/// <summary>Pure-value active/inactive selection roles shared across trees, lists, and menus.</summary>
public readonly struct IntSelectionRecipe
{
    internal IntSelectionRecipe(IntToken language, DesignToken global)
    {
        HoverBackground          = global.ControlItemBgHover;
        ActiveBackground         = language.BlueSelectionBg;
        ActiveHoverBackground    = global.ControlItemBgActiveHover;
        InactiveBackground       = language.BlueSelectionInactiveBg;
        ActiveForeground         = global.ControlItemColorActive;
        InactiveForeground       = global.ColorText;
        ItemCornerRadius         = global.BorderRadius;
    }

    public Color HoverBackground { get; }
    public Color ActiveBackground { get; }
    public Color ActiveHoverBackground { get; }
    public Color InactiveBackground { get; }
    public Color ActiveForeground { get; }
    public Color InactiveForeground { get; }
    public CornerRadius ItemCornerRadius { get; }
}

/// <summary>Pure-value floating overlay roles shared across menus, popups, tooltips, and dialogs.</summary>
public readonly struct IntOverlayRecipe
{
    internal IntOverlayRecipe(IntToken language, DesignToken global)
    {
        Background   = global.ColorBgElevated;
        BorderColor  = language.PopupBorderColor;
        Shadow       = language.PopupShadow;
        CornerRadius = global.BorderRadiusLG;
    }

    public Color Background { get; }
    public Color BorderColor { get; }
    public BoxShadows Shadow { get; }
    public CornerRadius CornerRadius { get; }
}

/// <summary>Pure-value Table/DataGrid roles aligned with Figma Table (node 8022:79218).</summary>
public readonly struct IntTableRecipe
{
    internal IntTableRecipe(IntToken language, DesignToken global, DesignVariant variant)
    {
        var isCompact = variant.Density == DesignDensity.Compact;
        HeaderBackground           = variant.IsDark ? language.Gray2 : global.ColorBgContainer;
        HeaderForeground           = global.ColorText;
        RowBackground              = variant.IsDark ? language.Gray2 : global.ColorBgContainer;
        RowHoverBackground         = global.ControlItemBgHover;
        RowSelectedBackground      = language.BlueSelectionBg;
        RowSelectedHoverBackground = global.ControlItemBgActiveHover;
        RowSelectedForeground      = global.ControlItemColorActive;
        BorderColor                = global.ColorBorderSecondary;
        CornerRadius               = global.BorderRadius;
        CellPadding                = isCompact ? new Thickness(8, 3) : new Thickness(10, 5);
        CellPaddingMedium          = isCompact ? new Thickness(8, 2) : new Thickness(8, 4);
        CellPaddingSmall           = new Thickness(6, 2);
    }

    public Color HeaderBackground { get; }
    public Color HeaderForeground { get; }
    public Color RowBackground { get; }
    public Color RowHoverBackground { get; }
    public Color RowSelectedBackground { get; }
    public Color RowSelectedHoverBackground { get; }
    public Color RowSelectedForeground { get; }
    public Color BorderColor { get; }
    public CornerRadius CornerRadius { get; }
    public Thickness CellPadding { get; }
    public Thickness CellPaddingMedium { get; }
    public Thickness CellPaddingSmall { get; }
}
