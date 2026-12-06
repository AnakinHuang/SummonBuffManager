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
    private static Asset<Texture2D> forest, unknown;

    private static int PresetItem(GroupKind kind) => kind switch
    {
        GroupKind.Equipment => ItemID.LargeDiamond,
        GroupKind.Armor => ItemID.LargeSapphire,
        GroupKind.Accessory => ItemID.LargeTopaz,
        GroupKind.Companions => ItemID.MechdusaSummon,
        // Pets and Pet are mutually exclusive presentations.
        GroupKind.Pets or GroupKind.Pet => ItemID.LargeEmerald,
        GroupKind.LightPet => ItemID.LargeAmber,
        GroupKind.Mount => ItemID.LargeAmethyst,
        GroupKind.Debuff => ItemID.LargeRuby,
        GroupKind.Ordinary => ItemID.CrystalBall,
        GroupKind.Summon => ItemID.SummoningPotion,
        GroupKind.Placeable => ItemID.BewitchingTable,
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
        // Wiki artwork names are not necessarily runtime paths. Probe once
        // for the generic Buff icon, otherwise use the native locked-entry icon.
        unknown = Native("Buff_Icon", warn) ?? Native("UI/Buff_Icon", warn) ??
            Native("UI/Bestiary/Icon_Locked", warn);
    }

    internal static void Clear()
    {
        presets.Clear();
        forest = null;
        unknown = null;
    }

    internal readonly record struct Icon(Asset<Texture2D> Asset, Rectangle? Source = null)
    {
        internal bool Valid
        {
            get
            {
                var texture = Asset?.Value;
                if (texture == null || texture.IsDisposed || texture.Width <= 0 || texture.Height <= 0)
                    return false;
                if (Source is not Rectangle source) return true;
                return source.Width > 0 && source.Height > 0 && source.X >= 0 && source.Y >= 0 &&
                    source.Right <= texture.Width && source.Bottom <= texture.Height;
            }
        }

        internal bool Draw(SpriteBatch batch, Rectangle bounds, Color color)
        {
            if (!Valid) return false;
            var texture = Asset.Value;
            if (Source is not Rectangle source)
                return RoundedIcon.DrawFit(batch, texture, bounds, color);
            if (bounds.Width <= 0 || bounds.Height <= 0) return false;
            float fit = Math.Min((float)bounds.Width / source.Width, (float)bounds.Height / source.Height);
            var position = new Vector2(bounds.X + (bounds.Width - source.Width * fit) / 2f,
                bounds.Y + (bounds.Height - source.Height * fit) / 2f);
            return RoundedIcon.TryDrawNative(batch, texture, source, position, color, 0f,
                Vector2.Zero, fit, SpriteEffects.None, 0f);
        }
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
            icon = new(unknown);
            if (icon.Valid) return true;
            // Last-resort safety only if the native generic UI asset is missing.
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

    internal GroupIconElement(GroupIcons.Icon icon)
    {
        this.icon = icon;
        IgnoresMouseInteraction = true;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch) =>
        icon.Draw(spriteBatch, GetDimensions().ToRectangle(), Color.White);
}
