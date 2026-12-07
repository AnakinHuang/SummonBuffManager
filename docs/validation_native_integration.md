# III-B.2b-1 native frame integration
Functional baseline b01b77c, accepted 8/8. Shared standard 2c0cc7ff7f37e8f5865bdbbe804b5460c3aaa503.

- [ ] Four clean branches, shared standard, static checkers.
- [ ] SBM planners 12/12, 118/118, 14/14 and Build + Reload, exact bilingual HJSON.
- [ ] /sbmhud frame with ordinary HUD, QoT hide OFF: started, per-slot final parameters, summary and stopped.
- [ ] QoT hide ON: empty hitbox/adjusted/other rejection recorded where applicable; no replacement.
- [ ] Master off: master-disabled; normal HUD remains.
- [ ] Inventory/gamepad/chat remain native; timeout or explicit stop releases both hooks.
- [ ] Probe mutual exclusion, world transition, native hover/cancel and banner details unchanged.

No suppression, compact native replacement or new input is accepted in this candidate. Candidate-only is not proof of visibility. Use FRAME logs to design the next transactional integration gate.

## III-B.2b-1 accepted
Maintainer 11/11, 51e3c95. Nine FRAME and four PROBE starts/stops, four full samples, four mutually exclusive transitions, 44.999s timeout. Native input/world regression accepted by maintainer.

## III-B.2b-2a
- [ ] Static checks and planners 12/12, 118/118, 14/14 plus 12 visibility cases.
- [ ] Build and exact bilingual HJSON (unchanged).
- [ ] Frame logs record preCount=1 and allowed for each sampled slot; QoT on/off visibility summaries.
- [ ] Master-disabled, explicit stop, timeout, world unload and native interaction preserved.
- [ ] No native replacement, all logs replacement=false. False/empty is a candidate, not proof of no custom draw.

## III-B.2b-2b compact transaction candidate
- [ ] Static checks, pure planners 12/118/14/12 plus compact command policy 12; exact bilingual HJSON; build.
- [ ] /sbmhud compact on audited native build; true replacement and fewer actual icons in a supported profile, no second native invocation.
- [ ] QoT OFF/ON, if compatibility gate admits profile: counts and hidden candidate behavior; otherwise exact blocker and native fallback, test reduced profile.
- [ ] Hover/click native fallback, individual timer/alpha, master off, unsupported contexts unchanged.
- [ ] Manual stop, 45s timeout, mutual exclusion, world unload while compact active and while Frame Probe armed; no stale hook or window.
- [ ] No new native input dispatch, no per-frame logs, full COMPACT records; compare original HUD before/after.

This candidate actually submits compact rendering only when all checks pass; it is deliberately not a general-purpose production replacement. Native fallback defers only audited native draw calls, not arbitrary third-party GPU operations. Unknown draw hooks block or are outside the candidate's compatibility contract. Full integration and hover/interaction require additional acceptance.

Compact startup also checks existing managed/IL hooks on four entry points. Expected rejection reason unreviewed-detour or unreviewed-il for unknown hooks. A full profile can be rejected even though previous probes passed; test reduced profile without removing mods from an existing character/world. Use a separate test player/world/profile.

## III-B.2b-2b-r2 focused regression
Four prior sessions 1004 compact / 764 fallback frames. Fix actual native hit branch rather than delay. Verify stable compact HUD while hovering visible and formerly occupied cells; same-frame group roster and individual dynamic tooltip; no QoT toggle or unintended Buff cancellation on either mouse button; clicks outside actual cells not consumed by SBM. True compatibility/membership/asset rejection restores native draw and stops trial; no mouse-triggered fallback. Test QoT OFF/ON, master switch, inventory, manual stop, timeout, all probe mutual exclusions, active compact and frame world unload, exact HJSON, 12/118/14/12/16 tests. Compact banner tooltip remains preview-limited until dedicated native detail gate; original native contexts unaffected. Logs add hoverFrames, blockedNativeHits, consumedLeft/Right. Evidence of no exception in filtered log is not full client-log proof.

