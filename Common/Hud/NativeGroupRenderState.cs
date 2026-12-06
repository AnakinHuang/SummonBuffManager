using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;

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
        NativeGroupRenderer.DrawPanel(batch, panel, opacity);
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
        int width = GroupTooltipLayout.Width(w) - 2 * GroupTooltipLayout.Padding;
        int space = GroupTooltipLayout.Space(h, anchor.Top, anchor.Bottom);
        var font = FontAssets.MouseText.Value;
        int lineHeight = Math.Max(20, (int)Math.Ceiling(font.MeasureString("Ag").Y) + 4);
        bool hasOwner = group.Key.Kind is GroupKind.Mod or GroupKind.Terraria;
        string owner = group.Key.Kind == GroupKind.Terraria ? "Terraria" : group.Key.Owner;
        string title = (hasOwner ? BuffHudPreviewState.OwnerTitle(owner) : BuffHudPreviewState.GroupName(group)) +
            " [" + group.Children.Length + "]";
        string body = title;
        bool summon = group.Key.Kind == GroupKind.Summon;
        int rowStep = summon ? 54 : GroupTooltipLayout.Step;
        var player = Main.LocalPlayer;
        string footer = summon ? "[c/E3C989:" + L("StatisticsSlots") + ":] " +
            player.slotsMinions.ToString("0.##") + " / " + player.maxMinions :
            hasOwner ? BuffHudPreviewState.OwnerLine(owner) : "";
        string hint = config.ShowUsageHints ? L(hintKey) : "";
        BuffHudPreviewState.MarkText(group.Mark, out string headings, out string explanation, group.Problems);
        // One rectangle, with text and roster sharing an explicit layout budget.
        // Reserve footer, headings, hint and one line for the shown/total count.
        int budget = Math.Min(24, (space - 2 * GroupTooltipLayout.Padding -
            GroupTooltipLayout.Gap - rowStep) / lineHeight);
        if (width < GroupTooltipLayout.Step || budget < 2)
        {
            BuffHudPreviewState.ShowMarked(body + "\n" + Language.GetTextValue("Mods.SummonBuffManager.Hud.RenderRosterLimited", 0, group.Children.Length), group.Mark, footer, group.Problems);
            return;
        }
        string[] Lines(string value, int count) => string.IsNullOrEmpty(value) || count <= 0 ?
            Array.Empty<string>() : HudTooltipText.Wrap(value, font, width, count).Split('\n');
        // Never replace complete warning headings or the ownership footer
        // with ellipses merely to make space for a roster.
        var foot = Lines(footer, 24);
        var head = string.IsNullOrEmpty(headings) ? Array.Empty<string>() : new[] { headings };
        var titleLines = Lines(body, 24);
        // Reserve one line only for a genuinely truncated roster; normal
        // non-summon groups never display a redundant shown/total line.
        int remaining = budget - foot.Length - head.Length - titleLines.Length - 1;
        if (remaining < 0)
        {
            BuffHudPreviewState.ShowMarked(body, group.Mark, footer, group.Problems);
            return;
        }
        if (summon) hint = L("SummonCountHint") + (hint.Length > 0 ? "\n" + hint : "");
        var main = Lines(explanation.TrimEnd(), remaining);
        var hints = Lines(hint, Math.Min(3, remaining - main.Length));
        int textHeight = (head.Length + titleLines.Length + main.Length + hints.Length + foot.Length) * lineHeight;
        if (!GroupTooltipLayout.TryPlan(w, h, anchor.X, anchor.Top, anchor.Bottom,
            textHeight, group.Children.Length, out var layout, rowStep))
        {
            BuffHudPreviewState.ShowMarked(body, group.Mark, footer, group.Problems);
            return;
        }
        bool limited = layout.Count < group.Children.Length;
        if (limited && !GroupTooltipLayout.TryPlan(w, h, anchor.X, anchor.Top, anchor.Bottom,
            textHeight + lineHeight, group.Children.Length, out layout, rowStep))
        {
            BuffHudPreviewState.ShowMarked(body + "\n" +
                Language.GetTextValue("Mods.SummonBuffManager.Hud.RenderRosterLimited", 0, group.Children.Length),
                group.Mark, footer, group.Problems);
            return;
        }
        float opacity = Math.Clamp(config.GroupOpacity, 10, 100) / 100f;
        var bounds = new Rectangle(layout.X, layout.Y, layout.Width, layout.Height);
        NativeGroupRenderer.DrawPanel(batch, bounds, opacity);
        int x = layout.X + GroupTooltipLayout.Padding;
        int y = layout.Y + GroupTooltipLayout.Padding;
        void DrawLine(string line, Color color)
        {
            float measured = ChatManager.GetStringSize(font, line, Vector2.One).X;
            float fit = Math.Min(1f, width / Math.Max(1f, measured));
            ChatManager.DrawColorCodedStringWithShadow(batch, font, line,
                new Vector2(x, y), color, 0f, Vector2.Zero, new Vector2(fit));
            y += lineHeight;
        }
        // Do not submit adjacent color tags as a single string. Draw the
        // measured plain segments explicitly, so the native chat renderer
        // cannot merge/recolor the two independent warning colors.
        var parts = RulePresentation.HeadingParts(group.Mark, group.Problems, L);
        if (parts.Length != 0)
        {
            float total = 0f;
            foreach (var part in parts) total += font.MeasureString(part.Text).X;
            float fit = Math.Min(1f, width / Math.Max(1f, total));
            float left = x;
            foreach (var part in parts)
            {
                Color tint = part.Hex == "FF6E6E" ? new Color(255, 110, 110) : new Color(240, 166, 110);
                Utils.DrawBorderString(batch, part.Text, new Vector2(left, y), tint, fit);
                left += font.MeasureString(part.Text).X * fit;
            }
            y += lineHeight;
        }
        var titleMark = RulePresentation.NormalizeMark(group.Mark, group.Problems);
        Color titleColor = group.IsDebuff || (titleMark & RuleMark.Rejected) != 0
            ? new Color(255, 150, 150)
            : (titleMark & RuleMark.Corrected) != 0 ? SummonBuffManager.Accent : Color.White;
        foreach (string line in titleLines) DrawLine(line, titleColor);
        foreach (string line in main) DrawLine(line, Color.White);
        if (limited) DrawLine(Language.GetTextValue("Mods.SummonBuffManager.Hud.RenderRosterLimited", layout.Count, group.Children.Length), Color.White);
        int rosterY = y;
        var summonCounts = summon ? new SummonRosterCounts.Counts(player) : null;
        for (int i = 0; i < layout.Count; i++)
        {
            var entry = group.Children[i];
            var cell = new Rectangle(x + i % layout.Columns * GroupTooltipLayout.Step,
                rosterY + i / layout.Columns * rowStep, NativeGroupRenderer.IconSize, NativeGroupRenderer.IconSize);
            NativeGroupRenderer.DrawIcon(batch, entry.Type, cell, opacity);
            if (config.ShowInnerRuleBadges)
                NativeGroupRenderer.DrawMarks(batch, cell, RulePresentation.NormalizeMark(entry.Mark, entry.Problems), Math.Min(1f, opacity * 1.2f));
            if (summon)
            {
                string count = SummonRosterCounts.Label(player, entry.Type, summonCounts);
                float measured = font.MeasureString(count).X;
                float fit = Math.Min(0.78f, (GroupTooltipLayout.Step - 2) / Math.Max(1f, measured));
                Utils.DrawBorderString(batch, count, new Vector2(cell.X + (GroupTooltipLayout.Step - measured * fit) / 2, cell.Bottom + 2), Color.White, fit);
            }
        }
        y = rosterY + ((layout.Count + layout.Columns - 1) / layout.Columns) * rowStep + GroupTooltipLayout.Gap;
        foreach (string line in hints) DrawLine(line, Color.White);
        foreach (string line in foot) DrawLine(line, Color.White);
    }
}
