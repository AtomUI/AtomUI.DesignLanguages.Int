using Avalonia.Media.Fonts;

namespace AtomUI.Fonts.JetBrainsMono;

/// <summary>
/// Embedded Avalonia font collection providing the JetBrains Mono typeface.
/// </summary>
public sealed class JetBrainsMonoFontCollection : EmbeddedFontCollection
{
    /// <summary>
    /// Initializes a new instance of the <see cref="JetBrainsMonoFontCollection"/> class.
    /// </summary>
    public JetBrainsMonoFontCollection() : base(
        new Uri(JetBrainsMonoFontConstants.CollectionUri, UriKind.Absolute),
        new Uri("avares://AtomUI.Fonts.JetBrainsMono/Assets", UriKind.Absolute))
    {
    }
}
