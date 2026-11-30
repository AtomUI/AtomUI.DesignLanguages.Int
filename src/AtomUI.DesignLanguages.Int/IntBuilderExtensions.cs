using AtomUI.Generated.AtomUIDesignLanguagesInt;
using AtomUI.Theme.Languages;

namespace AtomUI.DesignLanguages.Int;

/// <summary>
/// Application builder entry points for enabling the JetBrains Int UI design language.
/// </summary>
public static class IntBuilderExtensions
{
    /// <summary>
    /// Enables the Int design language. Add value packages for enabled control packages inside
    /// <paramref name="configure"/> (for example,
    /// <c>builder.UseInt(language =&gt; language.AddDesktopControls())</c>).
    /// </summary>
    public static IAtomUIBuilder UseInt(
        this IAtomUIBuilder builder,
        Action<DesignLanguageBuilder<IntLanguage>>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        DesignLanguageRegistration.Register(builder.Theme);
        configure?.Invoke(new DesignLanguageBuilder<IntLanguage>(builder));
        return builder;
    }
}
