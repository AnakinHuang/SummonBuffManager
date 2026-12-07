using Terraria.UI.Chat;
using System;
using AnakinsQoL.Internal;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.Config.UI;

namespace SummonBuffManager.Common.Hud;

// Public tML config extension; native RGB RangeElement input and pending
// config semantics, no global ColorElement detour or foreign UI writes.
public sealed class CustomTitleColorElement : ConfigElement<Color>
{
    private const int SwatchSize = ConfigControlFrame.Size, RightInset = 10, HeaderHeight = NativeCustomEditorLayout.HeaderHeight;

    public override void OnBind()
    {
        base.OnBind();
        DrawLabel = false; // Preserve native panel/tooltip; paint only our label at its padded origin.
        var channels = new Channels(this);
        string[] names = { nameof(Channels.R), nameof(Channels.G), nameof(Channels.B) };
        for (int i = 0; i < names.Length; i++)
        {
            var field = new PropertyFieldWrapper(typeof(Channels).GetProperty(names[i]));
            var slider = new ChannelSlider();
            slider.Bind(field, channels, null, -1);
            slider.OnBind();
            slider.Left.Set(20, 0);
            slider.Top.Set(HeaderHeight + i * (NativeCustomEditorLayout.ChannelHeight + NativeCustomEditorLayout.BandGap), 0);
            slider.Width.Set(-20, 1);
            slider.Height.Set(NativeCustomEditorLayout.ChannelHeight, 0);
            Append(slider);
        }
        Height.Set(HeaderHeight + names.Length * NativeCustomEditorLayout.ChannelHeight +
            (names.Length - 1) * NativeCustomEditorLayout.BandGap + NativeCustomEditorLayout.BottomInset, 0);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        var dimensions = GetDimensions();
        ChatManager.DrawColorCodedStringWithShadow(spriteBatch, FontAssets.ItemStack.Value,
            TextDisplayFunction(), new Vector2(dimensions.X + 8f, dimensions.Y + 12f),
            MemberInfo.CanWrite ? Color.White : Color.Gray, 0f, Vector2.Zero, new Vector2(0.8f),
            dimensions.Width + 1f, 2f);
        var bounds = GetInnerDimensions().ToRectangle();
        var square = new Rectangle(bounds.Right - RightInset - SwatchSize,
            bounds.Y + NativeCustomEditorLayout.HeaderTop + (NativeCustomEditorLayout.LabelBandHeight - SwatchSize) / 2, SwatchSize, SwatchSize);
        if (square.X < bounds.X) return;
        Color rgb = Value;
        ConfigControlFrame.Draw(spriteBatch, square, new Color(96, 111, 138), new Color(rgb.R, rgb.G, rgb.B, (byte)255));
    }

    private sealed class Channels(CustomTitleColorElement owner)
    {
        [LabelKey("$Config.Color.Red.Label")]
        public byte R { get => owner.Value.R; set { var c = owner.Value; c.R = value; owner.Value = c; } }
        [LabelKey("$Config.Color.Green.Label")]
        public byte G { get => owner.Value.G; set { var c = owner.Value; c.G = value; owner.Value = c; } }
        [LabelKey("$Config.Color.Blue.Label")]
        public byte B { get => owner.Value.B; set { var c = owner.Value; c.B = value; owner.Value = c; } }
    }

    private sealed class ChannelSlider : PrimitiveRangeElement<byte>
    {
        public ChannelSlider()
        {
            Min = 0;
            Max = 255;
            Increment = 1;
        }
        public override int NumberTicks => 256;
        public override float TickIncrement => 1f / 255f;
        protected override float Proportion
        {
            get => GetValue() / 255f;
            set => SetValue((byte)Math.Clamp((int)Math.Round(value * 255f), 0, 255));
        }
    }
}
