# Phase III-A — grouping preview acceptance

Phase I 20/20 and Phase II 27/27 are maintainer-reported historical acceptance.
This candidate is an additive preview, not the final compact HUD.

- [ ] Static checker and shared hash pass; final checker continues to block.
- [ ] Pure C# grouping tests 41/41, minion planner 12/12.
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

- [ ] Native positive hidden-time fallback; raw native debuff exceptions remain display-only, true debuffs unchanged.
- [ ] Kifrosse and associated buffs, Hope's Brilliance, starfarer identity; armor/accessory split and merge; cross-owner station group, native banner independent.
- [ ] Native dynamic child tooltip with owner and bounded rich wrapping, bilingual HJSON normalized to committed blobs.
- [ ] Empty ImproveGame catalog succeeds; provider-only effects remain diagnostics only. Both probe samples and disposal must be separately verified.

### 2ce222b maintainer evidence and native-first delta

Historical 20/24 supported (19 maintainer checks plus independently verified ImproveGame). The single snapshot has SplitEquipment=False and Placeables=False; merged equipment is demonstrated, split still requires runtime evidence. Both probes end regular=True equipment=False; no inventoryPage sample. Do not mark the second layout or visual tooltip passed from log alone.

- [ ] Run 45/45 pure C# planner, 12/12 minion planner, static checker, Build + Reload and exact bilingual HJSON verification.
- [ ] Known starfarer/informational buffs use ordinary owner grouping; manual exclusion keeps them individual. Existing Kifrosse and other verified categories remain normal.
- [ ] Manual ArmorBuffs override for any known native-debuff gear effect works (e.g. ZenithBuff); raw native class remains unchanged. Test split, merge, and equipment disabled; do not add the same identity to conflicting lists.
- [ ] Station grouping defaults off, then merges across owners only when enabled. Complete DragonLens comparison, rich tooltip and both probe samples; no new runtime errors.

### aae309e and typed-equipment delta

- Historical 11/13 maintainer result; native Catalog and DragonLens comparison supported by source/observed Zenith, full probe remains open.
- [ ] 61/61 planner, 12/12 minion planner, all four checker/standard checks, SBM Build + Reload and reviewed bilingual HJSON.
- [ ] Generic equipment rules resolve known armor/accessory in both merge and split; unresolved rules never form a third group; explicit matching subtype supersedes generic, opposite known subtype and conflicts do not enter equipment; inactive invalid rule gets localized notice on returning to gameplay, active one shows warning. Native picker remains unfiltered; saved invalid definitions are retained.
- [ ] Zenith explicit Armor remains valid; ordinary owner, summon, placeable and native debuff classification unchanged.
- [ ] Banner stays individual; preview directs to original tooltip; native hover lists actual active monsters, not just title. Full native banner detail remains a Phase III-B gate.
- [ ] Native audit/probe captures regular and equipment layouts or documents unsupported context; bounded counters, original detour disposal and native input. No regression in near-100-mod environment.

### Custom group and rule feedback validation

- [ ] 81/81 grouping planner, 12/12 minion planner, all four checker / standard checks and bilingual Build + Reload.
- [ ] Rejected generic and conflicting rules restore automatic display, red badge on group and member, localized first-line red heading and body; resolved armor/accessory uses orange badge and heading.
- [ ] Custom name and icon, mixed buff/debuff/banner, exclusion and master-switch priority, no duplication, no empty groups, no changed native behavior. Native banner full detail remains final HUD gate.

### Temporary refinement gate

- [ ] 94/94 planner, 12/12 minion planner, four static checkers, Build + Reload, bilingual native HJSON serialization.
- [ ] Custom off by default, Confused default/fallback, localized default name, all active registered identities including excluded/typed members when enabled, dump identifies unresolved or inactive entries.
- [ ] All manual category rules receive correct red/orange feedback, automatic fallback on conflict, simultaneous group badges and tooltip headings, no regression in native UI.

### Phase III-A frozen acceptance — 7943073

Maintainer-reported Final Tooltip Validation: 7/7 PASS; explicit approval to freeze Phase III-A and begin Phase III-B.

- [x] SBM HEAD, clean tree, canonical standard and checker.
- [x] Minion planner 12/12 and grouping planner 94/94.
- [x] SBM Build + Reload and HJSON integrity.
- [x] Mod group hover title preserves native rich text.
- [x] Gold ownership label and native mod name color.
- [x] HUD list and red/orange badge regression.
- [x] Bilingual wrapping, long text truncation and ownership footer.

Previous 9/10 Tooltip Refinement and 7/9 reachability are historical results; the final acceptance closes the remaining wrapping and SolarShield identity checks through the subsequent observed tests. This freezes the additive grouping preview, not native HUD replacement or public release. No retroactive checking of unrelated historical items.
