using System;
using AnakinsQoL.Internal;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ModLoader.Config.UI;
using Terraria.UI;
using Terraria.UI.Chat;

namespace SummonBuffManager.Common.Hud;

// Own only these three string fields. Read the same pending config object
// as the RGB row; never rewrite the name merely because the palette changed.
public sealed class CustomTitleNameElement : ConfigElement<string>
{
    private BuffHudConfig config;
    private int id;

    public override void OnBind()
    {
        base.OnBind();
        DrawLabel = false; // Preserve native panel/tooltip; paint only our label at its padded origin.
        config = (BuffHudConfig)Item;
        id = MemberInfo.Name == nameof(BuffHudConfig.Custom2GroupName) ? 2 :
            MemberInfo.Name == nameof(BuffHudConfig.Custom3GroupName) ? 3 : 1;
        var input = new NameField(this);
        input.Left.Set(10, 0);
        input.Top.Set(NativeCustomEditorLayout.HeaderHeight, 0);
        input.Width.Set(-20, 1);
        input.Height.Set(input.RequiredHeight, 0);
        Append(input);
        Height.Set(NativeCustomEditorLayout.HeaderHeight + input.RequiredHeight + NativeCustomEditorLayout.BottomInset, 0);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        var dimensions = GetDimensions();
        ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value,
            TextDisplayFunction(), new Vector2(dimensions.X + 8f, dimensions.Y + 12f),
            MemberInfo.CanWrite ? Color.White : Color.Gray, 0f, Vector2.Zero, new Vector2(0.8f),
            dimensions.Width + 1f, 2f);
    }

    private sealed class NameField(CustomTitleNameElement owner) : UIElement
    {
        private bool focused;
        private string draft = "";
        private readonly float lineHeight = FontAssets.MouseText.Value.MeasureString("Ag").Y;
        internal int RequiredHeight => NativeCustomEditorLayout.RequiredNameHeight(lineHeight, ConfigControlFrame.Border);

        public override void LeftClick(UIMouseEvent evt)
        {
            base.LeftClick(evt);
            if (Main.CurrentInputTextTakerOverride != null) return;
            if (!focused)
            {
                draft = owner.Value ?? "";
                Main.clrInput();
                Main.inputTextEnter = Main.inputTextEscape = false;
                focused = true;
            }
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (!Main.hasFocus || Main.CurrentInputTextTakerOverride != null ||
                (Main.mouseLeft && !ContainsPoint(new Vector2(Main.mouseX, Main.mouseY))))
                focused = false;
        }

        public override void OnDeactivate()
        {
            focused = false;
            base.OnDeactivate();
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            base.DrawSelf(spriteBatch);
            if (focused)
            {
                PlayerInput.WritingText = true;
                Main.instance.HandleIME();
                string next = Main.GetInputText(draft);
                if (next != draft)
                {
                    draft = next;
                    owner.Value = draft;
                }
                if (Main.inputTextEscape || Main.inputTextEnter)
                {
                    Main.inputTextEscape = Main.inputTextEnter = false;
                    focused = false;
                }
            }

            var bounds = GetDimensions().ToRectangle();
            if (bounds.Width <= 12 || bounds.Height <= 4) return;
            ConfigControlFrame.Draw(spriteBatch, bounds,
                focused ? new Color(226, 192, 110) : new Color(96, 111, 138),
                new Color(24, 30, 42));
            bounds.Inflate(-ConfigControlFrame.Border, -ConfigControlFrame.Border);
            float width = bounds.Width - 12;
            if (width <= 0) return;
            var font = FontAssets.MouseText.Value;
            Color palette = owner.config.CustomColor(owner.id);
            if (focused)
            {
                // Raw markup stays editable; fit a suffix while typing.
                string display = draft.Replace('\r', ' ').Replace('\n', ' ') + "|";
                if (display.Length > 256)
                {
                    display = display.Substring(display.Length - 256);
                    if (char.IsLowSurrogate(display[0])) display = display.Substring(1);
                }
                while (display.Length > 1 && font.MeasureString(display).X * NativeCustomEditorLayout.TextScale > width)
                    display = display.Substring(char.IsHighSurrogate(display[0]) &&
                        char.IsLowSurrogate(display[1]) ? 2 : 1);
                Vector2 size = font.MeasureString(display);
                float scale = size.X * NativeCustomEditorLayout.TextScale > width ? width / size.X : NativeCustomEditorLayout.TextScale;
                var position = new Vector2(bounds.Center.X - size.X * scale / 2f,
                    bounds.Center.Y - lineHeight * scale / 2f + NativeCustomEditorLayout.TextOpticalOffset);
                Utils.DrawBorderString(spriteBatch, display, position, new Color(palette.R, palette.G, palette.B), scale);
            }
            else
            {
                string caption = owner.config.CustomCaption(owner.id, owner.Value);
                Vector2 size = ChatManager.GetStringSize(font, caption, Vector2.One);
                float scale = size.X * NativeCustomEditorLayout.TextScale > width ? width / size.X : NativeCustomEditorLayout.TextScale;
                var position = new Vector2(bounds.Center.X - size.X * scale / 2f,
                    bounds.Center.Y - lineHeight * scale / 2f + NativeCustomEditorLayout.TextOpticalOffset);
                ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font, caption, position,
                    Color.White, 0f, Vector2.Zero, new Vector2(scale));
            }
        }
    }
}
