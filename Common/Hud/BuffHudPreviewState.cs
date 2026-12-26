using System;
using AnakinsQoL.Internal;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.UI;
using Terraria.UI.Chat;

namespace SummonBuffManager.Common.Hud;

// Read-only side-by-side group browser. Actual HUD replacement and native
// cancel/hover hooks remain behind the next runtime verification gate.
internal sealed class BuffHudPreviewState : UIState
{
    private readonly Action close;
    private readonly Func<Vector2> pointer;
    private UIPanel panel;
    private UIList groups, details;
    private UIScrollbar groupScroll, detailScroll;
    private readonly List<(GroupKey Key, UIElement Row)> groupRows = new();
    private readonly List<(BuffEntry Entry, UIAutoScaleTextTextPanel<string> Row)> childRows = new();
    private BuffGroup[] snapshot = Array.Empty<BuffGroup>();
    private GroupKey? selected, pinned;
    private int refresh;
    private bool lastOuterBadges, lastInnerBadges, lastGemIcons;
    private float viewportWidth, viewportHeight;
    private static string L(string key) => Language.GetTextValue("Mods.SummonBuffManager.Hud." + key);

    internal BuffHudPreviewState(Action close, Func<Vector2> pointer)
    {
        this.close = close;
        this.pointer = pointer;
    }

    public override void OnInitialize()
    {
        panel = new UIPanel { BackgroundColor = new Color(73, 53, 42) * 0.9f,
            BorderColor = new Color(227, 201, 137) };
        panel.SetPadding(8);
        Append(panel);
        var title = new UIAutoScaleTextTextPanel<string>(L("Title"), 1f)
        {
            TextColor = SummonBuffManager.Accent,
            IgnoresMouseInteraction = true
        };
        title.Top.Set(4, 0);
        title.Width.Set(-38, 1);
        title.Height.Set(32, 0);
        panel.Append(title);
        var dismiss = new UIAutoScaleTextTextPanel<string>("X", 1f);
        dismiss.Top.Set(4, 0);
        dismiss.Left.Set(-34, 1);
        dismiss.Width.Set(34, 0);
        dismiss.Height.Set(32, 0);
        dismiss.OnLeftClick += (_, _) => close();
        panel.Append(dismiss);
        var hint = new UIAutoScaleTextTextPanel<string>(L("Hint"), 0.78f)
        {
            DrawPanel = false, IgnoresMouseInteraction = true
        };
        hint.Top.Set(39, 0);
        hint.Width.Set(0, 1);
        hint.Height.Set(28, 0);
        panel.Append(hint);

        groups = MakeList(out groupScroll, 0, 0.42f);
        details = MakeList(out detailScroll, 0.42f, 0.58f);
        ApplyBounds();
        Refresh(true);
    }

    private UIList MakeList(out UIScrollbar scrollbar, float left, float width)
    {
        var list = new UIList { ListPadding = 4, ManualSortMethod = _ => { } };
        list.Top.Set(72, 0);
        list.Left.Set(0, left);
        list.Width.Set(-24, width);
        list.Height.Set(-72, 1);
        panel.Append(list);
        scrollbar = new UIScrollbar();
        scrollbar.Top.Set(72, 0);
        scrollbar.Left.Set(-20, left + width);
        scrollbar.Height.Set(-72, 1);
        panel.Append(scrollbar);
        list.SetScrollbar(scrollbar);
        return list;
    }

    private void ApplyBounds()
    {
        float scale = Math.Max(0.1f, Main.UIScale);
        viewportWidth = Main.screenWidth / scale;
        viewportHeight = Main.screenHeight / scale;
        float width = Math.Min(760, Math.Max(200, viewportWidth - 32));
        float height = Math.Min(460, Math.Max(160, viewportHeight - 32));
        panel.Width.Set(width, 0);
        panel.Height.Set(height, 0);
        panel.HAlign = 0.5f;
        panel.VAlign = 0.5f;
        Recalculate();
    }

    private static readonly Regex ColorTag = new(@"\[c/[0-9a-fA-F]{6,8}:([^\[\]\r\n]+)\]", RegexOptions.Compiled);

