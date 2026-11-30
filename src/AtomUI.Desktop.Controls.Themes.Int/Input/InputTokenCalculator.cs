using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// Shared Int UI form-field global token helper used by inputs, selects, combo boxes,
/// numeric editors, and date/time pickers so every field shares identical height, 4 DIP radius,
/// crisp 1px resting border, hover border darkening, and 2px outer focus ring.
/// </summary>
internal static class InputTokenCalculator
{
    public static void CalculateGlobal(in TokenEvaluationContext<IntToken> context, DesignToken global)
    {
        var field = context.Language.GetFieldRecipe(global, context.Variant);
        global.InputActiveBorderColor = field.ActiveBorderColor;
        global.ColorPrimaryHover      = field.HoverBorderColor;
        global.ColorBorder            = field.BorderColor;
        global.ColorBgContainer       = field.Background;
        global.BorderRadiusMD         = field.CornerRadius;
        global.BorderRadiusLG         = field.CornerRadius;
        global.BorderRadiusSM         = field.CornerRadius;
    }

    public static (bool Transparent, bool Bottom) CalculateFieldGlobal(
        in TokenEvaluationContext<IntToken> context,
        DesignToken global)
    {
        CalculateGlobal(in context, global);
        return (false, false);
    }
}
