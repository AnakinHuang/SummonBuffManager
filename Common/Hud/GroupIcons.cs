using System;
using System.Collections.Generic;
using AnakinsQoL.Internal;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace SummonBuffManager.Common.Hud;

// Native, loader-owned resources only. Optional assets are resolved once
// per content load, never probed or decoded in the rendering transaction.
internal static class GroupIcons
{
    private static readonly Dictionary<GroupKind, Asset<Texture2D>> presets = new();
    private static readonly Dictionary<SemanticGroupIcon, Icon> semantic = new();
    private static readonly Dictionary<int, Icon> customGems = new();
    private static Asset<Texture2D> forest, unknown;

    private static int PresetItem(GroupKind kind) => kind switch
    {
        // Merged parents and their split children never coexist.
        // Reuse those two colors so all simultaneous preset groups are distinct.
        GroupKind.Equipment or GroupKind.Armor => ItemID.LargeDiamond,
        GroupKind.Accessory => ItemID.LargeSapphire,
        GroupKind.Placeable => ItemID.LargeTopaz,
        GroupKind.Companions or GroupKind.Pets => ItemID.LargeEmerald,
        GroupKind.Summon => ItemID.LargeAmber,
        GroupKind.Ordinary => ItemID.LargeAmethyst,
        GroupKind.Debuff => ItemID.LargeRuby,
        _ => 0
    };

    private static Asset<Texture2D> Native(string path, Action<string> warn)
    {
        try
        {
            return ModContent.RequestIfExists<Texture2D>("Terraria/Images/" + path,
                out var asset, AssetRequestMode.ImmediateLoad) ? asset : null;
        }
        catch (Exception ex)
        {
            warn?.Invoke("Optional group icon " + path + ": " + ex.GetType().Name);
            return null;
        }
    }

    // Native ItemSlot uses a 3 x 6 atlas with a two-pixel trailing gutter.
    private static Icon Extra54(Asset<Texture2D> asset, int index)
    {
        if (asset?.Value is not Texture2D texture || index < 0 || index >= 18 ||
            texture.Width % 3 != 0 || texture.Height % 6 != 0) return default;
        int w = texture.Width / 3, h = texture.Height / 6;
        return new(asset, new Rectangle(index % 3 * w, index / 3 * h, w - 2, h - 2));
    }

    // Match UIAchievementListItem: unlocked half, eight columns,
    // 64px art on a 66px stride. The registry supplies the real index.
    private static Icon Achievement(Asset<Texture2D> asset, string key, Action<string> warn)
    {
        try
        {
            if (asset == null || Main.Achievements == null || Main.Achievements.GetAchievement(key) == null)
                return default;
            int index = Main.Achievements.GetIconIndex(key);
            if (index < 0) return default;
            return new(asset, new Rectangle(index % 8 * 66, index / 8 * 66, 64, 64));
        }
        catch (Exception ex)
        {
            warn?.Invoke("Optional achievement group icon " + key + ": " + ex.GetType().Name);
            return default;
        }
    }

    private static Icon Zenith(Asset<Texture2D> asset)
    {
        if (asset?.Value is not Texture2D texture || texture.Width % 7 != 0 || texture.Height % 16 != 0)
            return default;
        return new(asset, new Rectangle(0, 0, texture.Width / 7, texture.Height / 16), AnimateZenith: true);
    }

