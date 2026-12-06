using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader.UI;

namespace SummonBuffManager.Common.Hud;

// Owned by exactly one automatic compact session. Only committed visible
// membership may be displayed. This stage intentionally cannot cancel buffs.
internal sealed class GroupManagementPanel
{
    private readonly Action<string> log;
    private GroupKey? selected;
    private Rectangle panel;
    private int firstRow, maxRow;
    private int screenWidth, screenHeight;
    private float scale;
    private bool dragging;
    private bool hasLayout;
    private ManagementRow[] rows = Array.Empty<ManagementRow>();
    private BuffEntry[] cachedMembers = Array.Empty<BuffEntry>();
    private int cachedColumns;
    private const string ScrollOwner = "SummonBuffManager/GroupManagement";
    private UIAutoScaleTextTextPanel<string> closeSkin;
    private static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Hud." + key);

    internal GroupManagementPanel(Action<string> log) => this.log = log;
    internal bool IsOpenFor(GroupKey key) => selected == key;

    internal void Toggle(GroupKey key)
    {
        if (key.Kind == GroupKind.Individual) return;
        if (selected == key) { Close("toggle"); return; }
        bool switching = selected.HasValue;
        selected = key;
        firstRow = 0;
        dragging = hasLayout = false;
        cachedMembers = Array.Empty<BuffEntry>();
        cachedColumns = 0;
        log($"[SBM][HUD][COMPACT] management action={(switching ? "switch" : "open")} kind={key.Kind} owner={key.Owner} type={key.Type}");
    }

    internal void Close(string reason)
    {
        if (selected.HasValue) log("[SBM][HUD][COMPACT] management action=close reason=" + reason);
        selected = null;
        panel = Rectangle.Empty;
        firstRow = maxRow = cachedColumns = 0;
        dragging = hasLayout = false;
        rows = Array.Empty<ManagementRow>();
        cachedMembers = Array.Empty<BuffEntry>();
    }

    // UpdateUI claims scroll/world mouse ownership from the last committed
    // layout, never dispatches a member action from a stale snapshot.
    internal void ReserveInput()
    {
        if (!selected.HasValue || !hasLayout || screenWidth != Main.screenWidth ||
            screenHeight != Main.screenHeight || scale != Main.UIScale) return;
        if (!panel.Contains(new Point(Main.mouseX, Main.mouseY))) return;
        Main.LocalPlayer.mouseInterface = true;
        PlayerInput.LockVanillaMouseScroll(ScrollOwner);
        int scroll = PlayerInput.ScrollWheelDeltaForUI;
        if (scroll == 0) return;
        int next = GroupManagementLayout.ScrollRow(firstRow, -Math.Sign(scroll), maxRow);
        if (next != firstRow)
        {
            firstRow = next;
            log($"[SBM][HUD][COMPACT] management action=scroll firstRow={firstRow} maxRow={maxRow}");
        }
    }

    private static void Text(SpriteBatch batch, string text, int x, int y, int width, Color color, float maxScale = 0.8f)
    {
        var size = FontAssets.MouseText.Value.MeasureString(text);
        float fit = Math.Min(maxScale, width / Math.Max(1f, size.X));
        if (fit > 0f) Utils.DrawBorderString(batch, text, new Vector2(x, y), color, fit);
    }

    private static string Section(BuffKind kind) => L(kind switch
    {
        BuffKind.Banner => "ManagementBanner",
        BuffKind.Unknown => "ManagementUnknown",
        _ => kind.ToString()
    });

