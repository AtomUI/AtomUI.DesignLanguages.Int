using System.Collections.ObjectModel;
using AtomUI.Animations;
using AtomUI.DesignLanguages.Int.TokenEvaluation;
using AtomUI.Theme.DesignTokens;
using AtomUI.Theme.Languages;
using AtomUI.Theme.Schema;

namespace AtomUI.DesignLanguages.Int;

/// <summary>
/// JetBrains Int UI design language for AtomUI desktop applications.
/// Supports Light and Dark appearances with Default and Compact desktop densities, anchored to
/// Figma Int UI Kit (6222:73687) and IntelliJ Platform <c>idea/263.7307.200</c>.
/// </summary>
[DesignLanguage]
public sealed class IntLanguage : DesignLanguage<IntToken>
{
    private const string DefaultPrimaryHex = "#3574F0";

    private static readonly DesignLanguageAxes s_axes = new(
        IntStyles.All,
        IntStyles.Default,
        [DesignDensity.Default, DesignDensity.Compact],
        [DesignIdiom.Desktop],
        [GlobalTokenSchema.Get(nameof(DesignToken.ColorPrimary))])
    {
        SeedDerivations = new Dictionary<string, IReadOnlySet<string>>(StringComparer.Ordinal)
        {
            [nameof(DesignToken.ColorPrimary)] = new HashSet<string>(StringComparer.Ordinal)
            {
                nameof(DesignToken.ColorPrimaryHover),
                nameof(DesignToken.ColorPrimaryActive),
                nameof(DesignToken.ColorPrimaryBg),
                nameof(DesignToken.ColorPrimaryBgHover),
                nameof(DesignToken.ColorPrimaryBorder),
                nameof(DesignToken.ColorPrimaryBorderHover),
                nameof(DesignToken.ColorPrimaryTextHover),
                nameof(DesignToken.ColorPrimaryText),
                nameof(DesignToken.ColorPrimaryTextActive),
                nameof(DesignToken.SelectionBackground),
                nameof(DesignToken.ColorLink),
                nameof(DesignToken.ColorLinkHover),
                nameof(DesignToken.ColorLinkActive),
                nameof(DesignToken.ColorFocusBorder)
            }
        }
    };

    private static readonly IReadOnlyDictionary<string, string> s_defaultThemeSeeds =
        new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
        {
            [nameof(DesignToken.ColorPrimary)] = DefaultPrimaryHex
        });

    /// <inheritdoc />
    public override string Id => "Int";

    /// <summary>
    /// Motion scheme for JetBrains Int UI transitions and overlay choreography.
    /// </summary>
    public override MotionScheme MotionScheme => Motions.Default;

    private static class Motions
    {
        internal static readonly IntMotionScheme Default = new();
    }

    /// <summary>
    /// Returns <see cref="InteractionEffect.None"/> so Int UI controls render crisp desktop state
    /// transitions without Ant Design wave overlays or idle feedback decorators.
    /// </summary>
    public override InteractionEffect GetInteractionEffect(ControlTokenIdentity? owner, in DesignVariant variant) =>
        InteractionEffect.None;

    /// <inheritdoc />
    public override DesignLanguageAxes Axes => s_axes;

    /// <inheritdoc />
    public override IReadOnlyDictionary<string, string> DefaultThemeSeeds => s_defaultThemeSeeds;

    /// <inheritdoc />
    public override void DefineSeeds(in DesignVariant variant, DesignToken seed, IntToken languageSeed)
    {
        LanguageTokenRules.DefineSeeds(in variant, seed, languageSeed);
    }

    /// <inheritdoc />
    public override void DeriveLanguage(in DesignVariant variant, DesignToken seed, IntToken language)
    {
        LanguageTokenRules.Apply(in variant, seed, language);
    }

    /// <inheritdoc />
    public override void DeriveGlobal(in TokenEvaluationContext<IntToken> context, DesignToken token)
    {
        GlobalTokenRules.Apply(context.Variant, context.Language, token);
    }
}
