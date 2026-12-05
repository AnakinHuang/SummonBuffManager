# Phase III-A — grouping preview acceptance

Phase I 20/20 and Phase II 27/27 are maintainer-reported historical acceptance.
This candidate is an additive preview, not the final compact HUD.

- [ ] Static checker and shared hash pass; final checker continues to block.
- [ ] Pure C# grouping tests 34/34, minion planner 12/12.
- [ ] Build + Reload in both languages; review native HJSON diff.
- [ ] Client-side preview config defaults and stable BuffDefinition pickers.
- [ ] /sbmhud opens and closes; X closes, no native HUD suppression.
- [ ] Ordinary owner groups, individual disabled functional categories, exclusion precedence.
- [ ] Debuffs, native MonsterBanner remains individual, native order and semantic order.
- [ ] Hover, pin/unpin, scroll, active membership and timer changes; base localized child descriptions.
- [ ] Preview hides during chat, focused text editing, gamepad and native menus, without taking input outside its panel.
- [ ] Ordinary HUD and inventory/equipment page remain native; native cancel continues.
- [ ] Dedicated server loads, world switch clears preview, no new modpack errors.
- [ ] /sbmhud audit writes DrawBuffIcon signature/IL hash and layers to client.log.
- [ ] /sbmhud probe samples both native layouts; /sbmhud stop or automatic timeout disposes the observation hook. Native rendering and cancellation remain unchanged.

Next: verify the installed native draw call contexts, compact layout, exact group
icons, native hover/cancel behavior and controller fallback before the final HUD.

### Classification diagnostic delta

- [ ] Native and Calamity mount registry, source-backed summon recognition, ordinary no-save effects.
- [ ] Manual positive display override, category conflict and exclusion behavior; native cancel unchanged.
- [ ] DebugMode defaults off, preview-open snapshot only when enabled, explicit /sbmhud dump even when disabled; no repeated logs while idle.
- [ ] Capture Stars Above, Calamity and ImproveGame actual native identities and flags; test with ImproveGame hide-infinite-buffs both on and off.

- [ ] ImproveGame activation getter available or safely reports unknown; debug output identifies any provider-only effects without inserting them into the preview.

- [ ] Calamity reviewed equipment/combat display exceptions group correctly without changing native debuff/cancel behavior; BossEffects and genuine harmful effects retain native classification.

- [ ] NativeClass and owner in /sbmhud dump agree with DragonLens Buff/Debuff and Mod filters; any display-category difference has a reason.
- [ ] /sbmhud catalog CalamityMod, ImproveGame, StarsAbove (or actual registered internal name) and Terraria returns native totals and a maximum of 100 definitions per page; invalid owner/page is handled without adding effects.
