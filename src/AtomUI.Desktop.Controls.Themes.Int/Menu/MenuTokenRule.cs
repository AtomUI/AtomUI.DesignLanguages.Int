using AtomUI.Media;
using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="MenuToken"/>.
/// Grade A anchored to Figma Context menu (7884:49935) and Main window menu bar (217:51116).
/// </summary>
[ControlTokenRule]
internal sealed class MenuTokenRule : IControlTokenRule<IntToken, MenuToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<MenuToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var lang   = context.Language;

        MenuPopupTokenCalculator.Calculate(in context, global, token);

        token.TopLevelItemBg         = Colors.Transparent;
        token.TopLevelItemHoverBg    = lang.ToolbarHoverBg;
        token.TopLevelItemSelectedBg = lang.ToolbarSelectedBg;
        token.TopLevelItemSelectedColor = ColorContrast.OnSurface(global.ColorText,
            token.TopLevelItemSelectedBg, global.ColorBgContainer);

        token.TopLevelItemColor         = global.ColorText;
        token.TopLevelItemHoverColor    = global.ColorText;

        token.TopLevelItemBorderRadiusSM = global.BorderRadiusSM;
        token.TopLevelItemBorderRadius   = global.BorderRadius;
        token.TopLevelItemBorderRadiusLG = global.BorderRadius;

        token.TopLevelItemFontSize   = global.FontSize;
        token.TopLevelItemFontSizeSM = global.FontSizeSM;
        token.TopLevelItemFontSizeLG = global.FontSizeLG;

        token.TopLevelItemLineHeight   = global.FontHeight;
        token.TopLevelItemLineHeightSM = global.FontHeightSM;
        token.TopLevelItemLineHeightLG = global.FontHeightLG;

        token.TopLevelItemPaddingSM = new Thickness(
            global.UniformlyPaddingXXS,
            Math.Max((global.ControlHeightSM - token.TopLevelItemLineHeightSM) / 2, 0));
        token.TopLevelItemPadding = new Thickness(
            global.UniformlyPaddingXS,
            Math.Max((global.ControlHeight - token.TopLevelItemLineHeight) / 2, 0));
        token.TopLevelItemPaddingLG = new Thickness(
            global.UniformlyPaddingSM,
            Math.Max((global.ControlHeightLG - token.TopLevelItemLineHeightLG) / 2, 0));

        token.TopLevelItemPopupMarginToAnchor = global.UniformlyMarginXXS;
    }
}