    // Keep plain text from supported color tags, never execute external
    // registered chat handlers merely to display a preview caption.
    private static string Plain(string text) => ChatManager.Regexes.Format.Replace(text ?? "", match =>
    {
        var color = ColorTag.Match(match.Value);
        return color.Success && color.Length == match.Length ? color.Groups[1].Value : " ";
    }).Trim();

    private static string Name(int id) => id < 0 ? SentryRoster.Name(id) : id > 0 && id < BuffLoader.BuffCount ?
        Plain(Lang.GetBuffName(id)).Replace('\r', ' ').Replace('\n', ' ') : id.ToString();

    internal static string GroupName(BuffGroup group) => group.Key.Kind switch
    {
        GroupKind.Mod => OwnerTitle(group.Key.Owner),
        GroupKind.Individual or GroupKind.Status => Name(group.Children[0].Type),
        GroupKind.Custom => CustomGroupNames.Caption(group.Key.Type, group.CustomName,
            Language.GetTextValue("Mods.SummonBuffManager.Hud.Custom", group.Key.Type), group.CustomColorHex),
        _ => L(group.Key.Kind.ToString())
    };

    private UIAutoScaleTextTextPanel<string> Row(string label, int id, RuleMark mark = RuleMark.None, bool inner = false, BuffGroup group = null)
    {
        var row = new UIAutoScaleTextTextPanel<string>(label, 0.78f)
        {
            BackgroundColor = new Color(101, 70, 50, 224)
        };
        row.SetPadding(5);
        row.Width.Set(0, 1);
        row.Height.Set(38, 0);
        // Same resolved group asset as the compact/pixel renderers; child
        // rows retain their own registered Buff textures.
        UIElement icon = null;
        if (group != null && GroupIcons.TryResolve(group, out var resolved))
            icon = new GroupIconElement(resolved, group.Key.Kind != GroupKind.Individual);
        else if (id < 0 && SentryRoster.Icon(id) is { Valid: true } sentry)
            icon = new GroupIconElement(sentry, false);
        else if (id > 0 && id < TextureAssets.Buff.Length && TextureAssets.Buff[id] != null)
            icon = new GroupIconElement(new GroupIcons.Icon(TextureAssets.Buff[id]), false);
        if (icon != null)
        {
            icon.VAlign = 0.5f;
            icon.Width.Set(22, 0);
            icon.Height.Set(22, 0);
            // Reserve the icon gutter via symmetric padding so centered
            // text cannot overlap the image in narrow rows.
            row.PaddingLeft = row.PaddingRight = 28;
            row.Append(icon);
            icon.Left.Set(-25, 0);
            // Legacy list uses 22px icons; badge keeps series 14px geometry.
            var removal = new RemovalPreviewPresentation.ListBadge(id, inner, group) { IgnoresMouseInteraction = true };
            removal.Width.Set(14, 0);
            removal.Height.Set(14, 0);
            removal.VAlign = 1f;
            icon.Append(removal);
        }
        if (mark != RuleMark.None && (inner ? ModContent.GetInstance<BuffHudConfig>().ShowInnerRuleBadges : ModContent.GetInstance<BuffHudConfig>().ShowOuterRuleBadges))
        {
            row.PaddingLeft = row.PaddingRight = 28;
            bool red = (mark & RuleMark.Rejected) != 0;
            bool orange = (mark & RuleMark.Corrected) != 0;
            void AddBadge(RuleMark state, float y)
            {
                var badge = new RuleBadge(state) { IgnoresMouseInteraction = true, HAlign = 1f, VAlign = 0.5f };
                badge.Left.Set(23, 0);
                badge.Top.Set(y, 0);
                row.Append(badge);
            }
            if (red) AddBadge(RuleMark.Rejected, orange ? -8 : 0);
            if (orange) AddBadge(RuleMark.Corrected, red ? 8 : 0);
        }
        return row;
    }

    private static Color RowColor(RuleMark mark, bool debuff) =>
        (mark & RuleMark.Rejected) != 0 || debuff ? new Color(255, 150, 150) :
        (mark & RuleMark.Corrected) != 0 ? SummonBuffManager.Accent : Color.White;