## III-B.2b-2b-r3 persistent soak
Run compact manually for at least 5 minutes with QoT OFF and ON, combat, buff changes, chat, focus loss/regain, master off/on, inventory/equipment and return. Chat/focus do not independently disable regular compact drawing, and no compact click/hover while unfocused/chatting; Terraria may omit the entire native layer. No auto-expiry of compact. Empty/unreduced buff membership must not terminate. Regular frame/probe retain 45 s bounds. Verify stop, probe/frame switching, world unload, exact localization, no new exceptions; log schema r3 and stop reason. No expansion/cancellation in this candidate; use backed-up test worlds for next stage. Expected 12/118/14/12/24.

## III-B.2b final acceptance
7fb430a 16/16 per maintainer, 180/180, exact HJSON. r2/r3 8168 successful compact frames, 48 master-disabled fallback, no reported transaction errors; 1132 hover frames, 1146 blocked native hits. Zero click consumption counters; user confirms no incorrect clicks. Longer-than-five-minute and chat visual observations user-confirmed. World unload twice logged. No full-client-log/performance certification.

## III-B.2c-1 presentation validation
- [ ] Static checks, 12/118/14/12/24/8 planner cases, exact bilingual HJSON and Build + Reload.
- [ ] Compact and pixel preview group hover show a single panel, headings, title, roster and optional hints, bottom source footer; no duplicate floating text.
- [ ] GroupOpacity 10/75/100, border and roster linked, inner/outer badges/counters unchanged, readable text, both languages.
- [ ] SmallModIcon, genuine full-icon fallback, missing icon fallback; no image allocation or log spam. Wiki category/tree assets not accepted in this gate.
- [ ] Viewport/UI scale and extreme member counts, count shown/total, no overflow; text-only fallback in insufficient space.
- [ ] Native MonsterBanner in compact shows native monster icons/details, no stale banner tooltip on other targets or after stop; custom group remains unchanged native member. Ordinary independent dynamic ModifyBuffText, native timers preserved.
- [ ] QoT ON/OFF, master, old previews, inventory/native equipment, read-only click isolation, world unload all regressions.

## III-B.2c-1 r2
Prior ceb1ce0 14/14, 188/188 accepted. Validate rounded native panel at 10/75/100, all four warning combinations and success-only heading, no stacked problem lines, all group ordering stable then individuals, NativeOrder/master off preserved, normal title bracket and no redundant line, truncated notice retained, summon shared occupancy and per-child labels with ?/~ uncertainty, row bounds across scale, compact/preview/flag/other contexts unchanged. Expected 12/124/14/12/24/8/3 (197 total). No cancellation or comprehensive summon-specific max assertion. Reviewed simple native ratio denominator is theoretical shared capacity; growing native and uncertain mod proxies show ~N/?; unsupported types ?/?.

## III-B.2c-1-r3 combined gate
- [ ] Four repositories clean/HEAD/standard/checker and 12/141/14/14/24/8/3 (216 total); target build and both localization blobs.
- [ ] All r2 rounded panel, status, order, count, scale, banner, QoT, input and lifecycle items.
- [ ] Existing group 1 saved enabled/name/icon/members retained; new groups 2/3 default off/empty, localized B/G/Y defaults, blank reset, native colored text including red, unsupported tags literal.
- [ ] Enable three with distinct icons, names and active native members; group 1/2/3 priority on overlap, fallback when disabling winner, no duplicates, enabled conflict warning, exclusion/manual priority, custom semantic debuff red styling, no empty groups, NativeOrder/master off unchanged.
- [ ] QoT hide first/all members of any one custom group; remaining groups retain own identity/icon/name. Live config edits and both previews.
- [ ] Mixed warning two-color single heading, suppress success text; summon total only bottom footer (including text fallback), per-child ratios and outer counter unchanged.

