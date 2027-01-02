using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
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
        var config = ModContent.GetInstance<BuffHudConfig>();
        groups = SentryRoster.Present(BuffSnapshot.CaptureLive(Main.LocalPlayer, config), config);
    }

    private void Layout(out int columns, out int visibleRows)
    {
        float scale = Math.Max(0.1f, Main.UIScale);
        int w = Math.Max(1, (int)(Main.screenWidth / scale));
        int h = Math.Max(1, (int)(Main.screenHeight / scale));
        columns = Math.Clamp((w - 48) / NativeGroupRenderer.StepX, 1, 11);
        visibleRows = Math.Clamp((h - 120) / (2 * NativeGroupRenderer.StepY), 1, 4);
        int width = columns * NativeGroupRenderer.StepX + 12;
        int height = visibleRows * NativeGroupRenderer.StepY + 48;
        panel = new Rectangle(Math.Max(0, (w - width) / 2), Math.Max(0, (h - height) / 2), width, height);
        firstRow = Math.Clamp(firstRow, 0, Math.Max(0, (groups.Length + columns - 1) / columns - visibleRows));
    }

    private Rectangle IconBounds(int index, int columns) => new(panel.X + 6 +
        index % columns * NativeGroupRenderer.StepX, panel.Y + 34 +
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
        NativeGroupRenderer.DrawPanel(batch, panel, Math.Clamp(config.TooltipOpacity, 10, 100) / 100f);
        var player = Main.LocalPlayer;
        var removal = RemovalPreviewPresentation.Current(player);
        Utils.DrawBorderString(batch, L("RenderPreviewTitle") + " (" + groups.Length + ")",
            new Vector2(panel.X + 6, panel.Y + 8), SummonBuffManager.Accent, 0.8f);
        hovered = null;
        int start = firstRow * columns;
        int count = Math.Min(columns * rows, groups.Length - start);
        Point mouse = pointer().ToPoint();
        for (int i = 0; i < count; i++)
        {
            var group = groups[start + i];
            var bounds = IconBounds(i, columns);
            string slots = group.IsSummon ? SentryRoster.Ratio(player, group.Key.Kind) : null;
            NativeGroupRenderer.DrawGroup(batch, group, bounds, group.Key.Kind == GroupKind.Individual ? Math.Clamp(config.IndividualOpacity, 10, 100) / 100f : opacity, config.ShowOuterRuleBadges, slots, config.ColorCountersByRule);
            if (RemovalPreviewPresentation.ShowOuter(config, group, removal))
                RemovalPreviewPresentation.Draw(batch, bounds, group.Key.Kind == GroupKind.Individual ? Math.Clamp(config.IndividualOpacity, 10, 100) / 100f : opacity);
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

    private static Color PaintColor(string hex) => hex switch
    {
        "FF6E6E" => new Color(255, 110, 110),
        "F0A66E" => SummonBuffManager.Accent,
        "FF9696" => new Color(255, 150, 150),
        _ => Color.White
    };

    internal static bool ShowStatusTooltip(Player player, BuffEntry entry,
        RuleMark mark, RuleProblem problems)
    {
        if (!StatusBuffRegistry.TryNativeTooltip(player, entry,
                out string statusName, out string providerDescription))
            return false;

        // Preserve the entire provider-owned native text, including its hint.
        // Neither Panel nor NativeAction grants SBM a separate content policy.
        string body = StatusBuffPolicy.ComposeNativeTooltip(statusName, providerDescription);
        BuffHudPreviewState.ShowMarked(body, mark, BuffHudPreviewState.OwnerLine(entry.Owner), problems);
        return true;
    }

    // All group surfaces use the same content, measured heading segments
    // and identity palette. The text-only mode is also the constrained
    // viewport fallback; no separate legacy warning renderer.
    internal static void ShowGroupTooltip(SpriteBatch batch, BuffGroup group, BuffHudConfig config,
        Rectangle anchor, string hintKey, bool textOnly = false)
    {
        try { PresentGroupTooltip(batch, group, config, anchor, hintKey, textOnly); }
        catch (Exception ex)
        {
            // Do not repaint a partially submitted tooltip, or reject the
            // already committed HUD / management target because of its hover.
            HudTooltipText.ReportFailure("group", ex);
        }
    }

    private static void PresentGroupTooltip(SpriteBatch batch, BuffGroup group, BuffHudConfig config,
        Rectangle anchor, string hintKey, bool textOnly)
    {
        if (group.Key.Kind == GroupKind.Status)
        {
            ShowStatusTooltip(Main.LocalPlayer, group.Children[0], group.Mark, group.Problems);
            return;
        }
        float scale = Math.Max(0.1f, Main.UIScale);
        int w = (int)(Main.screenWidth / scale);
        int h = (int)(Main.screenHeight / scale);
        int width = Math.Max(1, GroupTooltipLayout.Width(w) - 2 * GroupTooltipLayout.Padding);
        int space = GroupTooltipLayout.Space(h, anchor.Top, anchor.Bottom);
        var font = FontAssets.MouseText.Value;
        int lineHeight = Math.Max(20, (int)Math.Ceiling(font.MeasureString("Ag").Y) + 4);
        bool hasOwner = group.Key.Kind is GroupKind.Mod or GroupKind.Terraria;
        string owner = group.Key.Kind == GroupKind.Terraria ? "Terraria" : group.Key.Owner;
        string body = (hasOwner ? BuffHudPreviewState.OwnerTitle(owner) : BuffHudPreviewState.GroupName(group)) +
            " [" + group.Children.Length + "]";
        bool summon = group.IsSummon;
        int rowStep = BuffDuration.RowStep(group.Children, summon,
            summon ? GroupManagementLayout.RowHeight : GroupTooltipLayout.Step);
        var player = Main.LocalPlayer;
        string footer = summon ? SentryRoster.Footer(player, group.Key.Kind) :
            hasOwner ? BuffHudPreviewState.OwnerLine(owner) : "";
        string hint = config.ShowUsageHints && !string.IsNullOrEmpty(hintKey) ? L(hintKey) : "";
        if (textOnly && group.Key.Kind == GroupKind.Custom && config.ShowUsageHints) hint = L("CustomHint");
        if (textOnly && group.Key.Kind != GroupKind.Custom) hint = "";
        var problems = group.Problems;
        var parts = RulePresentation.HeadingParts(group.Mark, problems, L);
        string explanation = RulePresentation.Explanation(group.Mark, problems, L);
        var removal = RemovalPreviewPresentation.Current(player);
        double groupFreed = 0d;
        bool minionPreview = RemovalPreviewPresentation.ShowGroupPreview(config, removal);
        bool removalHeading = minionPreview &&
            RemovalPreviewPresentation.TryGroupSlots(group, removal, out groupFreed);
        if (removalHeading)
            explanation = explanation.TrimEnd() + (string.IsNullOrEmpty(explanation) ? "" : "\n") +
                RemovalPreviewPresentation.Body(removal, groupFreed, group: true);
        var sentryRemoval = ModContent.GetInstance<Minions.SentryPrioritySystem>().Current(player);
        bool sentryPreview = summon && RemovalPreviewPresentation.ShowGroupPreview(config, sentryRemoval, sentry: true);
        if (sentryPreview && RemovalPreviewPresentation.TryGroupSlots(group, sentryRemoval, out double sentryFreed))
        {
            removalHeading = true;
            explanation = explanation.TrimEnd() + (string.IsNullOrEmpty(explanation) ? "" : "\n") +
                RemovalPreviewPresentation.Body(sentryRemoval, sentryFreed, group: true, sentry: true);
        }
        string captionHex = RulePresentation.GroupCaptionHex(group.IsDebuff);
        string surface = textOnly ? "list" : (hintKey == "CompactReadOnlyHint" || hintKey == "CompactManageHint") ? "compact" : "pixel";
        int headLines = (parts.Length == 0 ? 0 : 1) + (removalHeading ? 1 : 0);
        float opacity = Math.Clamp(config.TooltipOpacity, 10, 100) / 100f;
        float memberOpacity = Math.Clamp(config.IndividualOpacity, 10, 100) / 100f;

        string[] Lines(string value, int count) => string.IsNullOrEmpty(value) || count <= 0 ?
            Array.Empty<string>() : HudTooltipText.Wrap(value, font, width, count).Split('\n');
        var foot = Lines(footer, 24);
        var titleLines = Lines(body, 24);
        string Limited(int count) => Language.GetTextValue("Mods.SummonBuffManager.Hud.RenderRosterLimited", count, group.Children.Length);

        void Paint(GroupTooltipPlacement placement, string[] bodyLines, string[] hintLines, string notice, bool roster, string path)
        {
            NativeGroupRenderer.DrawPanel(batch, new Rectangle(placement.X, placement.Y, placement.Width, placement.Height), opacity);
            int x = placement.X + GroupTooltipLayout.Padding;
            int y = placement.Y + GroupTooltipLayout.TopPadding;
            void DrawLine(string line, Color color)
            {
                float measured = ChatManager.GetStringSize(font, line, Vector2.One).X;
                float fit = Math.Min(1f, width / Math.Max(1f, measured));
                ChatManager.DrawColorCodedStringWithShadow(batch, font, line,
                    new Vector2(x, y), color, 0f, Vector2.Zero, new Vector2(fit));
                y += lineHeight;
            }
            // Exactly one measured heading, explicit RGB independent of the
            // group's name and its rich-text or warning-counter palette.
            if (parts.Length != 0)
            {
                float total = 0f;
                foreach (var part in parts) total += font.MeasureString(part.Text).X;
                float fit = Math.Min(1f, width / Math.Max(1f, total));
                float left = x;
                foreach (var part in parts)
                {
                    Utils.DrawBorderString(batch, part.Text, new Vector2(left, y), PaintColor(part.Hex), fit);
                    left += font.MeasureString(part.Text).X * fit;
                }
                y += lineHeight;
            }
            if (removalHeading) DrawLine(RemovalPreviewPresentation.Heading, new Color(255, 110, 110));
            foreach (string line in titleLines) DrawLine(line, PaintColor(captionHex));
            foreach (string line in bodyLines) DrawLine(line, Color.White);
            if (!string.IsNullOrEmpty(notice)) DrawLine(notice, Color.White);
            if (roster)
            {
                int rosterY = y;
                var summonCounts = summon && Array.Exists(group.Children, e => e.Kind == BuffKind.Summon) ? new SummonRosterCounts.Counts(player) : null;
                for (int i = 0; i < placement.Count; i++)
                {
                    var entry = group.Children[i];
                    var cell = new Rectangle(x + i % placement.Columns * GroupTooltipLayout.Step,
                        rosterY + i / placement.Columns * rowStep, NativeGroupRenderer.IconSize, NativeGroupRenderer.IconSize);
                    NativeGroupRenderer.DrawIcon(batch, entry.Type, cell, memberOpacity);
                    if (config.ShowInnerRuleBadges)
                        NativeGroupRenderer.DrawMarks(batch, cell, RulePresentation.NormalizeMark(entry.Mark, entry.Problems), Math.Min(1f, memberOpacity * 1.2f));
                    if (entry.SentryBody
                        ? sentryPreview && config.ShowSentryRemovalBadges && sentryRemoval.TryFreed(entry.Type, out _)
                        : minionPreview && RemovalPreviewPresentation.ShowMember(config, entry, removal))
                        RemovalPreviewPresentation.Draw(batch, cell, memberOpacity);
                    bool counter = summon && (entry.SentryBody || entry.Kind == BuffKind.Summon);
                    if (counter)
                    {
                        string count = entry.SentryBody ? SentryRoster.Counter(player, entry.Type) :
                            SummonRosterCounts.Label(player, entry.Type, summonCounts);
                        NativeGroupRenderer.DrawSummonCounter(batch, count, cell, Color.White,
                            GroupTooltipLayout.Step, GroupManagementLayout.RowHeight);
                    }
                    NativeGroupRenderer.DrawDuration(batch, entry, cell, counter, GroupTooltipLayout.Step, rowStep);
                }
                y = rosterY + ((placement.Count + placement.Columns - 1) / placement.Columns) * rowStep + GroupTooltipLayout.Gap;
            }
            foreach (string line in hintLines) DrawLine(line, Color.White);
            foreach (string line in foot) DrawLine(line, Color.White);
            GroupTooltipTrace.Observe(group, path, captionHex, parts, placement.Count);
        }

        void TextOnly()
        {
            // Reserve the heading, identity and footer, then fit the rest.
            // Unlike the old native text fallback, this still paints each
            // heading segment independently on the same rounded panel.
            string notice = textOnly ? "" : Limited(0);
            int lines = Math.Min(24, (h - 2 * GroupTooltipLayout.Margin - GroupTooltipLayout.VerticalPadding) / lineHeight);
            int textRemaining = lines - headLines - titleLines.Length - foot.Length - (notice.Length == 0 ? 0 : 1);
            if (textRemaining >= 0)
            {
                var textMain = Lines(explanation.TrimEnd(), textRemaining);
                var textHints = Lines(hint, Math.Min(3, textRemaining - textMain.Length));
                int height = (headLines + titleLines.Length + textMain.Length + textHints.Length + foot.Length + (notice.Length == 0 ? 0 : 1)) * lineHeight;
                if (GroupTooltipLayout.TryPlanTextOnly(w, h, anchor.X, anchor.Top, anchor.Bottom, height, out var textLayout))
                {
                    Paint(textLayout, textMain, textHints, notice, false, surface + "-text");
                    return;
                }
            }
            // Last resort only when the text panel itself cannot fit. The
            // trace distinguishes native text submission from explicit paint.
            string nativeTitle = captionHex == "FFFFFF" ? body :
                "[c/" + captionHex + ":" + body.Replace('[', '［').Replace(']', '］') + "]";
            // Preserve existing rich identity tags, never wrap them in a
            // nested color tag. Native fallback cannot promise pixel tint.
            if (body.Contains("[c/")) nativeTitle = body;
            HudTooltipText.ShowWithHeadings(nativeTitle + "\n" + explanation + notice,
                RemovalPreviewPresentation.AppendHeading(RulePresentation.Markup(parts), removalHeading), footer);
            GroupTooltipTrace.Observe(group, surface + "-native-fallback", captionHex, parts, 0);
        }

        if (textOnly)
        {
            TextOnly();
            return;
        }
        int budget = Math.Min(24, (space - GroupTooltipLayout.VerticalPadding -
            GroupTooltipLayout.Gap - rowStep) / lineHeight);
        int remaining = budget - foot.Length - headLines - titleLines.Length - 1;
        if (width < GroupTooltipLayout.Step || budget < 2 || remaining < 0)
        {
            TextOnly();
            return;
        }
        if (summon) hint = L("SummonCountHint") + (hint.Length > 0 ? "\n" + hint : "");
        var main = Lines(explanation.TrimEnd(), remaining);
        var hints = Lines(hint, Math.Min(3, remaining - main.Length));
        int textHeight = (headLines + titleLines.Length + main.Length + hints.Length + foot.Length) * lineHeight;
        if (!GroupTooltipLayout.TryPlan(w, h, anchor.X, anchor.Top, anchor.Bottom,
            textHeight, group.Children.Length, out var layout, rowStep))
        {
            TextOnly();
            return;
        }
        bool limited = layout.Count < group.Children.Length;
        if (limited && !GroupTooltipLayout.TryPlan(w, h, anchor.X, anchor.Top, anchor.Bottom,
            textHeight + lineHeight, group.Children.Length, out layout, rowStep))
        {
            TextOnly();
            return;
        }
        Paint(layout, main, hints, limited ? Limited(layout.Count) : "", true, surface + "-roster");
    }
}
