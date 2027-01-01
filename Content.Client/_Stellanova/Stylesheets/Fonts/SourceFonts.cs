using Content.Client.Resources;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;

namespace Content.Client._Stellanova.Stylesheets.Fonts;

internal static class SourceFonts
{
    // Verdana Bold can be supplied by a local resource mount.
    public static Font HudDefault(IResourceCache cache, int size)
    {
        const string verdana = "/Fonts/Verdana/verdanab.ttf";
        const string fallback = "/Fonts/_Stellanova/DejaVuSans/DejaVuSans-Bold.ttf";
        const string symbols = "/Fonts/NotoSans/NotoSansSymbols2-Regular.ttf";
        var font = cache.GetFont(cache.ContentFileExists(verdana)
            ? new[] { verdana, fallback, symbols }
            : new[] { fallback, symbols }, size);

        return new ShadowFont(font);
    }
}