## III-B.2c-1-r4 combined gate
- [ ] Previous r2/r3 checks plus 12/153/14/14/24/8/3 = 228 pure planner cases, four repository standard/checker, exact HJSON and target Build + Reload.
- [ ] All 8 outcome combinations in both languages; red-only child/parent stays red, unresolved-only red, red/amber single mixed heading only for both failures, genuine orange success only; independent success badge survives mixed states but success title/description suppressed. Check exclusion, conflicting manual categories, custom overlaps, hidden members, both previews and optional counter color.
- [ ] Three one-pixel black/gold/black outer group icon rings, at 10/75/100% and common UI scale, no change to 32px footprint, spacing/hitbox or independent native texture; rounded tooltip skin unchanged.
- [ ] Known vanilla counts and source-reviewed Calamity primary proxy values change with actual summons; no negative numeral; unknown mapping remains ?/?, proxy ~N/?, no false type-specific max. Compare actual owner/projectile count, not logical slots for composites. No errors/log spam or regression.

## III-B.2c-1 r5
- r2/r3 accepted; r4 8/10. Validate 242 tests and target build/localization; actual mixed heading red first and amber second in integrated preview and compact, success suppression retained. Test native text-only fallback separately. Summon count labels N*/? or exact native N/M, unknown ?/?, no minus prefix. Run /sbmhud dump with active summons, provide ROSTER lines and screenshot if visible output differs from label; check summon changes and zero/unknown mapping. Other passed r4 behavior unchanged.

## III-B.2c-1 r6 pre-freeze review gate
- [ ] Four repositories exact HEAD, clean, canonical standard, Checker and 12/12 shared Normalizer. SBM expected 261 pure cases (12/166/14/17/27/12/3/10); target build/reload, both exact r5 canonical HJSON blobs and repeated native serializer stability.
- [ ] Actual r5 reproduction: Custom 1 includes AbyssalDivingSuitBuff valid manual Accessory and PoleWarperBuff unresolved generic Equipment. Both problem reasons produce red Not Applied / amber Unresolved single heading, success description absent; accepted semantic classification retained, lower-priority placement marked not applied. Disable custom or remove higher-priority membership and confirm fresh outcome; exclusion, overlap, single failure, pure success and no-rule cases; do not infer dual failure from badge colors alone.
- [ ] Group identity caption uses white or native/custom rich color independent of warning; semantic debuff remains red. Legacy browser rows and optional count tints retain previous feedback. Compact roster, pixel roster, list text-only and narrow-viewport text-only use same heading paint; native fallback only if even text cannot fit. Explicit /sbmhud dump then hover each actual group (repeat per route within 45 sec), export TOOLTIP plus CLASSIFY/ROSTER/COMPACT lines. Compare segments, captionBase, path and visible members to screenshots/actual UI, not just text fixtures.
- [ ] Opening compact closes both legacy previews; opening a legacy preview stops compact; no double hover, no stuck input. Chat and other known text editors leave compact drawing read-only; world unload clears trace and hooks. QoT native visibility changes remove hidden status reasons; master switch, UI scale, original native independent banner and durations, border/opacity and prior r5 count labels unchanged.
- [ ] No new runtime exceptions, no persistent diagnostic spam; actual full runtime/performance and multiplayer regression remain later gates. No phase freeze or release until acceptance.

## III-B.2c-1 r7 targeted visual closure
r6 original 12/12 accepted by maintainer; rounded icon gate remains open. Revalidate four exact HEADs/clean/standard/checker/normalizer, SBM 261 cases and both shared geometry 12-case suites, Build + Reload SBM and LMC with canonical HJSON unchanged. Confirm SBM 32px compact group/individual and roster icons, 22px list icons, LMC 30px Mod list with 80px fallback, rounded black/gold/black rings at 10/75/100% opacity and both languages/scales. Preserve non-square aspect, source alpha, badge and hitbox, duration, full native banner tooltip, native fallback, scrolling and mod selection. Confirm r6 mixed title, owner name, inner/outer marks and QoT behavior unchanged. Native screens outside owned UI intentionally untouched; unusual native rotated/flipped transforms retain exact native draw. Verify no new exceptions or obvious frame regressions; performance profiling deferred to III-B.4. No release/freeze until user acceptance.