    internal void DrawCommitted(SpriteBatch batch, BuffGroup[] groups, Rectangle anchor,
        BuffHudConfig config, bool equipment)
    {
        if (selected is not GroupKey key) return;
        var group = Array.Find(groups, g => g.Key == key && g.Key.Kind != GroupKind.Individual);
        if (group == null) { Close("membership-lost"); return; }
        float uiScale = Math.Max(0.1f, Main.UIScale);
        if (!GroupManagementLayout.TryPlace((int)(Main.screenWidth / uiScale), (int)(Main.screenHeight / uiScale),
            new(anchor.X, anchor.Y, anchor.Width, anchor.Height), equipment, out var bounds))
        { Close("viewport"); return; }

        panel = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        screenWidth = Main.screenWidth; screenHeight = Main.screenHeight; scale = Main.UIScale;
        hasLayout = true;
        int columns = GroupManagementLayout.Columns(panel.Width);
        if (cachedColumns != columns || !cachedMembers.AsSpan().SequenceEqual(group.Children.AsSpan()))
        {
            rows = GroupManagementLayout.Rows(group.Children, columns);
            cachedMembers = (BuffEntry[])group.Children.Clone();
            cachedColumns = columns;
        }
        int bodyHeight = GroupManagementLayout.BodyHeight(panel.Height);
        maxRow = GroupManagementLayout.MaxFirstRow(rows, bodyHeight);
        firstRow = GroupManagementLayout.ScrollRow(firstRow, 0, maxRow);
        int x = panel.X + GroupManagementLayout.Margin;
        int bodyY = panel.Y + GroupManagementLayout.Top;
        var close = new Rectangle(panel.X + 8, panel.Y + 6, 34, 32);
        var track = new Rectangle(panel.Right - 19, bodyY, 11, bodyHeight);
        int thumbHeight = Math.Clamp((int)(track.Height * (double)Math.Max(1, rows.Length - maxRow) / Math.Max(1, rows.Length)), 16, track.Height);
        int travel = track.Height - thumbHeight;
        var mouse = new Point(Main.mouseX, Main.mouseY);
        bool inside = panel.Contains(mouse);
        bool left = inside && Main.mouseLeft && Main.mouseLeftRelease;
        if (inside)
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll(ScrollOwner);
            // Clicks are consumed only for the actual committed panel bounds.
            if (left) Main.mouseLeftRelease = false;
            if (Main.mouseRight && Main.mouseRightRelease) Main.mouseRightRelease = false;
        }
        if (left && close.Contains(mouse)) { Close("button"); return; }
        if (!Main.mouseLeft || !track.Contains(mouse)) dragging = false;
        if (left && maxRow > 0 && track.Contains(mouse)) dragging = true;
        if (dragging && maxRow > 0)
        {
            int next = GroupManagementLayout.TrackRow(mouse.Y - track.Y - thumbHeight / 2, travel, maxRow);
            if (next != firstRow)
            {
                firstRow = next;
                if (left) log($"[SBM][HUD][COMPACT] management action=track firstRow={firstRow} maxRow={maxRow}");
            }
        }

