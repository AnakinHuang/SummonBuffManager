namespace SummonBuffManager.Common.Hud;

// Only for local packages that have no Workshop ID. Use the registered,
// case-sensitive internal name. Never infer an owner from a display name.
internal static class ReviewedHudCopies
{
    internal static ulong Resolve(ulong published, string name)
    {
        if (published != 0) return published;
        return name switch
        {
            "AdvancedWorldGen" => 2562968836UL,
            "StarsAbove" => 2563862309UL,
            "CheatExtensions" => 2564381975UL,
            "Fargowiltas" => 2570931073UL,
            "FargowiltasMusic" => 2782337219UL,
            "FargoSeeds" => 2802867430UL,
            "FargowiltasSouls" => 2815540735UL,
            "CalamityMod" => 2824688072UL,
            "CalamityModMusic" => 2824688266UL,
            "CalamityCN" => 2825151264UL,
            "CatalystMod" => 2838015851UL,
            "FargoChinese" => 2847120725UL,
            "FasterUI" => 2890863160UL,
            "ThoriumMod" => 2909886416UL,
            "ConciseModList" => 3001692619UL,
            "BInfoAcc" => 3026604494UL,
            "FargowiltasCrossmod" => 3044249615UL,
            "TepigCore" => 3175563903UL,
            "Terratweaks" => 3175569149UL,
            "Luminance" => 3222493606UL,
            "ModFolder" => 3299699015UL,
            "fgpt" => 3349758108UL,
            "AutoReforge" => 3443694510UL,
            "WeaponOutLite" => 3455924006UL,
            "Daybreak" => 3478363753UL,
            "WeaponOutLiteCN" => 3488801006UL,
            "CharCreationPreset" => 3493069544UL,
            "AccBag" => 3631557282UL,
            "MagicStorageModListTweaks" => 3732711988UL,
            "SettingsOverhaul" => 3751487992UL,
            "MagicStorageEnhanced" => 3767720306UL,
            "tOptimization" => 3785078221UL,
            "TerraPlayerBot" => 3817076614UL,
            "BossFocus" => 3858586480UL,
            _ => 0UL
        };
    }
}