## III-B.2c-1 r8 final icon and count gate
r7 maintainer 10/10 (8915fe3), r6 12/12 accepted. Recheck four exact heads, clean, shared standard, Checker, Normalizer 12/12; SBM 273/273, LMC shared geometry 12/12; Build + Reload SBM and exact bilingual HJSON (custom icon help only). Test native forest tree, all equipment/companion split icons, ruby Debuff, ordinary/summon/placeable, genuine Mod icon and fallback, all three custom groups with None and explicitly saved icon including Confused, Compact and both previews. Confirm single-shadow main slot ratio and slightly larger fitted roster labels; bottom footer unchanged; long/fractional counts and UI scaling do not overlap; rounded rings, marks, rich titles, QoT/native interaction and lifecycle retain r7 behavior. No new cancellation, release or freeze until acceptance.

## III-B.2c-1 r9 final functional and visual gate

Maintainer confirmed r8 00eccf9 10/10 (r6 12/12, r7 10/10). Expected r9: 281 SBM pure checks (12/174/14/17/27/12/3/10/12), LMC rounded geometry 12/12, four Normalizers 12/12 each. Verify exact candidate HEADs and eight HJSON blobs after native Build + Reload; do not mark r9 accepted from source review.

- [ ] Fresh server config requests exact 99; /bsmstatus actual/arrays 99, saved explicit 200/off choices retained; reload only, native larger provider and host/guest matching capacity regression on disposable saves.
- [ ] All eight companion switch combinations, individual keys and native tooltip/draw, native and semantic order, explicit custom/exclusion/manual priority, no duplicate/lost active slot or changes to Equipment split.
- [ ] Compact and member under-icon counts slightly larger, member shadow lighter; long/fractional/unknown labels fit, footer unchanged.
- [ ] Native tree, all seven large gems, default Bestiary Unknown and explicit custom icons; no simultaneous duplicate preset gems; backing #172238 and group opacity 10/75/100 in compact, pixel and list; individual/member icon backgrounds unchanged.
- [ ] Both languages, scales, rule marks, native interactions, QoT fallback and no new exceptions or noticeable performance regression. No III-B.3 cancellation or expansion yet.

## III-B.2c-1 accepted baseline and III-B.2c-2a equipment frame gate
- Maintainer r9 b5b5f4b 12/12 accepted; exact localization and all four standards/checkers, 281 SBM and 12 LMC rounded cases. Top inset minor deferred to substantive UI integration.
- [ ] All four exact HEADs, clean, shared standard, checker, normalizer 12/12; SBM 281 and LMC rounded 12; SBM Build + Reload, verify all eight HJSON against candidate (only EquipmentFrameStarted added in both SBM cultures).
- [ ] /sbmhud audit: installed MVID and DrawInventory/DrawBuffIcon IL signature and fingerprint; original regular /sbmhud frame remains one-shot.
- [ ] QoT hide OFF then ON with active buffs: /sbmhud frame equipment, close chat, open inventory and select equipment Buff page (EquipPage 2); record actual QoT state for each run. Collect FRAME scope=equipment slot lines, summary, visibility and coordinates, visible-plan or fail-closed reason. No group replacement or input suppression. Repeat regular /sbmhud frame in each state for paired visibility evidence.
- [ ] SBM master off, equipment frame rejects planning without changing native display; native hover and right-click intact; no interference on other inventory pages, chat/text input, options, map or gamepad; 45-second timeout, stop, probe/compact switch, world unload and no new exceptions. Use backed-up test character if attempting native cancel. Existing regular Compact behavior unchanged.
- [ ] Export AUDIT/FRAME/COMPACT/PROBE/SHADOW lines and note QoT state, UI scale and observed page. Observed PostDraw is not proof of later third-party callback behavior. No equipment replacement, production auto-enable, or interaction features until separate gates.

