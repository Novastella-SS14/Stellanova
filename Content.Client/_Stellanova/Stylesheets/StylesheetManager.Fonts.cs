using Content.Client._Stellanova.Stylesheets.Fonts;
using Content.Client.Stylesheets.Fonts;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface.RichText;

namespace Content.Client.Stylesheets;

public sealed partial class StylesheetManager
{
    [Dependency] private FontTagHijackHolder _fontTags = default!;

    private void ConfigureFontTags(NotoFontFamilyStack family)
    {
        // Speech markup explicitly selects a font, overriding the default UI style.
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
