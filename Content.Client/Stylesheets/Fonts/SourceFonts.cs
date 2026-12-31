using System.Numerics;
using System.Text;
using Content.Client.Resources;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;

namespace Content.Client.Stylesheets.Fonts;

internal static class SourceFonts
{
    // Verdana Bold can be supplied by a local resource mount.
    public static Font HudDefault(IResourceCache cache, int size)
    {
        const string verdana = "/Fonts/Verdana/verdanab.ttf";
        const string fallback = "/Fonts/DejaVuSans/DejaVuSans-Bold.ttf";
        const string symbols = "/Fonts/NotoSans/NotoSansSymbols2-Regular.ttf";
        return cache.GetFont(cache.ContentFileExists(verdana)
            ? new[] { verdana, fallback, symbols }
            : new[] { fallback, symbols }, size);
    }
}

internal sealed class ShadowFont(Font inner) : Font
{
    public override int GetAscent(float scale) => inner.GetAscent(scale);
    public override int GetDescent(float scale) => inner.GetDescent(scale);
    public override int GetHeight(float scale) => inner.GetHeight(scale);
    public override int GetLineHeight(float scale) => inner.GetLineHeight(scale);

    public override CharMetrics? GetCharMetrics(Rune rune, float scale, bool fallback = true)
        => inner.GetCharMetrics(rune, scale, fallback);

    public override float DrawChar(DrawingHandleBase handle, Rune rune, Vector2 baseline, float scale,
        Color color, bool fallback = true)
    {
        inner.DrawChar(handle, rune, baseline + Vector2.One, scale, Color.Black.WithAlpha(color.A), fallback);
        return inner.DrawChar(handle, rune, baseline, scale, color, fallback);
    }

    public override float DrawCharOutline(DrawingHandleBase handle, Rune rune, Vector2 baseline, float scale,
        TextOutline outline, bool fallback = true)
        => inner.DrawCharOutline(handle, rune, baseline, scale, outline, fallback);
}
