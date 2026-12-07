using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;

namespace SummonBuffManager.Common.Hud;

internal sealed class StatisticsRow : UIElement
{
    private readonly UIText name = new("", .78f) { IgnoresMouseInteraction = true };
    private readonly UIText value = new("", .78f) { IgnoresMouseInteraction = true, TextColor = new Color(240, 202, 168) };
    private string label = "", formatted = "", tip = "";
    private float lastWidth = -1;

    internal StatisticsRow()
    {
        Width.Set(0, 1);
        Height.Set(44, 0);
        value.Top.Set(21, 0);
        Append(name);
        Append(value);
    }

    internal void SetRow(string[] row)
    {
        if (label == row[2] && formatted == row[3] && tip == row[4]) return;
        label = row[2]; formatted = row[3]; tip = row[4];
        RefreshText();
    }

    private void RefreshText()
    {
        lastWidth = GetInnerDimensions().Width;
        float width = Math.Max(1, lastWidth / .78f);
        float Measure(string text) => FontAssets.MouseText.Value.MeasureString(text).X;
        name.SetText(StatisticsWindowPolicy.FitText(label, width, Measure));
        value.SetText(StatisticsWindowPolicy.FitText(formatted, width, Measure));
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (lastWidth != GetInnerDimensions().Width) RefreshText();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        if (IsMouseHovering) HudTooltipText.Show(label + ": " + formatted + "\n" + tip);
    }
}