## III-B.2c-2b equipment compact and appearance gate
- 81b28d5 accepted 12/12 diagnostic scope only; known QoT unhidden equipment collision stays native. All four HEAD/clean/standard/checker/normalizer, expected SBM 293 and LMC 12, Build + Reload and exact eight HJSON.
- /sbmhud compact equipment with QoT hide ON or absent: open equipment Buff page, passive native preflight, candidate-only geometry then committed replacement, vertical 46px pitch, bounded durations/counters/hover; verify both mouse buttons read-only on actual grouped cells and outside native interaction, no stray QoT panel or cancel. Check transitions, repeated command, chat/focus/gamepad/map/options, world unload. QoT hide OFF with colliding visible cells must reject before first capture; if state changes during a captured frame restore original draws and stop, no native input replay. Regular remains separate and unchanged apart from requested appearance.
- GroupOpacity / TooltipOpacity / IndividualOpacity 10–100 step 1, defaults 75/75/100, old saved GroupOpacity survives; mixed extremes across compact/pixel/list, group borders/backing, member and independent icons, marks and readable counters, native fallback unmodified. Top spacing +4 for owned window headers/tooltip top only; test bilingual text/scale and constrained tooltip, native banner unchanged. No automatic activation or cancellation; no claim of target runtime pass before maintainer review.

## III-B.2c-2b-r2 precise hook compatibility gate
- Confirm approved equipment outer ZenithArmor 0.8.7.6 detour and HighFPSSupport 0.6.6.5 IL with exact reviewed fingerprint logs; other applied entries fail closed. QoT ON equipment preflight/compact, OFF collision rejection, Regular regression, storage-open (including HeroArmorBag) native suspension and return preflight; check sorting/quick-stack and recipe scroll animation remain native. No need to repeat previously accepted visuals unless not yet maintainer-verified. Expected SBM 307/307 and LMC 12/12; four repos and HJSON exact. Do not claim compatibility solely from admission logs.

## III-B.2c-2c candidate validation
- Sync four repositories, expected 321 SBM and 12 LMC tests, eight localization hashes after SBM build. Verify fresh/default NativeIntegration off, original master on; new toggle on via native config and LMC, live regular/equipment switching, inventory other pages native. Check world unload/reload, master disable/re-enable, /sbmhud stop, native status/retry, manual compact/frame/probe and legacy preview exclusion. Confirm real commits after passive preflight; when QoT hide off causes visible collision, observe restored native, periodic passive retry at most once per second, re-enable hide in same page and observe active without manual rearm. Hard rejection remains latched; no hook churn for repeated passive collision. Debug on log exact qotHide and chest; distinguish HeroArmorBag and normal storage using known actions, verify native sort and quick stack. Check focus/chat/text/map/options/gamepad, group roster, native banner, all three alpha endpoints, scale, performance, no new exceptions. No click cancellation yet; do not claim untested behaviors.

## III-B.2c-2c-r2 targeted validation
- Verify loader-canonical HJSON exact after Build + Reload; no normalizer relaxation. Confirm regular and equipment with QoT Hide ON held continuously, toggle native order OFF/ON/OFF independently with debug enabled. Expect fresh passive preflight and Active for unique permitted coordinates, explicit order and qotHide logs. With QoT OFF and visible repeated cells, both orders must reject; ON restores with no command in automatic mode. Keep ON for master OFF/ON, both storage types, manual stop/retry, preview close and world unload/reload. Verify no repeated rejection chat solely from focus cycling, no hard latch cleared by sorting. Export full selected logs including actual exceptions; no performance claim from frame count. Expected SBM 329/329, LMC 12/12. Prior alpha/UI scale acceptance retained; rerun only if changed visually.

## III-B.3a targeted validation
- Confirm 345 SBM and 12 LMC pure tests, clean four repositories and exact eight HJSON after Build + Reload. Enable automatic integration and grouping, QoT Hide ON in Equipment. Left-click group opens one management panel; same group closes, other group switches, independent Buff clicks unchanged. Test both regular/equipment at different UI scales; panel lies outside compact HUD bounds and inside viewport, title/close and every section header/member/badge/counter correct. Large group scroll wheel and track click/drag, first/last row accessible, no partial row hit or hotbar/crafting/world click-through. Hover visible member native tooltip; left/right member clicks do not cancel any Buff or alter QoT blacklist/favorites. Alpha values independent. Verify close on focus/chat/context/preflight/master/stop/preview/world unload and membership loss; no stale panel or duplicate open. Repeat QoT collision fallback/recovery with panel open, no panel after recovery until left click. Manual compact and preview behavior unchanged. Export management logs and actual screenshots. Confirm overlay coexistence (LMC/QoT) and no noticeable performance regression; report any conflict. Do not certify cancellation in 3a.

