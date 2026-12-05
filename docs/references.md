# Source investigation / 参考来源

Reference only; new code is independently authored. No third-party source or game artwork is bundled. Exact target Stable build must be verified locally before enabling strict mode. Inspected branch snapshot (not a claim that the user's installed binary is identical): tModLoader 1.4.4 `954010955f813652afc12c95388b2fe952bd5cc3`.

- [Mod.Hooks.cs](https://github.com/tModLoader/tModLoader/blob/954010955f813652afc12c95388b2fe952bd5cc3/patches/tModLoader/Terraria/ModLoader/Mod.Hooks.cs): ExtraPlayerBuffSlots runs after Load and before PostSetupContent.
- [BuffLoader.cs](https://github.com/tModLoader/tModLoader/blob/954010955f813652afc12c95388b2fe952bd5cc3/patches/tModLoader/Terraria/ModLoader/BuffLoader.cs): private/internal aggregate uses max; ResizeArrays selection.
- [Player.cs.patch](https://github.com/tModLoader/tModLoader/blob/954010955f813652afc12c95388b2fe952bd5cc3/patches/tModLoader/Terraria/Player.cs.patch): base 44, constructor allocates native arrays, minion replacement epsilon and protected types.
- [ModContent.cs](https://github.com/tModLoader/tModLoader/blob/954010955f813652afc12c95388b2fe952bd5cc3/patches/tModLoader/Terraria/ModLoader/ModContent.cs): loading, resize ordering and unload.
- [ModNet.cs](https://github.com/tModLoader/tModLoader/blob/954010955f813652afc12c95388b2fe952bd5cc3/patches/tModLoader/Terraria/ModLoader/ModNet.cs): config-triggered reload and capacity mismatch disconnect.
- [PlayerIO.cs](https://github.com/tModLoader/tModLoader/blob/954010955f813652afc12c95388b2fe952bd5cc3/patches/tModLoader/Terraria/ModLoader/IO/PlayerIO.cs): saved buffs use native slot capacity; decreasing capacity can truncate loaded effects.
- [Main.cs.patch](https://github.com/tModLoader/tModLoader/blob/954010955f813652afc12c95388b2fe952bd5cc3/patches/tModLoader/Terraria/Main.cs.patch): DrawBuffIcon native input and buff hooks.
- [Lan's Unlimited Buff Slots](https://github.com/Lanboost/TModLoader_LansUnlimitedBuffSlots/blob/5d2cc5c92018f79df80c00ca89294939ba896ed9/LansUnlimitedBuffSlots.cs): native extra request plus per-update pruning. Reference behavior only; BSM does not copy deletion implementation.
- [FIFO Minions](https://github.com/tieeeeen1994/tModLoader-FIFO-Minions/tree/2d6b4fc285f36a79be8826b8d08302e0c4a0e304): spawn tracking, FreeUpPetsAndMinions staff hook; not proof of capacity-drop handling.
- [Enhanced Buff Display](https://steamcommunity.com/sharedfiles/filedetails/?id=2863092349) and [BetterGameUI](https://github.com/UnknownDevices/BetterGameUI): HUD precedent and research targets; source-level implementation still needs review before 3.x.
- [Regeneration Potion](https://terraria.wiki.gg/wiki/Regeneration_Potion): native item ID 289 for semantic section icon.
- [Quality of Terraria / ImproveGame](https://github.com/487666123/ImproveGame/blob/1.4.4/ImproveGame.cs): confirmed native ExtraPlayerBuffSlots request from config; requested extra slots are not necessarily total slots.
- [No Buff Clutter](https://steamcommunity.com/sharedfiles/filedetails/?id=2859639393): further HUD and capacity-conflict research target, not a source-level reviewed implementation.

- [ModSystem.cs](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/ModSystem.cs) and [Main.cs.patch](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/Main.cs.patch): PreUpdateProjectiles follows player updates. Native 1.4.4.9 update control flow was cross-checked against a decompiled source reference; no decompiled code is bundled. The exact installed binary still requires runtime validation.
- [ProjectileID.Sets](https://docs.tmodloader.net/docs/stable/class_projectile_i_d_1_1_sets.html): MinionSacrificable, MinionCannotBeFreed, NeedsUUID, StormTiger, LightPet and MinionShot flags. [ProjectileID](https://docs.tmodloader.net/docs/stable/class_projectile_i_d.html): named native special types.
- [EntityDefinition.cs](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/ModLoader/Config/EntityDefinition.cs): stable ProjectileDefinition identities.
