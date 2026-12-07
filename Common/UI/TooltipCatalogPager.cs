using System;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;

namespace AnakinsQoL.Internal;

// Hover-only keyboard paging, with no configuration writes or input detours.
internal sealed class TooltipCatalogPager
{
    private readonly TooltipCatalogPage page;
    private bool activeLast, upLast, downLast;
    internal string Text => page.Text;

    internal TooltipCatalogPager(string[] entries) => page = new TooltipCatalogPage(entries);

    internal void Update(bool hovered)
    {
        if (!hovered || !Main.hasFocus || Main.drawingPlayerChat || PlayerInput.WritingText)
        {
            activeLast = false;
            return;
        }
        float scale = Math.Max(0.1f, Main.UIScale);
        float lineHeight = Math.Max(20f, FontAssets.MouseText.Value.MeasureString("Ag").Y + 4f);
        int lines = Math.Clamp((int)((Main.screenHeight / scale - 100) / lineHeight), 2, 24);
        int capacity = Math.Clamp((lines - 14) / 2, 1, TooltipCatalogPage.DefaultPageSize);
        if (Main.screenWidth / scale < 480f) capacity = 1;
        page.Resize(capacity);
        var keys = Keyboard.GetState();
        bool up = keys.IsKeyDown(Keys.PageUp), down = keys.IsKeyDown(Keys.PageDown);
        if (activeLast)
        {
            if (up && !upLast && !down) page.Move(-1);
            if (down && !downLast && !up) page.Move(1);
        }
        activeLast = true;
        upLast = up;
        downLast = down;
    }
}