    internal static void ShowMarked(string body, RuleMark mark, string footer = null, RuleProblem problems = RuleProblem.None)
    {
        MarkText(mark, out string heading, out string explanation, problems);
        HudTooltipText.ShowWithHeadings(explanation + body, heading, footer);
    }

    internal static void MarkText(RuleMark mark, out string heading, out string explanation, RuleProblem problems = RuleProblem.None)
    {
        (heading, explanation) = RulePresentation.Text(mark, problems, L);
    }

    private static bool Same(BuffGroup[] a, BuffGroup[] b) =>
        a.Length == b.Length && a.Zip(b, (x, y) => x.Key == y.Key && x.CustomName == y.CustomName && x.CustomIcon == y.CustomIcon && x.CustomColorHex == y.CustomColorHex &&
            x.Children.SequenceEqual(y.Children)).All(equal => equal);

    private void Refresh(bool force = false)
    {
        var config = ModContent.GetInstance<BuffHudConfig>();
        var next = SentryRoster.Present(BuffSnapshot.CaptureLive(Main.LocalPlayer, config), config);
        force |= lastOuterBadges != config.ShowOuterRuleBadges || lastInnerBadges != config.ShowInnerRuleBadges ||
            lastGemIcons != config.UseGemGroupIcons;
        lastGemIcons = config.UseGemGroupIcons;
        lastOuterBadges = config.ShowOuterRuleBadges;
        lastInnerBadges = config.ShowInnerRuleBadges;
        if (!force && Same(snapshot, next))
            return;
        snapshot = next;
        if (pinned.HasValue && !snapshot.Any(g => g.Key == pinned.Value))
            pinned = null;
        if (selected.HasValue && !snapshot.Any(g => g.Key == selected.Value))
            selected = null;
        selected ??= snapshot.Length > 0 ? snapshot[0].Key : null;
        groups.Clear();
        groupRows.Clear();
        foreach (BuffGroup group in snapshot)
        {
            GroupKey key = group.Key;
            var row = Row(GroupName(group) + (group.Key.Kind == GroupKind.Status ? "" : " (" + group.Children.Length + ")"), 0,
                RulePresentation.NormalizeMark(group.Mark, group.Problems), group: group);
            row.TextColor = RowColor(RulePresentation.NormalizeMark(group.Mark, group.Problems), group.IsDebuff);
            row.OnLeftClick += (_, _) =>
            {
                pinned = pinned == key ? null : key;
                selected = key;
                ShowChildren();
            };
            groups.Add(row);
            groupRows.Add((key, row));
        }
        ShowChildren();
    }

    private void ShowChildren()
    {
        details.Clear();
        childRows.Clear();
        BuffGroup group = snapshot.FirstOrDefault(g => g.Key == (pinned ?? selected));
        if (group == null)
            return;
        // Diagnostic browser does not turn an external status into a Buff roster.
        if (group.Key.Kind == GroupKind.Status) return;
        foreach (BuffEntry entry in group.Children)
        {
            var row = Row(Name(entry.Type), entry.Type, RulePresentation.NormalizeMark(entry.Mark, entry.Problems), true);
            row.TextColor = RowColor(RulePresentation.NormalizeMark(entry.Mark, entry.Problems), entry.Kind == BuffKind.Debuff);
            details.Add(row);
            childRows.Add((entry, row));
        }
        RefreshTimes();
    }

    private void RefreshTimes()
    {
        Player player = Main.LocalPlayer;
        foreach (var child in childRows)
        {
            int slot = child.Entry.Slot;
            string text = Name(child.Entry.Type);
            if (child.Entry.SentryBody)
                text += " " + SentryRoster.Counter(player, child.Entry.Type) + " " + SentryRoster.Duration(child.Entry.Type, true);
            if (slot >= 0 && slot < player.buffType.Length && slot < player.buffTime.Length &&
                player.buffType[slot] == child.Entry.Type && Main.TryGetBuffTime(slot, out int ticks) && ticks > 2)
                text += " / " + Lang.LocalizedDuration(TimeSpan.FromSeconds(ticks / 60), true, false);
            child.Row.SetText(text);
        }
    }

