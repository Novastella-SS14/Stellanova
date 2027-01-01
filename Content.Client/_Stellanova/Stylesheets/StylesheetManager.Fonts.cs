using Content.Client.Stylesheets.Fonts;
using Robust.Client.UserInterface.RichText;

namespace Content.Client.Stylesheets;

public sealed partial class StylesheetManager
{
    [Dependency] private FontTagHijackHolder _fontTags = default!;

    private void ConfigureFontTags(NotoFontFamilyStack family)
    {
        // Speech markup explicitly selects a font, overriding the default UI style.
        var normal = family.GetFont(FontTag.DefaultSize);
        _fontTags.Hijack = (id, size) => id.Id switch
        {
            FontTag.DefaultFont or BoldTag.BoldFont => size == FontTag.DefaultSize ? normal : family.GetFont(size),
            _ => null,
        };
    }
}
