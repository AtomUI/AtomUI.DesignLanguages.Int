using AtomUI.Desktop.Controls;
using ReactiveUI;

namespace ThemeIntGallery.Features.ShowCases;

/// <summary>
/// Descriptive metadata for one scrollbar theme specimen inside <see cref="ScrollViewerPage"/>.
/// </summary>
public sealed record ScrollBarThemeSpecimen(string Title, string ThumbPaletteSummary);

/// <summary>
/// ViewModel for <see cref="ScrollViewerPage"/> keeping the scrollable font-size <see cref="Select"/>
/// and companion <see cref="ListBox"/> synchronized without imperative code-behind event ping-pong.
/// </summary>
public sealed class ScrollViewerPageViewModel : ShowCasePageViewModel
{
    private static readonly string[] FontSizeLabels =
    [
        "8", "9", "10", "11", "12", "13", "14", "15", "16", "18", "20", "24", "28", "32"
    ];

    private readonly SelectOption[] _fontSizeOptions;
    private ISelectOption? _selectedFontSizeOption;
    private int _selectedFontSizeIndex = 5;

    /// <summary>
    /// Gets the Light scrollbar specimen metadata.
    /// </summary>
    public ScrollBarThemeSpecimen LightSpecimen { get; } = new(
        "Light Theme · 8px Pill Scrollbar (r=4)",
        "Default thumb: #D9D9D9 · Hovered thumb: #7B7C7D");

    /// <summary>
    /// Gets the Dark scrollbar specimen metadata.
    /// </summary>
    public ScrollBarThemeSpecimen DarkSpecimen { get; } = new(
        "Dark Theme · 8px Pill Scrollbar (r=4)",
        "Default thumb: #48494B · Hovered thumb: #595A5C");

    /// <summary>
    /// Gets the font-size options bound to <see cref="Select"/>.
    /// </summary>
    public IReadOnlyList<SelectOption> FontSizeOptions => _fontSizeOptions;

    /// <summary>
    /// Gets the font-size labels bound to the companion scrollable <see cref="ListBox"/>.
    /// </summary>
    public IReadOnlyList<string> FontSizes => FontSizeLabels;

    /// <summary>
    /// Gets or sets the selected option in the font-size <see cref="Select"/>.
    /// </summary>
    public ISelectOption? SelectedFontSizeOption
    {
        get => _selectedFontSizeOption;
        set
        {
            if (ReferenceEquals(_selectedFontSizeOption, value))
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedFontSizeOption, value);
            var label = value?.Header?.ToString();
            if (!string.IsNullOrEmpty(label))
            {
                var index = Array.IndexOf(FontSizeLabels, label);
                if (index >= 0 && index != _selectedFontSizeIndex)
                {
                    this.RaiseAndSetIfChanged(ref _selectedFontSizeIndex, index, nameof(SelectedFontSizeIndex));
                }
            }

            this.RaisePropertyChanged(nameof(ActiveSizeLabel));
        }
    }

    /// <summary>
    /// Gets or sets the selected index in the companion scrollable <see cref="ListBox"/>.
    /// </summary>
    public int SelectedFontSizeIndex
    {
        get => _selectedFontSizeIndex;
        set
        {
            if (value < 0 || value >= _fontSizeOptions.Length || _selectedFontSizeIndex == value)
            {
                return;
            }

            this.RaiseAndSetIfChanged(ref _selectedFontSizeIndex, value);
            var option = _fontSizeOptions[value];
            if (!ReferenceEquals(_selectedFontSizeOption, option))
            {
                this.RaiseAndSetIfChanged(ref _selectedFontSizeOption, option, nameof(SelectedFontSizeOption));
            }

            this.RaisePropertyChanged(nameof(ActiveSizeLabel));
        }
    }

    /// <summary>
    /// Gets the formatted readout for the active font size.
    /// </summary>
    public string ActiveSizeLabel => $"Active size: {FontSizeLabels[_selectedFontSizeIndex]} pt";

    public ScrollViewerPageViewModel(IScreen hostScreen)
        : base(hostScreen, ScrollViewerPage.Route)
    {
        _fontSizeOptions = FontSizeLabels
            .Select(size => new SelectOption { Header = size })
            .ToArray();
        _selectedFontSizeOption = _fontSizeOptions[_selectedFontSizeIndex];
    }
}
