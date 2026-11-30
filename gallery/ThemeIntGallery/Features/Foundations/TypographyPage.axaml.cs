using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using AtomUI.Toolkits.GalleryBase.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using ThemeIntGallery.Features.ShowCases;

namespace ThemeIntGallery.Features.Foundations;

public partial class TypographyPage : GalleryReactiveUserControl<ShowCasePageViewModel<TypographyPage>>
{
    public const string Route = "Typography";

    public TypographyPage()
    {
        InitializeComponent();
        ApplyPreviewFont();
    }

    private void HandleFontSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyPreviewFont();
    }

    private void HandleFontSizeChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        ApplyPreviewFont();
    }

    private void HandlePreviewTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (LiveFontPreviewText is not null && CustomPreviewInput is not null)
        {
            LiveFontPreviewText.Text = CustomPreviewInput.Text;
        }
    }

    private void ApplyPreviewFont()
    {
        if (LiveFontPreviewText is null || FontFamilySelector is null || FontWeightSelector is null || FontSizeSlider is null)
        {
            return;
        }

        var familyUri = FontFamilySelector.SelectedIndex == 1
            ? JetBrainsMonoFontConstants.FontFamily
            : InterFontConstants.FontFamily;
        LiveFontPreviewText.SetCurrentValue(Avalonia.Controls.TextBlock.FontFamilyProperty, new FontFamily(familyUri));

        var weight = FontWeightSelector.SelectedIndex switch
        {
            1 => FontWeight.Medium,
            2 => FontWeight.SemiBold,
            3 => FontWeight.Bold,
            _ => FontWeight.Regular
        };
        LiveFontPreviewText.SetCurrentValue(Avalonia.Controls.TextBlock.FontWeightProperty, weight);

        var size = Math.Round(FontSizeSlider.Value);
        LiveFontPreviewText.SetCurrentValue(Avalonia.Controls.TextBlock.FontSizeProperty, size);
        if (FontSizeValueText is not null)
        {
            FontSizeValueText.Text = $"{size:0} px";
        }
    }
}
