using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace SummonBuffManager.Common.Hud;

// Deliberately additive staging surface. The original Buff HUD and input
// chain remain authoritative until a separate integration gate passes.
internal sealed class NativeGroupRenderState : UIState
{
    private readonly Func<Vector2> pointer;
    private BuffGroup[] groups = Array.Empty<BuffGroup>();
    private Rectangle panel;
    private int refresh;
    private int firstRow;
    private GroupKey? hovered;
    private static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Hud." + key);

    internal NativeGroupRenderState(Func<Vector2> pointer) => this.pointer = pointer;

    public override void OnInitialize() => Refresh();

    private void Refresh()
    {
        groups = BuffSnapshot.Capture(Main.LocalPlayer, ModContent.GetInstance<BuffHudConfig>());
    }

    private void Layout(out int columns, out int visibleRows)
    {
        float scale = Math.Max(0.1f, Main.UIScale);
        int w = Math.Max(1, (int)(Main.screenWidth / scale));
        int h = Math.Max(1, (int)(Main.screenHeight / scale));
        columns = Math.Clamp((w - 48) / NativeGroupRenderer.StepX, 1, 11);
        visibleRows = Math.Clamp((h - 120) / (2 * NativeGroupRenderer.StepY), 1, 4);
        int width = columns * NativeGroupRenderer.StepX + 12;
        int height = visibleRows * NativeGroupRenderer.StepY + 44;
        panel = new Rectangle(Math.Max(0, (w - width) / 2), Math.Max(0, (h - height) / 2), width, height);
        firstRow = Math.Clamp(firstRow, 0, Math.Max(0, (groups.Length + columns - 1) / columns - visibleRows));
    }

    private Rectangle IconBounds(int index, int columns) => new(panel.X + 6 +
        index % columns * NativeGroupRenderer.StepX, panel.Y + 30 +
        index / columns * NativeGroupRenderer.StepY, NativeGroupRenderer.IconSize, NativeGroupRenderer.IconSize);

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (++refresh >= 15)
        {
            refresh = 0;
            Refresh();
        }
        Layout(out int columns, out int visibleRows);
        if (!panel.Contains(pointer().ToPoint()))
            return;
        Main.LocalPlayer.mouseInterface = true;
        PlayerInput.LockVanillaMouseScroll("SummonBuffManager/NativeRenderPreview");
        int scroll = PlayerInput.ScrollWheelDeltaForUI;
        if (scroll != 0)
            firstRow = Math.Clamp(firstRow - Math.Sign(scroll), 0,
                Math.Max(0, (groups.Length + columns - 1) / columns - visibleRows));
    }

    public override void Draw(SpriteBatch batch)
    {
        base.Draw(batch);
        Layout(out int columns, out int rows);
        var config = ModContent.GetInstance<BuffHudConfig>();
        float opacity = Math.Clamp(config.GroupOpacity, 10, 100) / 100f;
        var pixel = TextureAssets.MagicPixel.Value;
        batch.Draw(pixel, panel, new Color(73, 53, 42, 236));
        Utils.DrawBorderString(batch, L("RenderPreviewTitle") + " (" + groups.Length + ")",
            new Vector2(panel.X + 6, panel.Y + 4), SummonBuffManager.Accent, 0.8f);
        hovered = null;
        int start = firstRow * columns;
        int count = Math.Min(columns * rows, groups.Length - start);
        Point mouse = pointer().ToPoint();
        for (int i = 0; i < count; i++)
        {
            var group = groups[start + i];
            var bounds = IconBounds(i, columns);
            var player = Main.LocalPlayer;
            string slots = group.Key.Kind == GroupKind.Summon ? player.slotsMinions.ToString("0.##") + "/" + player.maxMinions : null;
            NativeGroupRenderer.DrawGroup(batch, group, bounds, opacity, config.ShowOuterRuleBadges, slots, config.ColorCountersByRule);
            if (bounds.Contains(mouse))
                hovered = group.Key;
        }
        if (hovered is not GroupKey key)
            return;
        var selected = Array.Find(groups, g => g.Key == key);
        if (selected == null)
            return;
        if (selected.Key.Kind == GroupKind.Individual)
        {
            BuffHudPreviewState.ShowBuffTooltip(Main.LocalPlayer, selected.Children[0]);
            return;
        }
        ShowGroupTooltip(batch, selected, config, panel, "RenderPreviewHint");
    }

    internal static void ShowGroupTooltip(SpriteBatch batch, BuffGroup group, BuffHudConfig config,
        Rectangle anchor, string hintKey)
    {
        float scale = Math.Max(0.1f, Main.UIScale);
        int w = (int)(Main.screenWidth / scale);
        int h = (int)(Main.screenHeight / scale);
        int columns = Math.Clamp((w - 28) / NativeGroupRenderer.StepX, 1, 11);
        int maxRows = Math.Clamp((h - anchor.Height - 60) / 2 / NativeGroupRenderer.StepX, 1, 5);
        int count = Math.Min(group.Children.Length, columns * maxRows);
        int rows = (count + columns - 1) / columns;
        int width = Math.Min(columns, count) * NativeGroupRenderer.StepX + 12;
        int height = rows * NativeGroupRenderer.StepX + 28;
        int x = Math.Clamp(anchor.X, 0, Math.Max(0, w - width));
        int y = anchor.Bottom + height <= h ? anchor.Bottom : Math.Max(0, anchor.Y - height);
        var pixel = TextureAssets.MagicPixel.Value;
        batch.Draw(pixel, new Rectangle(x, y, width, height), new Color(73, 53, 42, 246));
        Utils.DrawBorderString(batch, count + " / " + group.Children.Length,
            new Vector2(x + 6, y + 3), Color.White, 0.8f);
        for (int i = 0; i < count; i++)
        {
            var entry = group.Children[i];
            var bounds = new Rectangle(x + 6 + i % columns * NativeGroupRenderer.StepX,
                y + 24 + i / columns * NativeGroupRenderer.StepX, 32, 32);
            NativeGroupRenderer.DrawIcon(batch, entry.Type, bounds, 1f);
            if (config.ShowInnerRuleBadges)
                NativeGroupRenderer.DrawMarks(batch, bounds, entry.Mark, Math.Min(1f, Math.Clamp(config.GroupOpacity, 10, 100) / 100f * 1.2f));
        }
        bool hasOwner = group.Key.Kind is GroupKind.Mod or GroupKind.Terraria;
        string owner = group.Key.Kind == GroupKind.Terraria ? "Terraria" : group.Key.Owner;
        string body = hasOwner ? BuffHudPreviewState.OwnerTitle(owner) : BuffHudPreviewState.GroupName(group);
        body += " (" + group.Children.Length + ")";
        if (group.Key.Kind == GroupKind.Summon)
        {
            var player = Main.LocalPlayer;
            body += "\n" + L("StatisticsSlots") + ": " +
                player.slotsMinions.ToString("0.##") + " / " + player.maxMinions;
        }
        if (count < group.Children.Length)
            body += "\n" + Language.GetTextValue("Mods.SummonBuffManager.Hud.RenderRosterLimited", count, group.Children.Length);
        if (config.ShowUsageHints)
            body += "\n" + L(hintKey);
        BuffHudPreviewState.ShowMarked(body, group.Mark, hasOwner ? BuffHudPreviewState.OwnerLine(owner) : null);
    }
}
