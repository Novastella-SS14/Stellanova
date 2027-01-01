using Content.Client.Stylesheets.Stylesheets;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.RichText;

namespace Content.Client.Stylesheets;

public sealed partial class StylesheetManager
{
    [Dependency] private FontTagHijackHolder _fontTags = default!;

    private Stylesheet InitStellanovaStylesheet()
    {
        var sheet = new NanotrasenStylesheet(new BaseStylesheet.NoConfig(), this);
        var stylesheet = Init(sheet);

        // Speech tags override the panel font. Resolve both tags through the same family
        // so the speaker name and quoted text share the panel's metrics.
        var family = sheet.BaseFont;
        var normal = family.GetFont(FontTag.DefaultSize);
        _fontTags.Hijack = (id, size) => id.Id switch
        {
            FontTag.DefaultFont or BoldTag.BoldFont => size == FontTag.DefaultSize ? normal : family.GetFont(size),
            _ => null,
        };

        return stylesheet;
    }
}
