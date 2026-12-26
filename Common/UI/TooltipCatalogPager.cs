using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;
using Terraria.UI.Chat;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;

namespace AnakinsQoL.Internal;

// Hover-only keyboard paging, with no configuration writes or input detours.
internal sealed class TooltipCatalogPager
{
    private readonly TooltipCatalogPage page;
    private bool activeLast, upLast, downLast;
    private readonly string[] entries;
    private string[] display;
    private string lastPage, rendered;
    private int lastWidth;
    private string lastCulture;
    internal string Text
    {
        get
        {
            if (lastPage != page.Text)
            {
                lastPage = page.Text;
                rendered = page.Render(display);
            }
            return rendered ?? page.Text;
        }
    }

    internal TooltipCatalogPager(string[] entries)
    {
        page = new TooltipCatalogPage(entries);
        this.entries = (string[])entries.Clone();
    }

    // Read local tML publication metadata only; no Steam request or arbitrary
    // third-party callback. Ambiguous/unavailable identities use the catalog.
    private static ulong PublishId(Mod mod)
    {
        try
        {
            const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic;
            var file = typeof(Mod).GetProperty("File", flags | BindingFlags.Instance)?.GetValue(mod);
            var method = typeof(Terraria.Social.Steam.WorkshopHelper).GetMethod("GetPublishIdLocal", flags | BindingFlags.Static);
            if (file == null || method == null) return 0;
            object[] args = { file, 0UL };
            return method.Invoke(null, args) is true && args[1] is ulong id ? id : 0;
        }
        catch (Exception) { return 0; }
    }

    private static string KnownAlias(ulong id) => id switch
    {
        2797518634UL => "ImproveGame", 3036601662UL => "ZenithArmor", 3119712528UL => "HighFPSSupport",
        3849511589UL => "MovementSpeedLimiter", 3850014669UL => "ProjectileEffectOpacity",
        3850561384UL => "LiveModConfig", 3854015368UL => "EquipmentVanitySwitch",
        3860534726UL => "ProjectZenith", 3863511478UL => "StarsAboveCNUltra", _ => ""
    };

    internal static string[] FormatEntries(string[] entries, int width)
    {
        var result = (string[])entries.Clone();
        var local = new Dictionary<ulong, Mod>();
        var ambiguous = new HashSet<ulong>();
        var ids = new Dictionary<string, ulong>(StringComparer.Ordinal);
        foreach (Mod mod in ModLoader.Mods)
        {
            ulong id = SummonBuffManager.Common.Hud.ReviewedHudCopies.Resolve(PublishId(mod),
                mod.Name, mod.Version.ToString(), mod.Code?.ManifestModule.ModuleVersionId ?? Guid.Empty);
            ids[mod.Name] = id;
            if (id == 0) continue;
            if (!local.TryAdd(id, mod)) ambiguous.Add(id);
        }
        var font = FontAssets.MouseText.Value;
        for (int i = 0; i < result.Length; i++)
        {
            if (!TooltipCatalogPage.TryIdentity(entries[i], out ulong id, out _) || ambiguous.Contains(id)) continue;
            if (!local.TryGetValue(id, out var mod))
            {
                string alias = KnownAlias(id);
                if (alias.Length == 0 || !ids.TryGetValue(alias, out ulong installed) || installed != 0 ||
                    !ModLoader.TryGetMod(alias, out mod)) continue;
            }
            string candidate = TooltipCatalogPage.Decorate(entries[i], mod.DisplayName);
            // Preserve the existing width/line budget: indivisible color tags
            // wider than the available line fall back to the original plain row.
            bool fits = true;
            foreach (System.Text.RegularExpressions.Match tag in ChatManager.Regexes.Format.Matches(candidate))
                if (ChatManager.GetStringSize(font, tag.Value, Vector2.One).X > width)
                {
                    fits = false;
                    break;
                }
            if (fits) result[i] = candidate;
        }
        return result;
    }

    internal void Update(bool hovered)
    {
        if (!hovered || !Main.hasFocus || Main.drawingPlayerChat || PlayerInput.WritingText)
        {
            activeLast = false;
            return;
        }
        float scale = Math.Max(0.1f, Main.UIScale);
        float lineHeight = Math.Max(20f, FontAssets.MouseText.Value.MeasureString("Ag").Y + 4f);
        int lines = Math.Clamp((int)((Main.screenHeight / scale - 100) / lineHeight), 2, 24);
        int capacity = Math.Clamp((lines - 14) / 2, 1, TooltipCatalogPage.DefaultPageSize);
        if (Main.screenWidth / scale < 480f) capacity = 1;
        page.Resize(capacity);
        int width = Math.Clamp((int)(Main.screenWidth / scale) - 100, 100, 480);
        string culture = Terraria.Localization.Language.ActiveCulture.Name;
        if (display == null || lastWidth != width || lastCulture != culture)
        {
            display = FormatEntries(entries, width);
            lastWidth = width;
            lastCulture = culture;
            lastPage = null;
        }
        var keys = Keyboard.GetState();
        bool up = keys.IsKeyDown(Keys.PageUp), down = keys.IsKeyDown(Keys.PageDown);
        if (activeLast)
        {
            if (up && !upLast && !down) page.Move(-1);
            if (down && !downLast && !up) page.Move(1);
        }
        activeLast = true;
        upLast = up;
        downLast = down;
    }
}
