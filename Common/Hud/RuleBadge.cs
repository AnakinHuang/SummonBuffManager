using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.UI;

namespace SummonBuffManager.Common.Hud;

// Same collection pixel geometry as LMC RiskMark; passive, no hitbox.
internal sealed class RuleBadge : UIElement
{
    private static readonly Color Outline = new(12, 18, 29);
    private static readonly Color Symbol = new(255, 235, 235);
    private readonly Color fill;

    internal RuleBadge(RuleMark mark)
    {
        fill = (mark & RuleMark.Rejected) != 0 ? new Color(185, 72, 72) : SummonBuffManager.Accent;
        Width.Set(14, 0);
        Height.Set(14, 0);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        DrawAt(spriteBatch, GetDimensions().ToRectangle(), fill);
    }

    internal static void DrawAt(SpriteBatch spriteBatch, Rectangle r, RuleMark mark, float opacity = 1f) =>
        DrawAt(spriteBatch, r, (mark & RuleMark.Rejected) != 0 ? new Color(185, 72, 72) : SummonBuffManager.Accent, opacity);

    private static void DrawAt(SpriteBatch spriteBatch, Rectangle r, Color fill, float opacity = 1f)
    {
        DrawFrame(spriteBatch, r, fill, opacity);
        var pixel = TextureAssets.MagicPixel.Value;
        int x = r.X, y = r.Y;
        spriteBatch.Draw(pixel, new Rectangle(x + 6, y + 3, 2, 5), Symbol * opacity);
        spriteBatch.Draw(pixel, new Rectangle(x + 6, y + 9, 2, 2), Symbol * opacity);
    }

    internal static void DrawFrame(SpriteBatch spriteBatch, Rectangle r, Color fill, float opacity)
    {
        var pixel = TextureAssets.MagicPixel.Value;
        int x = r.X, y = r.Y;
        spriteBatch.Draw(pixel, new Rectangle(x + 2, y, 10, 14), Outline * opacity);
        spriteBatch.Draw(pixel, new Rectangle(x, y + 2, 14, 10), Outline * opacity);
        spriteBatch.Draw(pixel, new Rectangle(x + 3, y + 1, 8, 12), fill * opacity);
        spriteBatch.Draw(pixel, new Rectangle(x + 1, y + 3, 12, 8), fill * opacity);
    }
}
