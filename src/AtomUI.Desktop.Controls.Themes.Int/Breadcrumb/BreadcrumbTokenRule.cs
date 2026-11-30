using AtomUI.DesignLanguages.Int;
using AtomUI.Theme.Languages;
using Avalonia;

namespace AtomUI.Desktop.Controls.Themes.Int;

/// <summary>
/// JetBrains Int UI values for <see cref="BreadcrumbToken"/>.
/// Grade B harmonized editor/navigation bar breadcrumb with secondary ancestors, crisp primary leaf,
/// and <see cref="IntToken.ToolbarHoverBg"/> hover pill.
/// </summary>
[ControlTokenRule]
internal sealed class BreadcrumbTokenRule : IControlTokenRule<IntToken, BreadcrumbToken>
{
    public void Apply(in TokenEvaluationContext<IntToken> context, ControlTokenTarget<BreadcrumbToken> target)
    {
        var token  = target.Own;
        var global = target.Global;
        var lang   = context.Language;

        token.ItemColor                    = global.ColorTextSecondary;
        token.LastItemColor                = global.ColorText;
        token.LinkColor                    = global.ColorTextSecondary;
        token.LinkHoverColor               = global.ColorText;
        token.LinkHoverBgColor             = lang.ToolbarHoverBg;
        token.SeparatorColor               = global.ColorTextTertiary;
        token.SeparatorMargin              = new Thickness(global.UniformlyMarginXXS, 0);
        token.BreadcrumbItemContentPadding = new Thickness(global.UniformlyPaddingXXS, 2);
    }
}
