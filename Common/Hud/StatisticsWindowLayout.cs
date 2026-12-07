using System;
using System.IO;
using Newtonsoft.Json;
using Terraria;
using Terraria.ModLoader;

namespace SummonBuffManager.Common.Hud;

// Local UI preferences, never part of ModConfig or multiplayer packets.
internal sealed class StatisticsWindowLayout
{
    public float X = -1;
    public float Y = -1;
    public int Opacity = 75;
    public bool Locked;
    private bool saveWarned;

    private static string FilePath => Path.Combine(Main.SavePath, "SummonBuffManager", "statistics-layout.json");

    internal static StatisticsWindowLayout Load(Mod owner)
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var layout = JsonConvert.DeserializeObject<StatisticsWindowLayout>(File.ReadAllText(FilePath));
                if (layout != null)
                {
                    layout.X = StatisticsWindowPolicy.StoredPosition(layout.X);
                    layout.Y = StatisticsWindowPolicy.StoredPosition(layout.Y);
                    layout.Opacity = StatisticsWindowPolicy.Opacity(layout.Opacity);
                    return layout;
                }
            }
        }
        catch (Exception ex)
        {
            owner.Logger.Warn($"[SBM] Statistics layout read failed: {ex.GetType().Name}");
        }
        return new();
    }

    internal void Save(Mod owner)
    {
        string temp = FilePath + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            if (File.Exists(FilePath) && File.ReadAllText(FilePath) == json)
                return;
            File.WriteAllText(temp, json);
            File.Move(temp, FilePath, true);
        }
        catch (Exception ex)
        {
            if (!saveWarned) owner.Logger.Warn($"[SBM] Statistics layout save failed: {ex.GetType().Name}");
            saveWarned = true;
            try { if (File.Exists(temp)) File.Delete(temp); } catch { }
        }
    }
}
