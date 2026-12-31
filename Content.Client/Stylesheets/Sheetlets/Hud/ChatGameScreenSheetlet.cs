using Content.Client.Resources;
using Content.Client.UserInterface.Screens;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using static Content.Client.Stylesheets.StylesheetHelpers;

namespace Content.Client.Stylesheets.Sheetlets.Hud;

[CommonSheetlet]
public sealed class ChatGameScreenSheetlet : Sheetlet<PalettedStylesheet>
{
    public override StyleRule[] GetRules(PalettedStylesheet sheet, object config)
    {
        // HudDefault uses Verdana Bold. A local resource mount can supply the licensed face.
        const string verdana = "/Fonts/Verdana/verdanab.ttf";
        const string fallback = "/Fonts/DejaVuSans/DejaVuSans-Bold.ttf";
        var chatFont = ResCache.GetFont(ResCache.ContentFileExists(verdana)
            ? new[] { verdana, fallback, "/Fonts/NotoSans/NotoSansSymbols2-Regular.ttf" }
            : new[] { fallback, "/Fonts/NotoSans/NotoSansSymbols2-Regular.ttf" }, 12);

        return
        [
            E<OutputPanel>().Class("ChatMessages").Font(chatFont),
            E()
                .Class(SeparatedChatGameScreen.StyleClassChatContainer)
                .Panel(new StyleBoxFlat(sheet.SecondaryPalette.Background)),
            E<OutputPanel>()
                .Class(SeparatedChatGameScreen.StyleClassChatOutput)
                .Panel(new StyleBoxFlat(sheet.SecondaryPalette.BackgroundDark)),
        ];
    }
}
