using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values for <see cref="AbstractMenuPopupToken"/>.
/// Anchored to Figma Context menu (7884:49935): 8 DIP overlay radius, 4–6 DIP content padding,
/// 24/20 DIP item height, right-aligned muted shortcut text (<see cref="DesignToken.ColorTextTertiary"/>),
/// and active blue hover selection highlight (<see cref="IntToken.BlueSelectionBg"/>).
/// </summary>
public static class MenuPopupTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractMenuPopupToken token)
    {
        var lang      = context.Language;
        var overlay   = lang.GetOverlayRecipe(global);
        var selection = lang.GetSelectionRecipe(global);
        var isCompact = context.Variant.Density == DesignDensity.Compact;

        token.DangerItemColor         = global.ColorError;
        token.DangerItemHoverColor    = global.ColorErrorHover;
        token.GroupTitlePadding       = new Thickness(global.UniformlyPaddingSM, global.UniformlyPaddingXXS);
        token.ItemBg                  = overlay.Background;
        token.ItemBorderRadius        = global.BorderRadius;
        token.ItemColor               = global.ColorText;
        token.ItemDisabledColor       = global.ColorTextDisabled;
        token.ItemHeight              = isCompact ? 20.0 : 24.0;
        token.ItemHoverBg             = selection.ActiveBackground;
        token.ItemHoverColor          = selection.ActiveForeground;
        token.ItemIconMarginInlineEnd = global.UniformlyMarginXS;
        token.ItemIconSize            = global.IconSize;
        token.ItemMargin              = new Thickness(0, 0, global.UniformlyMarginXXS, 0);
        token.ItemPaddingInline       = new Thickness(isCompact ? 8 : 10, 0);
        token.KeyGestureColor         = global.ColorTextTertiary;
        token.MenuPopupBgColor        = overlay.Background;
        token.MenuPopupContentPadding = new Thickness(isCompact ? 4 : 6);
        token.MenuPopupMaxWidth       = 800;
        token.MenuPopupMinWidth       = 140;
        token.MenuPopupShadows        = BuildPopupShadows(in overlay);
        token.SeparatorItemHeight     = global.LineWidth + 8;
    }

    internal static BoxShadows BuildPopupShadows(in IntOverlayRecipe overlay)
    {
        var ring   = new BoxShadow { Spread = 1, Color = overlay.BorderColor };
        var shadow = overlay.Shadow;
        if (shadow.Count == 0)
        {
            return new BoxShadows(ring);
        }

        var rest = new BoxShadow[shadow.Count];
        for (var i = 0; i < shadow.Count; i++)
        {
            rest[i] = shadow[i];
        }

        return new BoxShadows(ring, rest);
    }
}
