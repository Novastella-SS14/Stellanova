using Content.Client.Resources;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface.RichText;

namespace Content.Client._Stellanova.Stylesheets.Fonts;

/// <summary>
/// Chat markup can override the panel font, so changing the panel alone leaves parts
/// of a message with different metrics. Both paths use this font stack to keep the
/// speaker name and quoted speech aligned even when local fonts are unavailable.
/// </summary>
internal static class SourceFonts
{
    private const string FontDirectory = "/Fonts/_Stellanova/DejaVuSans/";
    public const string HintFontId = nameof(CenterPrintText);
    // 13 pt is about 17 px at 96 DPI, close to the 18 px Source preset.
    public const int SpeechSize = 13;

    public static Font CenterPrintText(IResourceCache cache, int size)
        => Load(cache, size, "/Fonts/Trebuchet/trebucbd.ttf", "/Fonts/NotoSans/NotoSans-Bold.ttf");

    public static Font HudDefault(IResourceCache cache, int size)
    {
        var font = Load(cache, size, "/Fonts/Verdana/verdanab.ttf", FontDirectory + "DejaVuSans-Bold.ttf");

        // FontTag.GetSizeForFontTag reads sizes only from VectorFont and StackedFont.
        // Wrapping any other size in ShadowFont would reset nested tags to the default.
        return size == FontTag.DefaultSize ? new ShadowFont(font) : font;
    }

    private static Font Load(IResourceCache cache, int size, string localFont, string fallback)
    {
        // Licensed system fonts are optional local mounts. Keep the bundled face
        // in the stack even when mounted to cover glyphs missing from the local font.
        const string symbols = "/Fonts/NotoSans/NotoSansSymbols2-Regular.ttf";
        return cache.GetFont(cache.ContentFileExists(localFont)
            ? new[] { localFont, fallback, symbols }
            : new[] { fallback, symbols }, size);
    }
}
