using AtomUI.Fonts.Inter;
using AtomUI.Fonts.JetBrainsMono;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Fonts;

namespace ThemeIntGallery.Tests;

public class FontContractTests
{
    [Fact]
    public void Inter_and_JetBrainsMono_embedded_collections_resolve_faces_and_glyphs()
    {
        AvaloniaTestApp.EnsureInitialized();

        FontManager.Current.TryGetGlyphTypeface(new Typeface(InterFontConstants.FontFamily), out var interFirst)
            .ShouldBeTrue();
        FontManager.Current.TryGetGlyphTypeface(new Typeface(JetBrainsMonoFontConstants.FontFamily), out var monoFirst)
            .ShouldBeTrue();

        // Repeated registration via public builder extension must preserve the existing collection instance.
        var dummyBuilder = AppBuilder.Configure<TestApplication>()
            .WithAtomUIInterFont()
            .WithJetBrainsMonoFont();
        dummyBuilder.ShouldNotBeNull();

        FontManager.Current.TryGetGlyphTypeface(new Typeface(InterFontConstants.FontFamily), out var interSecond)
            .ShouldBeTrue();
        FontManager.Current.TryGetGlyphTypeface(new Typeface(JetBrainsMonoFontConstants.FontFamily), out var monoSecond)
            .ShouldBeTrue();

        interSecond.ShouldBeSameAs(interFirst);
        monoSecond.ShouldBeSameAs(monoFirst);

        using var interCollection = new InterFontCollection();
        interCollection.TryGetFamilyTypefaces(InterFontConstants.FamilyName, out var interFaces).ShouldBeTrue();
        interFaces!.Count.ShouldBe(4);
        interCollection.TryGetGlyphTypeface(InterFontConstants.FamilyName, FontStyle.Normal, FontWeight.SemiBold, FontStretch.Normal, out var interSemi)
            .ShouldBeTrue();
        interSemi!.CharacterToGlyphMap.GetGlyph('A').ShouldNotBe((ushort)0);

        using var monoCollection = new JetBrainsMonoFontCollection();
        monoCollection.TryGetFamilyTypefaces(JetBrainsMonoFontConstants.FamilyName, out var monoFaces).ShouldBeTrue();
        monoFaces!.Count.ShouldBe(6);
        monoCollection.TryGetGlyphTypeface(JetBrainsMonoFontConstants.FamilyName, FontStyle.Italic, FontWeight.Bold, FontStretch.Normal, out var monoBoldItalic)
            .ShouldBeTrue();
        monoBoldItalic!.CharacterToGlyphMap.GetGlyph('0').ShouldNotBe((ushort)0);
    }
}