## III-B.3a-r2 targeted validation
- Sync four repos; expect 361 SBM, LMC 12, normalizers 48 and checkers. Build + Reload SBM, exact HJSON. QoT Hide ON/OFF while Equipment stays visible, both orders; compatibility default true with matching exact hooks, observe reuse True only for actual collisions and all permitted Buff membership. Disable compatibility to reproduce old strict fallback, enable for passive recovery. If groups exceed observed grid capacity, native fallback is required; do not disable hard gates. Chat/text/focus must retain grouped Equipment when native layer runs, no interaction, panel closes. Verify ordinary storage, gamepad/map/options remain native. Check homogeneous one title and mixed section labels, top-left X 34x32, scrollbar track/thumb black outlines and alpha, wheel/drag. Compare Regular/Equipment visuals, no Buff cancellation or foreign config change. Export and screenshots.

- III-B.3a-r2 follow-up: verify full Quality of Terraria / 更好的体验（Quality of Terraria） compatibility label and localized tooltip in both languages and through LMC. Internal QoTEquipmentCompatibility key remains unchanged. No extra Build + Reload cycle if previous candidate has not yet been built; test this final candidate directly.

## III-B.3a-r3 targeted validation
- Build SBM and verify 377 expected pure checks, all four repositories and eight canonical HJSON. Quality of Terraria Hide ON/OFF/ON with normal compatibility on, each native order, while equipment page stays open; if rejected, reason and passive retries must be logged, no world reload needed for known layout changes. Test default-off experimental toggle separately with compatibility off/on; only exact reviewed hooks and actual unique cells, no loss of permitted members, hard gates retained. Ordinary chest and vanilla banks with equipment page visible keep layout; custom HeroArmorBag remains native, close resumes. Test search with English/Chinese IME, name/identity/owner, no results, clear trash, search left/right outside, Enter/Esc, LMC focus handoff, world/preview/stop/rollback cleanup, scroll reset and rounded thumb. No cancellation. Export logs and screenshot, report actual reason if unresolved.

### III-B.3a-r4 targeted visual closeout
Rebuild SBM; expect 381 pure checks and unchanged eight HJSON. Verify full, short and single-result rows centered in Regular/Equipment across scales; scrollbar gutter not counted as content, pointer matches shifted cells; header/search/clear/close, badges and counters remain unchanged. Brief native preflight on context/config changes remains expected; no new cancellation or hook changes. Carry forward d126baf accepted functional checks, subject to targeted no-regression.

### III-B.3a-r5 final visual/config acceptance
Expect 389 pure checks (grouping 182) and unchanged normalizer/other mod localization; new SBM HJSON verify exact after Build + Reload. Native and LMC reset in both languages: three names localized, palette defaults blue/green/gold, authored names/inline colors retained until reset, saved explicit experimental false retained on load, reset experimental true. Check native/LMC section order and tooltips, red risk row. Regular/Equipment full/partial/single-result list starts at fixed left origin, outer margins including track balanced, actual hover and counts aligned. No native compatibility changes; prior accepted checks carry forward. No cancellation.

## III-B.3b validation
Sync 4 repos; SBM 405 expected, LMC rounded 12, normalizers 48, checkers 4. Build + Reload LMC and SBM, then exact HJSON. Test right-click group open/switch/close in Regular and Equipment, left-click no action, right-click single native positive member, standalone positive, search result, repeated held right click, expiry/slot movement, native debuff and manually reclassified native debuff, a known native ModBuff/GlobalBuff right-click veto if available, pet/light pet/mount and simple/complex minion cancellation using native behavior (no custom projectile kills), Equipment and persistent/infinite buffs may reapply. Test host and ordinary multiplayer client if available, do not claim network acceptance without actual test. Verify Quality of Terraria hide on/off, experimental and normal compatibility, storage/map/focus/chat/search/other UI isolation, manual diagnostics no cancellation. Verify LMC color swatches 24x24 right aligned black outline and RGB edit; native Color picker unchanged. Inspect per-request cancellation logs (native-dispatched is dispatch not confirmed lasting removal); no callback exception or unintended target. Export log and PostBuild.

