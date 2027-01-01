using System.Numerics;
using System.Text;
using Robust.Client.Graphics;

namespace Content.Client._Stellanova.Stylesheets.Fonts;

/// <summary>
/// Adds the ChatFont shadow at the glyph level so plain and formatted text share
/// the effect without duplicating the chat rendering code. Only the shadow is offset.
/// Layout uses the original metrics so the extra pixel cannot change line wrapping.
/// </summary>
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
