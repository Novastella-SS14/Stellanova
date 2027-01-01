using Content.Client._Stellanova.Stylesheets.Fonts;
using Content.Client.Stylesheets.Fonts;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface.RichText;

namespace Content.Client.Stylesheets;

/// <summary>
/// Connects rich text to the active UI font family. Explicit font tags in speech
/// override the panel style, so changing the stylesheet alone leaves mixed metrics.
/// </summary>
public sealed partial class StylesheetManager
{
    [Dependency] private FontTagHijackHolder _fontTags = default!;

    private void ConfigureFontTags(NotoFontFamilyStack family)
    {
        // Reuse the common sizes during layout and drawing. Only the speech hint
        // has a fixed size. Other font IDs fall through to the engine's prototypes.
        var normal = family.GetFont(FontTag.DefaultSize);
        var cache = IoCManager.Resolve<IResourceCache>();
        var speech = SourceFonts.CenterPrintText(cache, SourceFonts.SpeechSize);
        _fontTags.Hijack = (id, size) => id.Id switch
        {
            FontTag.DefaultFont or BoldTag.BoldFont => size == FontTag.DefaultSize ? normal : family.GetFont(size),
            SourceFonts.HintFontId => speech,
            _ => null,
        };
    }
}
