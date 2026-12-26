using System;
using System.Linq;
using AnakinsQoL.Internal;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader.UI;
using Terraria.ModLoader;
using Terraria.GameContent.UI.Elements;
using Terraria.ID;
using Terraria.UI.Chat;
using ReLogic.Graphics;

namespace SummonBuffManager.Common.Hud;

// Owned by exactly one automatic compact session. Only committed visible
// membership may be displayed. Member right-click returns one request;
// native cancellation is dispatched only after the committed frame.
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
    private StatusBuffRow[] cachedStatusRows;
    private StatusDisplayRow[] statusRows = Array.Empty<StatusDisplayRow>();
    private BuffEntry[] cachedMembers = Array.Empty<BuffEntry>();
    private int cachedColumns;
    private const string ScrollOwner = "SummonBuffManager/GroupManagement";
    private UIAutoScaleTextTextPanel<string> closeSkin, clearSkin;
    private UIPanel searchSkin;
    private Rectangle searchBounds;
    private string query = "", cachedQuery, cachedCulture;
    private bool searchFocused, enterWasDown, consumeEnter, consumeEscape;
    internal bool CanKeepSearch => searchFocused && Main.hasFocus && !Main.gameMenu &&
        !Main.drawingPlayerChat && !Main.editSign && !Main.editChest &&
        !Main.inFancyUI && !Main.mapFullscreen && !Main.ingameOptionsWindow && !PlayerInput.UsingGamepad &&
        (Main.CurrentInputTextTakerOverride == null || ReferenceEquals(Main.CurrentInputTextTakerOverride, searchSkin));

    private void BlurSearch()
    {
        if (searchSkin != null && ReferenceEquals(Main.CurrentInputTextTakerOverride, searchSkin))
        {
            Main.CurrentInputTextTakerOverride = null;
            if (!Main.drawingPlayerChat && !Main.editSign && !Main.editChest)
                PlayerInput.WritingText = false;
        }
        searchFocused = false;
    }

    private void SetQuery(string value)
    {
        if (query == value) return;
        query = value;
        firstRow = 0;
        cachedQuery = null;
    }

    private void ClaimSearch()
    {
        Main.CurrentInputTextTakerOverride = searchSkin;
        PlayerInput.WritingText = true;
        Main.chatRelease = false;
    }

    internal void ProcessInput()
    {
        var keys = Keyboard.GetState();
        bool enter = Main.hasFocus && keys.IsKeyDown(Keys.Enter);
        bool escape = Main.hasFocus && keys.IsKeyDown(Keys.Escape);
        if (!enter) consumeEnter = false;
        if (!escape) consumeEscape = false;
        if (searchFocused)
        {
            if (!CanKeepSearch || (Mouse.GetState().LeftButton == ButtonState.Pressed &&
                !searchBounds.Contains(new Point(Main.mouseX, Main.mouseY))))
                BlurSearch();
            else
            {
                ClaimSearch();
                string next = Main.GetInputText(query);
                if (next.Length <= 120 || next.Length < query.Length) SetQuery(next);
                if (escape || Main.inputTextEscape)
                {
                    consumeEscape = escape;
                    Main.inputTextEscape = false;
                    BlurSearch();
                }
                else if (Main.inputTextEnter || (enter && !enterWasDown))
                {
                    consumeEnter = enter;
                    Main.inputTextEnter = false;
                    BlurSearch();
                }
            }
        }
        enterWasDown = enter;
        if (consumeEnter) { Main.chatRelease = false; Main.inputTextEnter = false; }
        if (consumeEscape)
        {
            PlayerInput.Triggers.Current.Inventory = false;
            PlayerInput.Triggers.JustPressed.Inventory = false;
        }
    }

    private static bool Matches(BuffEntry entry, string query)
    {
        if (entry.SentryBody)
            return GroupManagementLayout.MatchesSearch(query, SentryRoster.Name(entry.Type),
                -entry.Type < ProjectileID.Count ? ProjectileID.Search.GetName(-entry.Type) : ModContent.GetModProjectile(-entry.Type)?.Name,
                (entry.Owner ?? "") + " " + BuffHudPreviewState.OwnerSectionName(entry.Owner));
        string identity = entry.Type < BuffID.Count ? BuffID.Search.GetName(entry.Type) : ModContent.GetModBuff(entry.Type)?.Name;
        return GroupManagementLayout.MatchesSearch(query, Lang.GetBuffName(entry.Type), identity,
            (entry.Owner ?? "") + " " + BuffHudPreviewState.OwnerSectionName(entry.Owner));
    }

    // Pixel-rounded ends, black outline and opaque inner fill share the
    // existing live panel alpha, without a new texture or graphics hook.
    private static void RoundedThumb(SpriteBatch batch, Texture2D pixel, Rectangle rect, Color border, Color fill)
    {
        if (rect.Width < 5 || rect.Height < 5) { batch.Draw(pixel, rect, border); return; }
        // Non-overlapping strips keep fractional alpha consistent.
        batch.Draw(pixel, new Rectangle(rect.X + 2, rect.Y, rect.Width - 4, 1), border);
        batch.Draw(pixel, new Rectangle(rect.X + 2, rect.Bottom - 1, rect.Width - 4, 1), border);
        batch.Draw(pixel, new Rectangle(rect.X + 1, rect.Y + 1, 1, 1), border);
        batch.Draw(pixel, new Rectangle(rect.Right - 2, rect.Y + 1, 1, 1), border);
        batch.Draw(pixel, new Rectangle(rect.X + 1, rect.Bottom - 2, 1, 1), border);
        batch.Draw(pixel, new Rectangle(rect.Right - 2, rect.Bottom - 2, 1, 1), border);
        batch.Draw(pixel, new Rectangle(rect.X, rect.Y + 2, 1, rect.Height - 4), border);
        batch.Draw(pixel, new Rectangle(rect.Right - 1, rect.Y + 2, 1, rect.Height - 4), border);
        batch.Draw(pixel, new Rectangle(rect.X + 2, rect.Y + 1, rect.Width - 4, 1), fill);
        batch.Draw(pixel, new Rectangle(rect.X + 2, rect.Bottom - 2, rect.Width - 4, 1), fill);
        batch.Draw(pixel, new Rectangle(rect.X + 1, rect.Y + 2, rect.Width - 2, rect.Height - 4), fill);
    }
    private static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Hud." + key);

    internal GroupManagementPanel(Action<string> log) => this.log = log;
    internal bool IsOpenFor(GroupKey key) => selected == key;
    internal bool VisiblePanel(bool status) => selected is GroupKey key && (key.Kind == GroupKind.Status) == status &&
        (!status || StatusBuffRegistry.UsesPanel(key.Type)) && hasLayout && screenWidth == Main.screenWidth && screenHeight == Main.screenHeight && scale == Main.UIScale;

    internal void Toggle(GroupKey key)
    {
        if (key.Kind == GroupKind.Individual ||
            (key.Kind == GroupKind.Status && !StatusBuffRegistry.UsesPanel(key.Type))) return;
        if (selected == key) { Close("toggle"); return; }
        bool switching = selected.HasValue;
        BlurSearch();
        SetQuery("");
        selected = key;
        StatusBuffRegistry.SetOpen(key.Kind == GroupKind.Status ? key.Type : 0);
        cachedStatusRows = null;
        statusRows = Array.Empty<StatusDisplayRow>();
        firstRow = 0;
        dragging = hasLayout = false;
        cachedMembers = Array.Empty<BuffEntry>();
        cachedColumns = 0;
        log($"[SBM][HUD][COMPACT] management action={(switching ? "switch" : "open")} kind={key.Kind} owner={key.Owner} type={key.Type}");
    }

    internal void Close(string reason)
    {
        bool wasOpen = selected.HasValue;
        BlurSearch();
        SetQuery("");
        selected = null;
        StatusBuffRegistry.SetOpen(0);
        cachedStatusRows = null;
        statusRows = Array.Empty<StatusDisplayRow>();
        searchBounds = Rectangle.Empty;
        panel = Rectangle.Empty;
        firstRow = maxRow = cachedColumns = 0;
        dragging = hasLayout = false;
        rows = Array.Empty<ManagementRow>();
        cachedMembers = Array.Empty<BuffEntry>();
        if (wasOpen) log("[SBM][HUD][COMPACT] management action=close reason=" + reason);
    }

    // UpdateUI claims scroll/world mouse ownership from the last committed
    // layout, never dispatches a member action from a stale snapshot.
    internal void ReserveInput()
    {
        if (StatisticsWindowSystem.PointerOwned || !selected.HasValue || !hasLayout || screenWidth != Main.screenWidth ||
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

    private static void Text(SpriteBatch batch, string text, int x, int y, int width, Color color, float maxScale = 1f, bool fitWhole = false)
    {
        // Preserve native-size glyphs whenever height allows; fit width by
        // readable prefix rather than shrinking long labels into tiny text.
        var font = FontAssets.MouseText.Value;
        float fit = Math.Min(maxScale, 22f / Math.Max(1f, font.MeasureString("Ag").Y));
        if (fit <= 0f || width <= 0) return;
        if (fitWhole) fit = Math.Min(fit, width / Math.Max(1f, font.MeasureString(text).X));
        else text = StatisticsWindowPolicy.FitText(text, width / fit, v => font.MeasureString(v).X);
        var position = new Vector2(x, y);
        batch.DrawString(font, text, position + Vector2.One, Color.Black * .65f,
            0f, Vector2.Zero, fit, SpriteEffects.None, 0f);
        batch.DrawString(font, text, position, color, 0f, Vector2.Zero, fit, SpriteEffects.None, 0f);
    }

    // Same geometry as the plain text path; measure and paint complete native
    // color tags, retaining uncolored accent and existing row heights.
    private static void RichText(SpriteBatch batch, string text, int x, int y, int width, Color color, float maxScale = 0.8f)
    {
        var font = FontAssets.MouseText.Value;
        float measured = ChatManager.GetStringSize(font, text, Vector2.One).X;
        float fit = Math.Min(Math.Min(maxScale, 22f / Math.Max(1f, font.MeasureString("Ag").Y)), width / Math.Max(1f, measured));
        if (fit > 0f)
            ChatManager.DrawColorCodedStringWithShadow(batch, font, text,
                new Vector2(x, y), color, 0f, Vector2.Zero, new Vector2(fit));
    }

    private static string Section(BuffKind kind) => L(kind switch
    {
        BuffKind.Summon => "Minions",
        BuffKind.Sentry => "Sentries",
        BuffKind.Banner => "ManagementBanner",
        BuffKind.Unknown => "ManagementUnknown",
        _ => kind.ToString()
    });

    internal BuffEntry? DrawCommitted(SpriteBatch batch, BuffGroup[] groups, Rectangle anchor,
        BuffHudConfig config, bool equipment, bool allowInteraction)
    {
        if (selected is not GroupKey key) return null;
        var group = Array.Find(groups, g => g.Key == key && g.Key.Kind != GroupKind.Individual);
        if (group == null) { Close("membership-lost"); return null; }
        if (key.Kind == GroupKind.Status && !StatusBuffRegistry.UsesPanel(key.Type))
        { Close("status-mode-changed"); return null; }
        float uiScale = Math.Max(0.1f, Main.UIScale);
        if (!GroupManagementLayout.TryPlace((int)(Main.screenWidth / uiScale), (int)(Main.screenHeight / uiScale),
            new(anchor.X, anchor.Y, anchor.Width, anchor.Height), equipment, out var bounds))
        { Close("viewport"); return null; }

        panel = new Rectangle(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        screenWidth = Main.screenWidth; screenHeight = Main.screenHeight; scale = Main.UIScale;
        hasLayout = true;
        int columns = GroupManagementLayout.Columns(panel.Width);
        string culture = Language.ActiveCulture.Name;
        bool status = key.Kind == GroupKind.Status;
        if (status)
        {
            var content = StatusBuffRegistry.Rows(key.Type);
            if (!ReferenceEquals(cachedStatusRows, content) || cachedQuery != query || cachedCulture != culture)
            {
                statusRows = StatusBuffPolicy.Filter(content, query);
                cachedStatusRows = content;
                cachedQuery = query;
                cachedCulture = culture;
            }
        }
        else if (cachedColumns != columns || cachedQuery != query || cachedCulture != culture ||
            !cachedMembers.AsSpan().SequenceEqual(group.Children.AsSpan()))
        {
            var filtered = string.IsNullOrWhiteSpace(query) ? group.Children :
                group.Children.Where(member => Matches(member, query)).ToArray();
            rows = GroupManagementLayout.Rows(filtered, columns, GroupManagementLayout.ShouldUseOwnerSections(group));
            for (int i = 0; i < rows.Length; i++)
            {
                int step = BuffDuration.RowStep(rows[i].Members, group.IsSummon, GroupManagementLayout.RowHeight);
                if (step > GroupManagementLayout.RowHeight) rows[i] = rows[i] with { TimedSummon = true };
            }
            cachedMembers = (BuffEntry[])group.Children.Clone();
            cachedColumns = columns;
            cachedQuery = query;
            cachedCulture = culture;
        }
        int bodyHeight = GroupManagementLayout.BodyHeight(panel.Height);
        maxRow = status ? StatusBuffPolicy.MaxFirst(statusRows.Length, bodyHeight) :
            GroupManagementLayout.MaxFirstRow(rows, bodyHeight);
        firstRow = GroupManagementLayout.ScrollRow(firstRow, 0, maxRow);
        int x = panel.X + GroupManagementLayout.Margin;
        int listX = panel.X + GroupManagementLayout.ListInset(panel.Width);
        int listWidth = GroupManagementLayout.ListContentWidth(panel.Width);
        int bodyY = panel.Y + GroupManagementLayout.Top;
        var close = new Rectangle(panel.X + 8, panel.Y + 6, 34, 32);
        var clear = new Rectangle(panel.X + 8, panel.Y + 44, 32, 26);
        searchBounds = new Rectangle(clear.Right + 6, clear.Y, panel.Right - clear.Right - 14, 26);
        var track = new Rectangle(listX + listWidth + GroupManagementLayout.TrackGap, bodyY,
            GroupManagementLayout.TrackWidth, bodyHeight);
        int rowCount = status ? statusRows.Length : rows.Length;
        int thumbHeight = Math.Clamp((int)(track.Height * (double)Math.Max(1, rowCount - maxRow) / Math.Max(1, rowCount)), 16, track.Height);
        int travel = track.Height - thumbHeight;
        var mouse = new Point(Main.mouseX, Main.mouseY);
        bool inside = panel.Contains(mouse) && !StatisticsWindowSystem.PointerOwned;
        bool left = inside && Main.mouseLeft && Main.mouseLeftRelease;
        bool right = inside && Main.mouseRight && Main.mouseRightRelease;
        bool request = NativeCompactPolicy.CanDispatchCancellation(true, true, allowInteraction && !searchFocused, right);
        if (inside)
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll(ScrollOwner);
            // Clicks are consumed only for the actual committed panel bounds.
            if (left) Main.mouseLeftRelease = false;
            if (right) Main.mouseRightRelease = false;
        }
        if (left && close.Contains(mouse)) { Close("button"); return null; }
        if (left && clear.Contains(mouse))
        {
            BlurSearch();
            SetQuery("");
        }
        else if (left && searchBounds.Contains(mouse) && !searchFocused &&
            Main.CurrentInputTextTakerOverride == null && !Main.drawingPlayerChat && !Main.editSign && !Main.editChest)
        {
            searchSkin ??= new UIPanel { IgnoresMouseInteraction = true };
            searchFocused = true;
            enterWasDown = Keyboard.GetState().IsKeyDown(Keys.Enter);
            Main.clrInput();
            Main.inputTextEnter = Main.inputTextEscape = false;
            ClaimSearch();
        }
        else if (left && !searchBounds.Contains(mouse)) BlurSearch();
        if (!inside || !Main.mouseLeft || !track.Contains(mouse)) dragging = false;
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
        string title = status ? BuffHudPreviewState.StatusTitle(group.Children[0].Type) :
            BuffHudPreviewState.GroupName(group) + " [" + group.Children.Length + "]";
        var titleColor = group.IsDebuff ? new Color(255, 150, 150) : SummonBuffManager.Accent;
        int titleWidth = panel.Right - close.Right - 16;
        if (group.Key.Kind is GroupKind.Custom or GroupKind.Mod or GroupKind.Status)
            RichText(batch, title, close.Right + 8, panel.Y + 12, titleWidth, titleColor, 1f);
        else Text(batch, title, close.Right + 8, panel.Y + 12, titleWidth, titleColor);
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

        // Mirror the LMC native trash clear button to the left of search.
        if (clearSkin == null)
        {
            clearSkin = new UIAutoScaleTextTextPanel<string>("", 0.85f) { IgnoresMouseInteraction = true };
            var trash = new UIImage(TextureAssets.Trash) { ScaleToFit = true, IgnoresMouseInteraction = true,
                HAlign = 0.5f, VAlign = 0.5f };
            trash.Width.Set(22, 0); trash.Height.Set(22, 0);
            clearSkin.Append(trash);
        }
        clearSkin.SetPadding(0);
        clearSkin.Left.Set(clear.X, 0); clearSkin.Top.Set(clear.Y, 0);
        clearSkin.Width.Set(clear.Width, 0); clearSkin.Height.Set(clear.Height, 0);
        clearSkin.BackgroundColor = new Color(101, 70, 50) * background;
        clearSkin.BorderColor = gold * background;
        clearSkin.Recalculate();
        clearSkin.Draw(batch);
        searchSkin ??= new UIPanel { IgnoresMouseInteraction = true };
        searchSkin.SetPadding(0);
        searchSkin.Left.Set(searchBounds.X, 0); searchSkin.Top.Set(searchBounds.Y, 0);
        searchSkin.Width.Set(searchBounds.Width, 0); searchSkin.Height.Set(searchBounds.Height, 0);
        searchSkin.BackgroundColor = new Color(15, 23, 38) * background;
        searchSkin.BorderColor = (searchFocused ? gold : new Color(89, 115, 151)) * background;
        searchSkin.Recalculate();
        searchSkin.Draw(batch);
        if (CanKeepSearch) { ClaimSearch(); Main.instance.HandleIME(); }
        else if (searchFocused) BlurSearch();
        string display = searchFocused ? query + "|" : string.IsNullOrEmpty(query) ? L(status ? "StatusSearch" : "ManagementSearch") : query;
        bool placeholder = string.IsNullOrEmpty(query) && !searchFocused;
        int searchX = searchBounds.X + 6, searchWidth = searchBounds.Width - 12;
        if (placeholder)
        {
            float measured = FontAssets.MouseText.Value.MeasureString(display).X;
            float fit = Math.Min(Math.Min(0.9f, 22f / Math.Max(1f, FontAssets.MouseText.Value.MeasureString("Ag").Y)), searchWidth / Math.Max(1f, measured));
            searchX += Math.Max(0, (int)((searchWidth - measured * fit) / 2f));
        }
        Text(batch, display, searchX, searchBounds.Y + 4,
            placeholder ? searchBounds.Right - 6 - searchX : searchWidth,
            placeholder ? Color.Silver : Color.White, 0.9f, fitWhole: true);
        if (inside && clear.Contains(mouse) && !searchFocused) UICommon.TooltipMouseText(L("ManagementClearSearch"));
        batch.Draw(pixel, new Rectangle(x, bodyY - 5, panel.Width - 2 * GroupManagementLayout.Margin, 1), gold * background);
        int y = bodyY;
        BuffEntry? hovered = null;
        var removal = status ? null : RemovalPreviewPresentation.Current(Main.LocalPlayer);
        var counts = !status && group.Children.Any(member => member.Kind == BuffKind.Summon)
            ? new SummonRosterCounts.Counts(Main.LocalPlayer) : null;
        if (status)
        {
            if (statusRows.Length == 0)
                Text(batch, L(cachedStatusRows?.Length > 0 ? "StatusNoResults" : "StatusNoData"), listX, bodyY + 8, listWidth, Color.Silver);
            Color valueColor = SeriesValueColor.ForOwner(StatusBuffRegistry.OwnerName(group.Key.Type), gold);
            string ordinaryHex = $"{valueColor.R:X2}{valueColor.G:X2}{valueColor.B:X2}";
            int statusEnd = Math.Min(statusRows.Length, firstRow + bodyHeight / StatusBuffPolicy.RowHeight);
            for (int i = firstRow; i < statusEnd; i++, y += StatusBuffPolicy.RowHeight)
            {
                var item = statusRows[i];
                if (item.Header)
                {
                    batch.Draw(pixel, new Rectangle(listX, y, listWidth, StatusBuffPolicy.RowHeight - 2), new Color(23, 34, 56) * .85f);
                    batch.Draw(pixel, new Rectangle(listX, y, 2, StatusBuffPolicy.RowHeight - 2), gold);
                    Text(batch, item.Row.Section, listX + 8, y + 4, listWidth - 16, gold);
                    batch.Draw(pixel, new Rectangle(listX, y + StatusBuffPolicy.RowHeight - 3, listWidth, 1), gold * .8f);
                    continue;
                }
                int labelWidth = Math.Max(1, listWidth / 2 - 4);
                int valueX = listX + labelWidth + 8, valueWidth = Math.Max(1, listWidth - labelWidth - 8);
                Text(batch, item.Row.Label, listX, y + 4, labelWidth, Color.White);
                var font = FontAssets.MouseText.Value;
                float fit = Math.Min(1f, 22f / Math.Max(1f, font.MeasureString("Ag").Y));
                string displayValue = StatisticsWindowPolicy.FitText(item.Row.Value, valueWidth / fit, v => font.MeasureString(v).X);
                int rightX = valueX + Math.Max(0, (int)(valueWidth - font.MeasureString(displayValue).X * fit));
                string hex = StatisticsRows.Hex(item.Row.State, ordinaryHex);
                int rgb = Convert.ToInt32(hex, 16);
                var rowColor = item.Row.State == StatisticsValueState.Normal ? valueColor : new Color((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
                Text(batch, displayValue, rightX, y + 4, Math.Max(1, valueX + valueWidth - rightX), rowColor, fit);
                if (inside && allowInteraction && !searchFocused && new Rectangle(listX, y, listWidth, StatusBuffPolicy.RowHeight).Contains(mouse))
                    HudTooltipText.ShowWithHeadings("[c/E3C989:" + item.Row.Label + ":] [c/" + hex + ":" + item.Row.Value + "]" +
                        (string.IsNullOrEmpty(item.Row.Tooltip) ? "" : "\n" + item.Row.Tooltip), "",
                        BuffHudPreviewState.OwnerLine(group.Key.Owner));
            }
        }
        else if (rows.Length == 0) Text(batch, L("ManagementNoResults"), listX, bodyY + 8, listWidth, Color.Silver);
        int end = status ? firstRow : GroupManagementLayout.EndRow(rows, firstRow, bodyHeight);
        for (int i = firstRow; i < end; i++)
        {
            var row = rows[i];
            if (row.IsHeader)
            {
                if (row.Owner != null)
                    RichText(batch, (row.Owner.Length == 0 ? BuffHudPreviewState.OwnerSectionName(row.Owner) : BuffHudPreviewState.OwnerTitle(row.Owner)) + " [" + row.SectionCount + "]",
                        listX, y + 4, listWidth, SummonBuffManager.Accent, 1f);
                else Text(batch, Section(row.Kind) + " [" + row.SectionCount + "]", listX, y + 4, listWidth,
                    row.Kind == BuffKind.Debuff ? new Color(255, 150, 150) : SummonBuffManager.Accent, 1f);
                batch.Draw(pixel, new Rectangle(listX, y + row.Height - 3, listWidth, 1), gold * background);
            }
            else
            {
                for (int j = 0; j < row.Members.Length; j++)
                {
                    var member = row.Members[j];
                    var cell = new Rectangle(listX + j * GroupManagementLayout.Pitch, y + 3,
                        GroupManagementLayout.IconSize, GroupManagementLayout.IconSize);
                    bool over = inside && !searchFocused && cell.Contains(mouse);
                    if (over)
                    {
                        batch.Draw(pixel, new Rectangle(cell.X - 1, cell.Y - 1, cell.Width + 2, cell.Height + 2), gold * background);
                        hovered = member;
                    }
                    NativeGroupRenderer.DrawIcon(batch, member.Type, cell, opacity);
                    if (config.ShowInnerRuleBadges)
                        NativeGroupRenderer.DrawMarks(batch, cell, RulePresentation.NormalizeMark(member.Mark, member.Problems), Math.Min(1f, opacity * 1.2f));
                    if (RemovalPreviewPresentation.ShowMember(config, member, removal))
                        RemovalPreviewPresentation.Draw(batch, cell, opacity);
                    bool summon = member.Kind == BuffKind.Summon || member.SentryBody;
                    if (summon)
                        NativeGroupRenderer.DrawSummonCounter(batch, member.SentryBody
                            ? SentryRoster.Counter(Main.LocalPlayer, member.Type) : SummonRosterCounts.Label(Main.LocalPlayer, member.Type, counts),
                            cell, Color.White, 1f, GroupManagementLayout.Pitch, GroupManagementLayout.RowHeight - 3, 0.45f);
                    NativeGroupRenderer.DrawDuration(batch, member, cell, summon, GroupManagementLayout.Pitch, row.Height - 3);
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
        RoundedThumb(batch, pixel, new Rectangle(track.X + 1, thumbY, track.Width - 2, thumbHeight),
            Color.Black * background, Color.White * background);
        batch.Draw(pixel, new Rectangle(x, panel.Bottom - GroupManagementLayout.Bottom,
            panel.Width - 2 * GroupManagementLayout.Margin, 1), gold * background);
        Text(batch, L(status ? "StatusReadOnlyHint" : "ManagementCancelHint"), x, panel.Bottom - 25, panel.Width - 2 * GroupManagementLayout.Margin, Color.White, 1f);
        if (hovered is BuffEntry entry)
            BuffHudPreviewState.ShowBuffTooltip(Main.LocalPlayer, entry, compact: true, interactive: allowInteraction);
        return request && !searchFocused ? hovered : null;
    }
}
