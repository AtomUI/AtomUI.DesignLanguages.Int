using System.Globalization;
using AtomUI.Icons.Int;
using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace ThemeIntGallery.Controls;

/// <summary>
/// Converts an <see cref="IntIconKind"/> value into a fresh <see cref="PathIcon"/> instance for
/// declarative data templates without coupling ViewModels to Avalonia visual controls.
/// </summary>
public sealed class IntIconKindToIconConverter : IValueConverter
{
    /// <summary>
    /// Shared stateless converter instance.
    /// </summary>
    public static IntIconKindToIconConverter Instance { get; } = new();

    /// <inheritdoc />
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is IntIconKind kind)
        {
            return new IntIconProvider(kind).ProvideValue(null!) as PathIcon;
        }

        return null;
    }

    /// <inheritdoc />
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
