# Phase III-B.2a — native pixel renderer staging

Target v4.0.1; functional preflight baseline f308f62; archive 01c2ab8. This is an additive test surface, not production native HUD replacement.

- [ ] Clean HEAD, canonical standard, checker; planners 12/12, 94/94, 14/14.
- [ ] Build + Reload and bilingual HJSON integrity.
- [ ] /sbmhud render opens and toggles independently of old preview; original native bar remains unchanged.
- [ ] 32px icons, 38/50 spacing, gold border, count and custom icon; scroll reaches all groups.
- [ ] Red/orange single and dual badges, red above orange with 2px gap; individual badges and count color correct.
- [ ] Group opacity 10/80/100%, warning badges remain legible; LMC can edit supported appearance fields.
- [ ] Group hover renders bounded native-icon roster, rich title, rule headings and gold ownership footer; long roster reports shown/total.
- [ ] Summon group shows actual occupied/current slots; no inferred per-summon maximum.
- [ ] Usage hints default on and can be hidden; bilingual text correct.
- [ ] Master off closes both previews; unsupported UI contexts, gamepad, world unload and normal native hover/right-click retain original behavior; staging surface cannot cancel a buff.

Production replacement, expanded child interactions and full banner-style tooltip layout remain future gates.

## r2

684fbe6 maintainer 9/10; final lifecycle item interrupted by crash, no fatal exception in supplied client log. Retest master toggles, open/close, world unload/rejoin with both previews, native right-click and no mutation. Verify outer/inner badge switches, 10/75/100 opacity and 12/90/100 badge alpha, top-left count and summon slot ratio, ordinary cross-owner override, merged/split companion modes and custom/exclusion/native order regression. Existing saved values retained. Grouping planner now 108 expected checks. No production native suppression.

## r3 targeted acceptance

400c650 maintainer 13/16; lifecycle and native input accepted. Two HJSON quote-only diffs require canonical correction; split and ordering function but requested refinement. Recheck 12/12, 116/116, 14/14, build and exact bilingual serializer integrity, general/grouping/appearance field order in native/LMC, master and nested companion split incl saved flags, optional counter color on/off for both counters, semantic bands and native order, mixed custom/debuff last, previously accepted lifecycle/opacity/rules. No original HUD replacement.

## r4
Maintainer accepted r3 13/13. Retest removed inclusion fields and legacy config reload, master/split/exclusion semantics, mixed/dedicated/individual warning order, native order, 118 grouping cases, 14 shadow cases, 12 minion cases, exact HJSON and lifecycle. No new production HUD claims.

### III-B.2a accepted — b01b77c
Maintainer confirmed final 8/8, planners 12/12, 118/118, 14/14, exact bilingual HJSON, old config load, companion master/splits, warning ordering and lifecycle/native interaction. Freeze functional baseline. Shared standard synchronized to 2c0cc7ff7f37e8f5865bdbbe804b5460c3aaa503. III-B.2b remains a separate native integration gate; no native replacement accepted yet.