    internal static void Load(Action<string> warn)
    {
        Clear();
        if (Main.dedServ) return;
        var items = new Dictionary<int, Asset<Texture2D>>();
        foreach (GroupKind kind in Enum.GetValues<GroupKind>())
        {
            int id = PresetItem(kind);
            if (id <= 0) continue;
            if (!items.TryGetValue(id, out var asset))
            {
                asset = Native("Item_" + id, warn);
                items.Add(id, asset);
            }
            presets[kind] = asset;
        }
        // Native Bestiary Surface filter: frame 0 in the 16 x 5 atlas.
        forest = Native("UI/Bestiary/Icon_Tags_Shadow", warn);
        presets[GroupKind.Terraria] = Native("Item_" + ItemID.TreeGlobe, warn);
        // Bestiary Unknown is the common default, not a background texture.
        unknown = Native("UI/Bestiary/Icon_Locked", warn);
        if (presets[GroupKind.Companions] == null)
            presets[GroupKind.Companions] = Native("Item_" + ItemID.MechdusaSummon, warn);
        var debuff = Native("Debuff_Icon", warn) ?? Native("UI/Debuff_Icon", warn);
        if (presets[GroupKind.Debuff] == null) presets[GroupKind.Debuff] = debuff;

        var extra54 = Native("Extra_54", warn);
        var achievements = Native("UI/Achievements", warn);
        var everything = Zenith(Native("UI/IconEverythingAnimated", warn));
        semantic[SemanticGroupIcon.World] = everything.Valid ? everything : new(Native("UI/IconEverything", warn));
        semantic[SemanticGroupIcon.Equipment] = Extra54(extra54, 15);
        semantic[SemanticGroupIcon.Armor] = Achievement(achievements, "MATCHING_ATTIRE", warn);
        semantic[SemanticGroupIcon.Accessory] = Achievement(achievements, "GET_TERRASPARK_BOOTS", warn);
        semantic[SemanticGroupIcon.Companions] = Extra54(extra54, 7);
        semantic[SemanticGroupIcon.Pets] = Extra54(extra54, 8);
        semantic[SemanticGroupIcon.Debuff] = new(debuff);
        semantic[SemanticGroupIcon.Summon] = new(Native("Item_" + ItemID.SlimeStaff, warn));
        semantic[SemanticGroupIcon.Placeable] = new(Native("Item_" + ItemID.BewitchingTable, warn));
        // The blue/green/yellow defaults match the three title palettes.
        customGems[1] = new(presets[GroupKind.Accessory]);
        customGems[2] = new(presets[GroupKind.Pets]);
        customGems[3] = new(presets[GroupKind.Placeable]);
        foreach (var pair in semantic)
            if (!pair.Value.Valid) warn?.Invoke("Semantic group icon unavailable: " + pair.Key + "; using existing fallback.");
        foreach (var pair in customGems)
            if (!pair.Value.Valid) warn?.Invoke("Custom gem icon unavailable: " + pair.Key + "; using existing fallback.");
    }

    internal static void Clear()
    {
        presets.Clear();
        semantic.Clear();
        customGems.Clear();
        forest = null;
        unknown = null;
    }

    internal readonly record struct Icon(Asset<Texture2D> Asset, Rectangle? Source = null, bool AnimateZenith = false)
    {
        private Rectangle? CurrentSource()
        {
            if (!AnimateZenith || Source is not Rectangle frame) return Source;
            // Pure visual phase: never consume Main.rand or add a game hook.
            frame.Y += frame.Height * GroupIconPolicy.ZenithFrame(Main.GameUpdateCount);
            return frame;
        }

        internal bool Valid
        {
            get
            {
                var texture = Asset?.Value;
                if (texture == null || texture.IsDisposed || texture.Width <= 0 || texture.Height <= 0)
                    return false;
                if (CurrentSource() is not Rectangle source) return true;
                return source.Width > 0 && source.Height > 0 && source.X >= 0 && source.Y >= 0 &&
                    source.Right <= texture.Width && source.Bottom <= texture.Height;
            }
        }

        internal bool Draw(SpriteBatch batch, Rectangle bounds, Color color)
        {
            if (!Valid) return false;
            var texture = Asset.Value;
            if (CurrentSource() is not Rectangle source)
                return RoundedIcon.DrawFit(batch, texture, bounds, color);
            if (bounds.Width <= 0 || bounds.Height <= 0) return false;
            float fit = Math.Min((float)bounds.Width / source.Width, (float)bounds.Height / source.Height);
            var position = new Vector2(bounds.X + (bounds.Width - source.Width * fit) / 2f,
                bounds.Y + (bounds.Height - source.Height * fit) / 2f);
            return RoundedIcon.TryDrawNative(batch, texture, source, position, color, 0f,
                Vector2.Zero, fit, SpriteEffects.None, 0f);
        }
    }

