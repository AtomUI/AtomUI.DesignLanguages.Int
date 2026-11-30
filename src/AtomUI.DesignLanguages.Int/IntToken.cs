using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.DesignLanguages.Int;

/// <summary>
/// Int UI language-specific vocabulary for roles that do not have dedicated slots in <see cref="DesignToken"/>.
/// Control token rules read global roles from <see cref="DesignToken"/> first and read <see cref="IntToken"/>
/// only for Int-exclusive semantics (14-step neutral scale, inactive selection, 2px focus/validation rings,
/// dedicated editor palette, toolbar/tab indicators, and secondary button strokes).
/// </summary>
[LanguageDesignToken]
public partial class IntToken : LanguageDesignToken
{
    #region Neutral 14-step scale (Figma 305:26005)

    /// <summary>Neutral Gray 1 (#1E1F22 — darkest editor/container surface in dark mode).</summary>
    public partial Color Gray1 { get; set; }

    /// <summary>Neutral Gray 2 (#2B2D30 — panel/chrome surface in dark mode).</summary>
    public partial Color Gray2 { get; set; }

    /// <summary>Neutral Gray 3 (#393B40 — subtle divider and hover fill in dark mode).</summary>
    public partial Color Gray3 { get; set; }

    /// <summary>Neutral Gray 4 (#43454A — pressed fill and inactive selection in dark mode).</summary>
    public partial Color Gray4 { get; set; }

    /// <summary>Neutral Gray 5 (#4E5157 — primary control border in dark mode).</summary>
    public partial Color Gray5 { get; set; }

    /// <summary>Neutral Gray 6 (#5A5D63 — disabled text in dark mode).</summary>
    public partial Color Gray6 { get; set; }

    /// <summary>Neutral Gray 7 (#6F737A — tertiary text/placeholder in dark mode).</summary>
    public partial Color Gray7 { get; set; }

    /// <summary>Neutral Gray 8 (#868A91 — muted icon/mid neutral).</summary>
    public partial Color Gray8 { get; set; }

    /// <summary>Neutral Gray 9 (#9DA0A8 — secondary text in dark mode).</summary>
    public partial Color Gray9 { get; set; }

    /// <summary>Neutral Gray 10 (#B4B8BF — subtle border/disabled icon in light mode).</summary>
    public partial Color Gray10 { get; set; }

    /// <summary>Neutral Gray 11 (#CED0D6 — secondary border in light mode).</summary>
    public partial Color Gray11 { get; set; }

    /// <summary>Neutral Gray 12 (#DFE1E5 — primary text in dark mode / pressed fill in light mode).</summary>
    public partial Color Gray12 { get; set; }

    /// <summary>Neutral Gray 13 (#F7F8FA — panel/layout surface in light mode).</summary>
    public partial Color Gray13 { get; set; }

    /// <summary>Neutral Gray 14 (#FFFFFF — container/input surface in light mode).</summary>
    public partial Color Gray14 { get; set; }

    #endregion

    #region Semantic accent & active/inactive selection

    /// <summary>Resolved primary accent fill.</summary>
    public partial Color BlueAccent { get; set; }

    /// <summary>Resolved primary accent hover fill.</summary>
    public partial Color BlueAccentHover { get; set; }

    /// <summary>Resolved primary accent pressed fill.</summary>
    public partial Color BlueAccentActive { get; set; }

    /// <summary>Active (focused) row/item selection background (Tree/List/Table).</summary>
    public partial Color BlueSelectionBg { get; set; }

    /// <summary>Inactive (unfocused) row/item selection background (Tree/List/Table).</summary>
    public partial Color BlueSelectionInactiveBg { get; set; }

    #endregion

    #region Focus & validation outlines

    /// <summary>Primary 2px outer focus outline color.</summary>
    public partial Color FocusOutlineColor { get; set; }

    /// <summary>Standard outer focus outline width (2.0 DIP).</summary>
    public partial double FocusOutlineWidth { get; set; }

