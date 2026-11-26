using Avalonia.Media.Fonts;

namespace AtomUI.Fonts.Inter;

/// <summary>
/// Embedded Avalonia font collection providing the Inter UI typeface.
/// </summary>
public sealed class InterFontCollection : EmbeddedFontCollection
{
    /// <summary>
    /// Initializes a new instance of the <see cref="InterFontCollection"/> class.
    /// </summary>
    public InterFontCollection() : base(
        new Uri(InterFontConstants.CollectionUri, UriKind.Absolute),
        new Uri("avares://AtomUI.Fonts.Inter/Assets", UriKind.Absolute))
    {
    }
}
