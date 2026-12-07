using AnakinsQoL.Internal;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader.Config.UI;
using Terraria.UI;
using Terraria.UI.Chat;

namespace SummonBuffManager.Common.Hud;

// Owned bool editor: preserve the native BooleanElement appearance and pending
// config Value semantics (tModLoader 1.4.4, MIT); add only a scoped tooltip.
public sealed class TrustedCatalogElement : ConfigElement<bool>
{
    private Asset<Texture2D> toggle;
    private TooltipCatalogPager pager;
    private string body, lastPage, combined;

    public override void OnBind()
    {
        base.OnBind();
        toggle = Main.Assets.Request<Texture2D>("Images/UI/Settings_Toggle");
        pager = new TooltipCatalogPager(NativeCompactPolicy.TrustedCatalog.Split('\n'));
        body = TooltipFunction?.Invoke() ?? "";
        TooltipFunction = () =>
        {
            if (lastPage != pager.Text)
            {
                lastPage = pager.Text;
                combined = body + "\n" + lastPage;
            }
            return combined;
        };
        OnLeftClick += (_, _) => Value = !Value;
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        pager?.Update(IsMouseHovering);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        CalculatedStyle d = GetDimensions();
        ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value,
            Value ? Lang.menu[126].Value : Lang.menu[124].Value,
            new Vector2(d.X + d.Width - 60, d.Y + 8), Color.White, 0f, Vector2.Zero, new Vector2(0.8f));
        Texture2D tex = toggle.Value;
        int width = (tex.Width - 2) / 2;
        var source = new Rectangle(Value ? width + 2 : 0, 0, width, tex.Height);
        spriteBatch.Draw(tex, new Vector2(d.X + d.Width - width - 10, d.Y + 8), source, Color.White);
    }
}