    // Mirror LMC's bounded native-color and bilingual-title policy.
    internal static string OwnerSectionName(string owner) =>
        string.IsNullOrEmpty(owner) ? L("ManagementUnknown") :
        Plain(OwnerTitle(owner)).Replace('\r', ' ').Replace('\n', ' ').Trim();

    internal static string OwnerTitle(string owner)
    {
        string title = owner == "Terraria" ? L("Terraria") :
            ModLoader.TryGetMod(owner, out Mod source) ? source.DisplayName : owner;
        return SafeCaption(title, owner);
    }

    internal static string StatusTitle(int id) => id > 0 && id < BuffLoader.BuffCount
        ? SafeCaption(Lang.GetBuffName(id), Name(id)) : Name(id);

    private static string SafeCaption(string title, string fallback)
    {
        title = ChatManager.Regexes.Format.Replace((title ?? "").Replace('\r', ' ').Replace('\n', ' '), match =>
        {
            var color = ColorTag.Match(match.Value);
            if (!color.Success || color.Length != match.Length)
                return " ";
            string rgb = match.Value.Substring(3, match.Value.IndexOf(':') - 3);
            return "[c/" + rgb[^6..] + ":" + color.Groups[1].Value + "]";
        }).Trim();

        if (string.IsNullOrWhiteSpace(title))
            return fallback;
        return title;
    }

    internal static string OwnerLine(string owner)
    {
        if (!ModContent.GetInstance<BuffHudConfig>().ShowSourceMod ||
            string.Equals(owner, "SummonBuffManager", StringComparison.Ordinal))
            return "";
        string title = OwnerTitle(owner);
        foreach (Match boundary in Regex.Matches(title, @"(?<=\]) +(?=\[c/[0-9a-fA-F]{6}:[\u3400-\u9FFF])"))
        {
            string first = title[..boundary.Index];
            string plainFirst = Plain(first);
            if (Regex.IsMatch(plainFirst, "[A-Za-z]") && !Regex.IsMatch(plainFirst, @"[\u3400-\u9FFF]"))
                return "[c/E3C989:" + L("Owner") + "]\n" + first + "\n" +
                    title[(boundary.Index + boundary.Length)..];
        }
        if (ColorTag.IsMatch(title))
            return "[c/E3C989:" + L("Owner") + "]\n" + title;
        return "[c/E3C989:" + L("Owner") + "] " + title.Replace('[', '［').Replace(']', '］');
    }

    internal static bool ShowBuffTooltip(Player player, BuffEntry entry, bool compact = false, bool interactive = false)
    {
        try { return PresentBuffTooltip(player, entry, compact, interactive); }
        catch (Exception ex)
        {
            HudTooltipText.ReportFailure("buff", ex);
            // The hover was handled, even if presentation failed. Do not
            // fall through to another tooltip or repeat the native callback.
            return true;
        }
    }

