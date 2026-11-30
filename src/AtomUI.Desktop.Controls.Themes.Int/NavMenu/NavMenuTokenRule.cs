using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.DesignLanguages.Int.Palettes;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="NavMenuToken"/>.
/// Grade B harmonized desktop navigation menu using Int UI selection, 3px active indicator,
/// crisp 4 DIP item pills, and authentic dark tool-window surfaces (<see cref="IntToken.Gray2"/>).
/// </summary>
[ControlTokenRule]
internal sealed class NavMenuTokenRule : IControlTokenRule<IntToken, NavMenuToken>
{
    private static readonly Color s_darkSelectionBg = Color.Parse("#2E436E");

    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<NavMenuToken> target)
    {
        var token     = target.Own;
        var global    = target.Global;
        var lang      = context.Language;
        var overlay   = lang.GetOverlayRecipe(global);
        var selection = lang.GetSelectionRecipe(global);
        var isCompact = context.Variant.Density == DesignDensity.Compact;

        token.ActiveBarScaleX = 1.0d;
        token.ActiveBarHeight = lang.TabUnderlineHeight;
        token.ItemContentMargin = new Thickness(
            global.UniformlyMarginXXS,
            0,
            global.UniformlyMarginXXS,
            global.UniformlyMarginXXS);

        token.ItemBorderRadius            = global.BorderRadius;
        token.SubMenuItemBorderRadius     = global.BorderRadius;
        token.ItemColor                   = global.ColorText;
        token.ItemHoverColor              = global.ColorText;
        token.HorizontalItemHoverColor    = global.ColorText;
        token.GroupTitleColor             = global.ColorTextTertiary;
        token.ItemBg                      = global.ColorBgContainer;
        token.ItemHoverBg                 = selection.HoverBackground;
        token.ItemActiveBg                = lang.ToolbarPressedBg;
        token.SubMenuItemBg               = Colors.Transparent;
        token.ItemSelectedBg              = selection.ActiveBackground;
        token.ItemSelectedColor = ColorContrast.OnSurface(selection.ActiveForeground,
            token.ItemSelectedBg, global.ColorBgContainer);
        token.HorizontalItemSelectedBg    = Colors.Transparent;
        token.HorizontalItemSelectedColor = ColorContrast.OnSurface(global.ColorPrimaryText,
            token.HorizontalItemSelectedBg, global.ColorBgContainer);

        // Disabled
        token.ItemDisabledColor = global.ColorTextDisabled;

        // Danger
        token.DangerItemColor         = global.ColorError;
        token.DangerItemHoverColor    = global.ColorErrorHover;
        token.DangerItemSelectedColor = global.ColorError;
        token.DangerItemActiveBg      = global.ColorErrorBg;
        token.DangerItemSelectedBg    = global.ColorErrorBg;

        token.ItemContentPadding   = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXXS);
        token.ItemMargin           = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.ItemHeight           = isCompact ? 28.0 : 32.0;
        token.GroupTitleLineHeight = global.ControlHeight;
        token.CollapsedWidth       = global.ControlHeight * 2;
        token.InlineCollapsedWidth = 44.0;
        token.IconMargin           = new Thickness(0, 0, global.UniformlyMarginXS, 0);
        token.CollapsedIconSize    = global.IconSizeLG;
        token.GroupTitleFontSize   = global.FontSizeSM;

        // Dark nav surface (anchored to Int Dark neutral scale Gray2/Gray3/Gray12)
        token.DarkMenuBg                  = lang.Gray2;
        token.DarkMenuPopupBg             = lang.Gray2;
        token.DarkSubMenuItemBg           = Colors.Transparent;
        token.DarkItemBg                  = Colors.Transparent;
        token.DarkItemColor               = lang.Gray12;
        token.DarkGroupTitleColor         = lang.Gray7;
        token.DarkItemDisabledColor       = lang.Gray6;
        token.DarkItemHoverColor          = lang.Gray12;
        token.DarkItemHoverBg             = lang.Gray3;
        token.DarkItemSelectedBg          = context.Variant.IsDark ? lang.BlueSelectionBg : s_darkSelectionBg;
        token.DarkItemSelectedColor = ColorContrast.OnSurface(lang.Gray12, token.DarkItemSelectedBg, token.DarkMenuBg);
        token.DarkDangerItemColor         = global.ColorError;
        token.DarkDangerItemHoverColor    = global.ColorErrorHover;
        token.DarkDangerItemSelectedBg    = global.ColorError;
        token.DarkDangerItemActiveBg      = global.ColorErrorActive;
        token.DarkDangerItemSelectedColor = IntColorPalette.SelectReadableOnSolid(
            token.DarkDangerItemSelectedBg, activeBackground: token.DarkDangerItemActiveBg);

        // Horizontal bar & submenus
        token.MenuHorizontalHeight       = isCompact ? 32.0 : 36.0;
        token.HorizontalItemMargin       = new Thickness(global.UniformlyPaddingSM, 0);
        token.HorizontalLineHeight       = token.MenuHorizontalHeight;
        token.HorizontalItemBorderRadius = global.BorderRadius;
        token.HorizontalItemHoverBg      = lang.ToolbarHoverBg;

        token.MenuArrowSize = global.FontSize / 7 * 5;
        token.MenuSubMenuBg = overlay.Background;
        token.ItemIconSize  = global.IconSize;

        token.MenuPopupMinWidth               = 160.0;
        token.MenuPopupMaxWidth               = 800.0;
        token.MenuPopupMaxHeight              = token.ItemHeight * 8;
        token.TopLevelItemPopupMarginToAnchor = global.UniformlyMarginXXS;

        token.MenuPopupBg               = overlay.Background;
        token.MenuPopupShadows          = MenuPopupTokenCalculator.BuildPopupShadows(in overlay);
        token.MenuPopupContentPadding   = new Thickness(isCompact ? 4 : 6);
        token.VerticalItemsPanelSpacing = 2;
        token.VerticalChildItemsMargin  = new Thickness(0, 0, 0, global.UniformlyMarginXXS);

        token.InlineItemIndentUnit       = isCompact ? 16.0 : 18.0;
        token.VerticalMenuContentPadding = new Thickness(0, global.UniformlyMarginXXS, 0, 0);

        token.ItemSelectedPathColor      = token.ItemSelectedColor;
        token.ItemPressedBg              = token.ItemSelectedBg;
        token.DarkItemSelectedPathColor  = token.DarkItemSelectedColor;
        token.DarkItemPressedBg          = token.DarkItemSelectedBg;
        token.HorizontalActiveBarColor   = token.HorizontalItemSelectedColor;
    }
}
