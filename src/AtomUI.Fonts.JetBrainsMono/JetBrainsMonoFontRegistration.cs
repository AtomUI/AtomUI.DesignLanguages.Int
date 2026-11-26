using System.Runtime.CompilerServices;
using Avalonia.Media;

namespace AtomUI.Fonts.JetBrainsMono;

internal static class JetBrainsMonoFontRegistration
{
    private static readonly ConditionalWeakTable<FontManager, HashSet<Uri>> RegisteredManagers = new();

    public static void EnsureRegistered(FontManager fontManager)
    {
        ArgumentNullException.ThrowIfNull(fontManager);
        var key = new Uri(JetBrainsMonoFontConstants.CollectionUri, UriKind.Absolute);
        var registered = RegisteredManagers.GetValue(fontManager, static _ => []);
        lock (registered)
        {
            if (registered.Contains(key))
            {
                return;
            }

            fontManager.AddFontCollection(new JetBrainsMonoFontCollection());
            registered.Add(key);
        }
    }
}
