using AtomUI.Theme.Derivation;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;

namespace AtomUI.DesignLanguages.Int.TokenEvaluation;

/// <summary>
/// Single-pass global token evaluation entry for <see cref="IntLanguage"/>.
/// Applies Map rules, then Alias rules, then role alignment tokens read directly by controls.
/// </summary>
internal static class GlobalTokenRules
{
    internal static void Apply(in DesignVariant variant, IntToken language, DesignToken token)
    {
        MapTokenRules.Apply(in variant, language, token);
        AliasTokenRules.Apply(in variant, language, token);
        PrimarySurface.ApplyOverrides(token);

        // Role tokens read by control templates in place of raw seeds
        token.BorderRadiusMD         = token.BorderRadius;
        token.InputActiveBorderColor = language.FocusOutlineColor;
    }
}