    private static bool PresentBuffTooltip(Player player, BuffEntry entry, bool compact, bool interactive)
    {
        if (entry.SentryBody) return SentryRoster.Hover(player, entry, interactive);
        int id = entry.Type, slot = entry.Slot;
        if (slot < 0 || slot >= player.buffType.Length || player.buffType[slot] != id ||
            id <= 0 || id >= BuffLoader.BuffCount)
            return false;
        // Registered statuses use their ordinary native tooltip chain on
        // every actual live hover, including roster and preview surfaces.
        if (entry.StatusBuff || StatusBuffRegistry.Contains(id))
            return NativeGroupRenderState.ShowStatusTooltip(player, entry, entry.Mark, entry.Problems);
        // Only the committed compact target can request native banner rendering.
        // Use the exact native hover path, not a reconstructed monster list.
        if (compact && id == Terraria.ID.BuffID.MonsterBanner)
        {
            string bannerName = Lang.GetBuffName(id) ?? "";
            string bannerTip = Main.GetBuffTooltip(player, id);
            int rare = Main.meleeBuff[id] ? -10 : 0;
            BuffLoader.ModifyBuffText(id, ref bannerName, ref bannerTip, ref rare);
            Main.bannerMouseOver = true;
            Main.instance.MouseTextHackZoom(bannerName, rare, 0, bannerTip);
            return true;
        }
        string name = ChatManager.Regexes.Format.Replace(Lang.GetBuffName(id) ?? "", match =>
        {
            var color = ColorTag.Match(match.Value);
            return color.Success && color.Length == match.Length ? match.Value : " ";
        });
        // Native dynamic tooltip API used by DragonLens. No buff mutation.
        // Native banner details are drawn separately in MouseText_DrawBuffTooltip.
        // Keep that native path authoritative; the preview must not invent a list.
        string description = id == Terraria.ID.BuffID.MonsterBanner ?
            L("BannerNativeTooltip") : Main.GetBuffTooltip(player, id);
        if (compact)
        {
            int rare = Main.meleeBuff[id] ? -10 : 0;
            BuffLoader.ModifyBuffText(id, ref name, ref description, ref rare);
        }
        var hud = ModContent.GetInstance<BuffHudConfig>();
        string remaining = "";
        if (BuffDuration.TryRead(player, entry, out int ticks))
        {
            string time = Lang.LocalizedDuration(TimeSpan.FromSeconds(ticks / 60), false, true);
            remaining = "[c/E3C989:" + L("TimeLeft") + "] " + time;
        }
        string cancel = interactive && hud.ShowUsageHints && NativeBuffCancellation.CanOfferCancel(player, entry)
            ? "[c/AAAAAA:" + L("CancelHint") + "]" : "";
        string identity = id < Terraria.ID.BuffID.Count ? Terraria.ID.BuffID.Search.GetName(id) : ModContent.GetModBuff(id)?.Name;
        string footer = string.Join("\n", new[] {
            remaining, cancel,
            string.IsNullOrEmpty(identity) ? "" : "[c/E3C989:" + L("ContentIdentity") + "] " + identity,
            OwnerLine(entry.Owner) }.Where(value => !string.IsNullOrEmpty(value)));
        var removal = RemovalPreviewPresentation.Current(player);
        if (RemovalPreviewPresentation.ShowMember(hud, entry, removal) && removal.TryFreed(id, out double freed))
        {
            MarkText(entry.Mark, out string heading, out string explanation, entry.Problems);
            HudTooltipText.ShowWithHeadings(explanation + RemovalPreviewPresentation.Body(removal, freed, group: false) +
                "\n" + name + "\n" + description, RemovalPreviewPresentation.AppendHeading(heading, true), footer);
        }
        else ShowMarked(name + "\n" + description, entry.Mark, footer, entry.Problems);
        return true;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch);
        Player player = Main.LocalPlayer;
        foreach (var child in childRows)
            if (child.Row.IsMouseHovering && ShowBuffTooltip(player, child.Entry))
                return;

        foreach (var pair in groupRows)
        {
            if (!pair.Row.IsMouseHovering)
                continue;
            var group = snapshot.FirstOrDefault(g => g.Key == pair.Key);
            if (group == null)
                return;
            if (group.Key.Kind == GroupKind.Individual)
                ShowBuffTooltip(player, group.Children[0]);
            else
                NativeGroupRenderState.ShowGroupTooltip(spriteBatch, group,
                    ModContent.GetInstance<BuffHudConfig>(), pair.Row.GetDimensions().ToRectangle(),
                    "RenderPreviewHint", textOnly: true);
            return;
        }
    }

    public override void Update(GameTime gameTime)
    {
        if (panel == null)
            return;
        float scale = Math.Max(0.1f, Main.UIScale);
        if (viewportWidth != Main.screenWidth / scale || viewportHeight != Main.screenHeight / scale)
            ApplyBounds();
        base.Update(gameTime);
        if (panel.ContainsPoint(pointer()))
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.LockVanillaMouseScroll("SummonBuffManager/HudPreview");
        }
        if (++refresh >= 15)
        {
            refresh = 0;
            Refresh();
            RefreshTimes();
        }
        foreach (var pair in groupRows)
        {
            if (pair.Row is UIAutoScaleTextTextPanel<string> row)
                row.BackgroundColor = pair.Key == pinned ? new Color(145, 91, 56) :
                    pair.Key == selected ? new Color(121, 79, 53) : new Color(101, 70, 50, 224);
            if (!pinned.HasValue && pair.Row.IsMouseHovering && selected != pair.Key)
            {
                selected = pair.Key;
                ShowChildren();
            }
        }
    }
}
