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
        var whisper = SourceFonts.BudgetLabel(cache, 11);
        var emote = SourceFonts.BudgetLabel(cache, FontTag.DefaultSize);
        _fontTags.Hijack = (id, size) => id.Id switch
        {
            FontTag.DefaultFont or BoldTag.BoldFont => size == FontTag.DefaultSize ? normal : family.GetFont(size),
            SourceFonts.HintFontId when size == 11 => whisper,
            SourceFonts.HintFontId when size == FontTag.DefaultSize => emote,
            SourceFonts.HintFontId => SourceFonts.BudgetLabel(cache, size),
            _ => null,
        };
    }
}
