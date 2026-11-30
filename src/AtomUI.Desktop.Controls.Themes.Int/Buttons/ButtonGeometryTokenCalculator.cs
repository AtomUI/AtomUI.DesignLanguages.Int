using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Derivation;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI values and sizing formulas of <see cref="AbstractButtonGeometryToken"/>.
/// Keeps standard 28/24 DIP and slim 24/22 DIP button heights with centered labels and 14/16/20 DIP icons.
/// </summary>
public static class ButtonGeometryTokenCalculator
{
    public static void Calculate(in TokenEvaluationContext<IntToken> context, DesignToken global, AbstractButtonGeometryToken token)
    {
        ButtonVariantTokenCalculator.Calculate(in context, global, token);

        token.RecipeVariants           = false;
        token.OutlineOnlyDefaultShadow = false;
        token.DisabledByOpacity        = false;
        token.DisabledOpacity          = 1.0;
        token.PressMoves               = false;
        token.UnderlineLinkOnHover     = true;
        token.UnderlineLinkAtRest      = false;

        token.BorderColorDisabled = global.ColorBorderSecondary;
        token.OnlyIconSizeSM      = global.IconSizeSM;
        token.OnlyIconSize        = global.IconSize;
        token.OnlyIconSizeLG      = global.IconSize; // Int UI uses 16 DIP icons inside 32 DIP Large buttons (20 DIP is reserved for stripe toolbars)
        token.IconMargin          = new Thickness(0, 0, global.UniformlyPaddingXXS, 0);
        token.IconEndMargin       = new Thickness(global.UniformlyPaddingXXS, 0, 0, 0);
    }

    public static double CalculateContentLineHeight(double fontSize) =>
        CalculatorUtils.CalculateLineHeight(fontSize) * fontSize;

    public static Thickness CalculateContentPadding(
        AbstractButtonGeometryToken token,
        DesignToken global,
        double lineHeight,
        CustomizableSizeType size)
    {
        var horizontal = size == CustomizableSizeType.Small
            ? global.ControlPaddingHorizontalSM
            : global.PaddingContentHorizontal;
        var height = GetControlHeight(token, global, size);
        return new Thickness(
            Math.Max(horizontal - global.LineWidth, 0),
            Math.Max((height - lineHeight) / 2.0 - global.LineWidth, 0));
    }

    public static Thickness CalculateIconPadding(
        AbstractButtonGeometryToken token,
        DesignToken global,
        double lineHeight,
        CustomizableSizeType size) =>
        new(Math.Max((GetControlHeight(token, global, size) - lineHeight) / 2.0 - global.LineWidth, 0));

    public static double GetControlHeight(
        AbstractButtonGeometryToken token,
        DesignToken global,
        CustomizableSizeType size) => size switch
    {
        CustomizableSizeType.Small => global.ControlHeightSM,
        CustomizableSizeType.Large => global.ControlHeightLG,
        _                          => global.ControlHeight
    };
}