### III-B.3b-r2
Recover precisely reviewed old zh-Hans blank-line change before sync. Build + Reload SBM, LMC and MSL. Verify 413 tests and all eight HJSON; right-align toolbar at default/min/wide widths, opacity left, LMC slider endpoints and drag, common native list scrollbars and white black-edged SBM thumb. Cross-owner sections localized, owner/native slot order, search by localized owner, short/filter rows remain left aligned, right-click correct member. Continue all III-B.3b cancellation tests, including actual multiplayer when available.

### III-B.3b-r3
Sync four pinned repos and exact standard, run all pure tests (SBM 421 expected, LMC rounded 12, normalizers 48, checkers 4). Rebuild only SBM, verify all eight HJSON unchanged after native serialization. Verify cross-Mod ordinary owner sections and search to one owner; single-owner ordinary, custom mixed and homogeneous, summon, equipment/armor/accessory, placeable, companions/pets and debuff retain semantic sections or no redundant header. Check filtered membership, native slot order, right-click cancellation, UI and manual diagnostic read-only regression; no new hook, gameplay, config or HJSON changes. Preserve r2 acceptance as historical evidence, do not mark r3 accepted before maintainer sign-off.

### III-B.3b-r3 accepted / III-B.4a baseline
Maintainer 12/12 on 66d7cf8; 421 SBM, 12 LMC, 48 normalizers, four checkers and eight HJSON verified by maintainer. Filtered log: two Regular sessions, 3518 compact frames, zero fallback, two world-unload stops. Cancellation dispatch and safe rejection recorded before reload; no independent network or Equipment proof in this export. Maintainer visual acceptance covers section behavior. Freeze III-B.3b. For III-B.4a, retain 421 pure cases and native regression gates; collect bounded explicit diagnostic samples with known simple/complex summons, fractional and zero slot projectiles, multiple projectile components, local ownership, spawn/despawn and dynamic maximum-slot changes. Compare native slots and observed projectiles without claiming exact logical counts for unknown mappings. Record elapsed CPU-path wall time and per-thread managed allocation deltas, sample counts and context; do not interpret compact frame totals as profiling. Diagnostic implementation and new test totals pending.

### III-B.4a targeted validation
Sync pinned heads, 433 SBM pure tests (227 native HUD layout), 12 LMC, 48 normalizers, four checkers, eight exact HJSON. Build + Reload SBM. Explicit /sbmhud dump in empty/simple, growing vanilla, mixed Calamity/StarsAbove, fractional/zero-weight, sentry and changing capacity scenarios. Record actual summon actions and displayed native capacity; compare ACCOUNTING rows to ROSTER and native totals, do not force equality. Include other-player ownership when feasible. Verify eight ticks/bytes samples per snapshot/roster profile, frequency, no ACCOUNTING output from automatic preview dump, no new runtime labels or gameplay/interaction changes. Export complete selected log and PostBuild. Replay is not frame profiling; do not infer GPU/CPU frame time or logical identity from evidence.

### III-B.4a-r2 entry trace validation
441 SBM (235 native layout), 12 LMC, 48 normalizers, four checkers, exact eight HJSON. Build + Reload SBM. In world use /sbmhud trace next 60, exit world without closing tML, enter with scripted summon sequence, wait for localized dump completion. Check ENTRY armed, first baseline, sample/elapsed/gameTick and buff/projectile/slot changes, complete reason, dropped count, finalDumpSession and matching ACCOUNTING profiles (8 each). Capture 45-second or stop case if useful; no trace on unarmed later world, no retained arm on mod reload. No additional manual weapon-by-weapon experiments required for initial evidence; unavailable isolated scenarios remain unverified. No classification, HUD or authority changes. Export before closing tML, verify working tree and HJSON.

#### III-B.4a-r2 cleanup-order regression gate
On 61761dc the existing native lifecycle checker failed before the C# tests. The correction preserves original world-unload teardown as the first operations, then flushes any entry trace; the old assertion must pass and the added order assertion must pass. Re-run the same Sync (441 expected), Build + Reload, trace next 60, Export and PostBuild. Do not bypass the checker.