    // Use the existing rounded geometry with the series panel color.
    // No PNG, owned texture, batch state changes, or per-frame asset probing.
    internal static void Draw(SpriteBatch batch, Icon icon, Rectangle bounds, float opacity,
        bool grouped, int backgroundInset = 0)
    {
        if (!icon.Valid) return;
        if (grouped)
        {
            var inner = new Rectangle(bounds.X + backgroundInset, bounds.Y + backgroundInset,
                bounds.Width - 2 * backgroundInset, bounds.Height - 2 * backgroundInset);
            if (inner.Width > 0 && inner.Height > 0)
            {
                int radius = Math.Max(0, RoundedIconGeometry.Radius(bounds.Width, bounds.Height) - backgroundInset);
                var pixel = TextureAssets.MagicPixel.Value;
                Color background = new Color(23, 34, 56) * opacity;
                for (int y = 0; y < inner.Height;)
                {
                    int cut = RoundedIconGeometry.Cut(inner.Width, inner.Height, radius, y);
                    int next = RoundedIconGeometry.NextBand(inner.Width, inner.Height, radius, y);
                    int width = inner.Width - 2 * cut;
                    if (width > 0)
                        batch.Draw(pixel, new Rectangle(inner.X + cut, inner.Y + y, width, next - y), background);
                    y = next;
                }
            }
        }
        icon.Draw(batch, bounds, Color.White * opacity);
    }

    private static Icon Buff(int id) => new(id > 0 && id < BuffLoader.BuffCount &&
        id < TextureAssets.Buff.Length ? TextureAssets.Buff[id] : null);

    internal static bool TryResolve(BuffGroup group, out Icon icon)
    {
        icon = default;
        if (group.Children.Length == 0) return false;
        if (group.Key.Kind == GroupKind.Custom)
        {
            icon = Buff(group.CustomIcon);
            if (icon.Valid) return true;
            if (customGems.TryGetValue(GroupIconPolicy.CustomGemIndex(group.Key.Type), out icon) && icon.Valid)
                return true;
            icon = new(unknown);
            if (icon.Valid) return true;
            // Last-resort safety only if Bestiary Unknown is unavailable.
            icon = Buff(BuffID.Confused);
            return icon.Valid;
        }
        if (group.Key.Kind == GroupKind.Mod && ModLoader.TryGetMod(group.Key.Owner, out var source))
        {
            icon = new(source.SmallModIcon);
            if (icon.Valid) return true;
            if (source.ModIcon != null && !ReferenceEquals(source.ModIcon, Mod.PlaceholderModIcon))
            {
                icon = new(source.ModIcon);
                if (icon.Valid) return true;
            }
        }
        if (group.Key.Kind == GroupKind.Terraria && forest?.Value is Texture2D atlas &&
            !atlas.IsDisposed && atlas.Width >= 16 && atlas.Height >= 5 &&
            atlas.Width % 16 == 0 && atlas.Height % 5 == 0)
        {
            icon = new(forest, new Rectangle(0, 0, atlas.Width / 16, atlas.Height / 5));
            if (icon.Valid) return true;
        }
        if (semantic.TryGetValue(GroupIconPolicy.Semantic(group.Key.Kind,
            ModContent.GetInstance<BuffHudConfig>().UseGemGroupIcons), out icon) && icon.Valid)
            return true;
        if (presets.TryGetValue(group.Key.Kind, out var preset))
        {
            icon = new(preset);
            if (icon.Valid) return true;
        }
        // Missing native preset/owner asset: keep a genuine registered member.
        foreach (var entry in group.Children)
        {
            icon = Buff(entry.Type);
            if (icon.Valid) return true;
        }
        return false;
    }
}

internal sealed class GroupIconElement : UIElement
{
    private readonly GroupIcons.Icon icon;
    private readonly bool grouped;

    internal GroupIconElement(GroupIcons.Icon icon, bool grouped)
    {
        this.icon = icon;
        this.grouped = grouped;
        IgnoresMouseInteraction = true;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var config = ModContent.GetInstance<BuffHudConfig>();
        float opacity = Math.Clamp(grouped ? config.GroupOpacity : config.IndividualOpacity, 10, 100) / 100f;
        GroupIcons.Draw(spriteBatch, icon, GetDimensions().ToRectangle(), opacity, grouped);
    }
}