    /// <summary>Error + focused combined outline color (Component.errorFocusColor).</summary>
    public partial Color ErrorFocusOutlineColor { get; set; }

    /// <summary>Warning + focused combined outline color (Component.warningFocusColor).</summary>
    public partial Color WarningFocusOutlineColor { get; set; }

    #endregion

    #region Independent editor palette (INT-V02)

    /// <summary>Dedicated monospace code font family (JetBrains Mono primary with safe fallbacks).</summary>
    public partial FontFamily? FontFamilyCode { get; set; }

    /// <summary>Dedicated editor surface background, isolated from general UI surfaces.</summary>
    public partial Color EditorBackground { get; set; }

    /// <summary>Dedicated editor default code foreground.</summary>
    public partial Color EditorForeground { get; set; }

    /// <summary>Dedicated editor gutter background.</summary>
    public partial Color EditorGutterBackground { get; set; }

    /// <summary>Dedicated editor text selection background.</summary>
    public partial Color EditorSelectionBackground { get; set; }

    /// <summary>Dedicated editor caret-line highlight background.</summary>
    public partial Color EditorLineHighlightBackground { get; set; }

    /// <summary>Dedicated editor hairline border color.</summary>
    public partial Color EditorBorderColor { get; set; }

    #endregion

    #region Toolbar & Tab indicators

    /// <summary>Flat toolbar icon button hover background.</summary>
    public partial Color ToolbarHoverBg { get; set; }

    /// <summary>Flat toolbar icon button pressed background.</summary>
    public partial Color ToolbarPressedBg { get; set; }

    /// <summary>Flat toolbar toggle button selected background.</summary>
    public partial Color ToolbarSelectedBg { get; set; }

    /// <summary>Active tab underline indicator color.</summary>
    public partial Color TabUnderlineColor { get; set; }

    /// <summary>Inactive (unfocused) tab underline indicator color.</summary>
    public partial Color TabUnderlineInactiveColor { get; set; }

    /// <summary>Tab underline indicator thickness (3.0 DIP).</summary>
    public partial double TabUnderlineHeight { get; set; }

    #endregion

    #region Control-level geometry & overlays

    /// <summary>Default control outline corner radius (4.0 DIP).</summary>
    public partial double ControlOutlineRadius { get; set; }

    /// <summary>Floating popup/menu/dialog hairline border color.</summary>
    public partial Color PopupBorderColor { get; set; }

    /// <summary>Floating popup/menu/dialog drop shadow.</summary>
    public partial BoxShadows PopupShadow { get; set; }

    /// <summary>Secondary (default) button fill color.</summary>
    public partial Color ButtonSecondaryBg { get; set; }

    /// <summary>Secondary (default) button resting border color.</summary>
    public partial Color ButtonSecondaryBorder { get; set; }

    /// <summary>Secondary (default) button hover border color.</summary>
    public partial Color ButtonSecondaryHoverBorder { get; set; }

    /// <summary>Slim button / compact inline action height (24 DIP default, 22 DIP compact).</summary>
    public partial double SlimControlHeight { get; set; }

    #endregion

    /// <summary>Returns pure-value form-field roles derived from the effective global and Int tokens.</summary>
    public IntFieldRecipe GetFieldRecipe(DesignToken global, DesignVariant variant) =>
        new(this, global, variant);

    /// <summary>Returns pure-value selection roles (active vs inactive) for trees, lists, and tables.</summary>
    public IntSelectionRecipe GetSelectionRecipe(DesignToken global) =>
        new(this, global);

    /// <summary>Returns pure-value floating overlay roles for menus, popups, and dialogs.</summary>
    public IntOverlayRecipe GetOverlayRecipe(DesignToken global) =>
        new(this, global);

    /// <summary>Returns pure-value table/DataGrid roles aligned with Figma Table (8022:79218).</summary>
    public IntTableRecipe GetTableRecipe(DesignToken global, DesignVariant variant) =>
        new(this, global, variant);
}
