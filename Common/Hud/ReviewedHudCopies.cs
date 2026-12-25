using System;

namespace SummonBuffManager.Common.Hud;

// A local copy can lack workshop.json. Match the exact module examined
// for this release. This only resolves an ID. The HUD catalog and the
// caller's mode still decide whether the extension can participate.
internal static class ReviewedHudCopies
{
    internal static ulong Resolve(ulong published, string name, string version, Guid module)
    {
        if (published != 0) return published;
        return (name, version, module.ToString("D")) switch
        {
            ("AdvancedWorldGen", "3.1.7.10", "8ae1a443-504c-44b4-8ed1-26384c0a8361") => 2562968836UL,
            ("StarsAbove", "2.2.0.1", "1b51d912-8b7b-4953-babd-6bee9240099c") => 2563862309UL,
            ("CheatExtensions", "0.1.7.6", "9cf41fe3-77b2-43b4-9dd5-197142af282f") => 2564381975UL,
            ("Fargowiltas", "3.4.0.4", "b82e5ef0-16f1-4f79-a438-3427b3c678cc") => 2570931073UL,
            ("FargowiltasMusic", "0.1.8", "913d0daf-b111-4665-9f95-952ddc8be4d5") => 2782337219UL,
            ("FargoSeeds", "1.0.2", "26c89317-e0cc-4eee-99d5-73bb22ddc17f") => 2802867430UL,
            ("FargowiltasSouls", "2.0.0.9", "83211c96-6118-402b-82c3-554a0aaea9ed") => 2815540735UL,
            ("CalamityMod", "2.2.4", "7614607c-68d0-4303-b15c-f81f41595072") => 2824688072UL,
            ("CalamityModMusic", "2.1", "95c0f8fb-0854-4633-92cd-306d392a3c01") => 2824688266UL,
            ("CalamityCN", "4.0.3.8", "374edefb-6927-4eac-9fd8-62a0af3dc902") => 2825151264UL,
            ("CatalystMod", "1.1.8", "70aa8ca8-f99b-4523-b1da-9dfa750d00b5") => 2838015851UL,
            ("FargoChinese", "336.9961.2", "22dc20c3-0057-4d23-a081-feaf86dd5fe8") => 2847120725UL,
            ("FasterUI", "1.0.1", "86a35064-aab3-490f-aee4-f4184497ad59") => 2890863160UL,
            ("ThoriumMod", "1.7.3.0", "b0517a20-b0d8-44ed-9b3f-201a0acccf3a") => 2909886416UL,
            ("ConciseModList", "1.4.3.3", "3345b458-8f44-48f7-8eee-0eb3912970b4") => 3001692619UL,
            ("BInfoAcc", "1.2.2.17", "6308f43f-7482-4dda-bbd8-534f6f5e8268") => 3026604494UL,
            ("FargowiltasCrossmod", "1.3", "c5a125de-7be7-4269-b099-6bece24f1e3a") => 3044249615UL,
            ("TepigCore", "1.0.2", "9da94cac-3d07-4bfb-b5f1-d8d084a6169b") => 3175563903UL,
            ("Terratweaks", "1.6.6.5", "6e9e8cac-839d-4249-8d97-a179df5a15e6") => 3175569149UL,
            ("Luminance", "1.0.14", "bc59d7c8-7225-4673-8112-a2654cdc9f3f") => 3222493606UL,
            ("ModFolder", "0.7.3.2", "927ac661-cbe5-4ad6-9584-f1be304f0f06") => 3299699015UL,
            ("fgpt", "0.99", "17455aac-1a53-4d96-aa4a-586177df6cd0") => 3349758108UL,
            ("AutoReforge", "1.0.9", "0b00617b-e6fb-44a1-b02c-fb78a85f5301") => 3443694510UL,
            ("WeaponOutLite", "2.0.2", "b32f6ac0-5eff-4955-bac1-9e9e52c34811") => 3455924006UL,
            ("Daybreak", "2.4.1", "bb5aaef1-e0dd-4d8e-bd26-7370d1bace50") => 3478363753UL,
            ("WeaponOutLiteCN", "1.2.1.1", "b1db4e5a-99de-463a-b741-0dae8f79f969") => 3488801006UL,
            ("CharCreationPreset", "0.1.1.2", "a3a554b8-a88e-42fe-8299-17b2a5e50f27") => 3493069544UL,
            ("AccBag", "1.161", "d3ade7b6-bb10-4fa2-ad86-3bd107c3989a") => 3631557282UL,
            ("MagicStorageModListTweaks", "1.0.1", "c4c98d90-ed1f-4701-9738-589daa9816b2") => 3732711988UL,
            ("SettingsOverhaul", "1.1.0", "eaa6fd55-d622-4768-aa96-aa437b2d1cc6") => 3751487992UL,
            ("MagicStorageEnhanced", "1.0.0", "e958a69f-5496-4f70-b0fd-d0646fdf3a5a") => 3767720306UL,
            ("tOptimization", "0.41.1", "c47fbe28-f3de-439d-be0b-1253b925bd90") => 3785078221UL,
            ("TerraPlayerBot", "1.0.11", "57046482-f1b2-437c-875d-3c9e9a42ef30") => 3817076614UL,
            ("BossFocus", "1.1.2", "45f308cc-672a-4637-aa23-4f294baf0a60") => 3858586480UL,
            _ => 0UL
        };
    }
}