        float background = Math.Clamp(config.TooltipOpacity, 10, 100) / 100f;
        float opacity = Math.Clamp(config.IndividualOpacity, 10, 100) / 100f;
        NativeGroupRenderer.DrawPanel(batch, panel, background);
        var pixel = TextureAssets.MagicPixel.Value;
        var gold = new Color(227, 201, 137);
        Text(batch, BuffHudPreviewState.GroupName(group) + " [" + group.Children.Length + "]",
            close.Right + 8, panel.Y + 12, panel.Right - close.Right - 16,
            group.IsDebuff ? new Color(255, 150, 150) : SummonBuffManager.Accent);
        // Same passive native X button and 34x32 sizing as the List window.
        // Our committed rectangle remains the sole input target.
        closeSkin ??= new UIAutoScaleTextTextPanel<string>("X", 1f) { IgnoresMouseInteraction = true };
        closeSkin.SetPadding(0);
        closeSkin.Left.Set(close.X, 0);
        closeSkin.Top.Set(close.Y, 0);
        closeSkin.Width.Set(close.Width, 0);
        closeSkin.Height.Set(close.Height, 0);
        closeSkin.BackgroundColor = new Color(101, 70, 50) * background;
        closeSkin.BorderColor = gold * background;
        closeSkin.TextColor = close.Contains(mouse) ? Color.White : gold;
        closeSkin.Recalculate();
        closeSkin.Draw(batch);
        batch.Draw(pixel, new Rectangle(x, bodyY - 5, panel.Width - 2 * GroupManagementLayout.Margin, 1), gold * background);
        int y = bodyY;
        BuffEntry? hovered = null;
        var counts = group.Key.Kind == GroupKind.Summon || group.Children.Any(member => member.Kind == BuffKind.Summon)
            ? new SummonRosterCounts.Counts(Main.LocalPlayer) : null;
        int end = GroupManagementLayout.EndRow(rows, firstRow, bodyHeight);
        for (int i = firstRow; i < end; i++)
        {
            var row = rows[i];
            if (row.IsHeader)
            {
                Text(batch, Section(row.Kind) + " [" + row.SectionCount + "]", x, y + 4,
                    panel.Width - 2 * GroupManagementLayout.Margin - GroupManagementLayout.ScrollGutter,
                    row.Kind == BuffKind.Debuff ? new Color(255, 150, 150) : SummonBuffManager.Accent, 0.75f);
                batch.Draw(pixel, new Rectangle(x, y + row.Height - 3,
                    panel.Width - 2 * GroupManagementLayout.Margin - GroupManagementLayout.ScrollGutter, 1), gold * background);
            }
            else
            {
                for (int j = 0; j < row.Members.Length; j++)
                {
                    var member = row.Members[j];
                    var cell = new Rectangle(x + j * GroupManagementLayout.Pitch, y + 3, 32, 32);
                    bool over = inside && cell.Contains(mouse);
                    if (over)
                    {
                        batch.Draw(pixel, new Rectangle(cell.X - 1, cell.Y - 1, cell.Width + 2, cell.Height + 2), gold * background);
                        hovered = member;
                    }
                    NativeGroupRenderer.DrawIcon(batch, member.Type, cell, opacity);
                    if (config.ShowInnerRuleBadges)
                        NativeGroupRenderer.DrawMarks(batch, cell, RulePresentation.NormalizeMark(member.Mark, member.Problems), Math.Min(1f, opacity * 1.2f));
                    if (member.Kind == BuffKind.Summon || group.Key.Kind == GroupKind.Summon)
                        NativeGroupRenderer.DrawSmallCounter(batch, SummonRosterCounts.Label(Main.LocalPlayer, member.Type, counts),
                            cell, Color.White, 0.9f, GroupManagementLayout.Pitch, GroupManagementLayout.RowHeight, 0.45f);
                }
            }
            y += row.Height;
        }
        // One-pixel black outlines on both track and thumb, using the same
        // live panel alpha. The 11px track still fits the reserved gutter.
        batch.Draw(pixel, track, Color.Black * background);
        batch.Draw(pixel, new Rectangle(track.X + 1, track.Y + 1, track.Width - 2, track.Height - 2),
            new Color(35, 46, 67) * background);
        int thumbY = track.Y + (maxRow == 0 ? 0 : (int)Math.Round(travel * (double)firstRow / maxRow));
        batch.Draw(pixel, new Rectangle(track.X + 1, thumbY, track.Width - 2, thumbHeight), Color.Black * background);
        batch.Draw(pixel, new Rectangle(track.X + 2, thumbY + 1, track.Width - 4, thumbHeight - 2),
            gold * background);
        batch.Draw(pixel, new Rectangle(x, panel.Bottom - GroupManagementLayout.Bottom,
            panel.Width - 2 * GroupManagementLayout.Margin, 1), gold * background);
        Text(batch, L("ManagementReadOnly"), x, panel.Bottom - 25, panel.Width - 2 * GroupManagementLayout.Margin, Color.White, 0.75f);
        if (hovered is BuffEntry entry)
            BuffHudPreviewState.ShowBuffTooltip(Main.LocalPlayer, entry, compact: true);
    }
}
