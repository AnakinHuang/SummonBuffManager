# Joint III — v4.1.0 acceptance checklist

Candidate only. Use the exact manifest, DS and pinned native fixture. Expected automated execution budget: SBM 1013, EVS 418, LMC 170, OTC 125, MSL 113; total 1839. No PASS is prefilled. Retain actual per-suite reports. Each checkbox is a scenario group; not the automated test count.

## 1. Candidate identity and local migration

- [ ] Stop tML; inspect and preserve all five old source trees (including dirty/staged/untracked files, Git history and ignored user work). Fresh clone only the five native identities from dev/v4.1.0; verify exact HEAD, origin, clean index/worktree, DS and build version. Preserve tModLoader.targets, other mods, player/world/config data and existing evidence.
- [ ] Verify actual tModLoader.dll and Mono.Cecil.dll SHA256 and fixture MVID via pinned runner; do not bypass mismatch.
- [ ] Run review-preflight in new external evidence directory; inspect preflight.json; run sync after explicit reviewed normalization approval if needed. All applicable static checkers and all 1839 expected automated cases actually pass; preserve partial evidence on failure.

## 2. Target build, localization and shared interaction

- [ ] Actual Build + Reload all five v4.1.0 mods; check log/build status and correct side, identity, version and icons. No duplicate Workshop/local packages. Load each alone with no optional dependency, then all together.
- [ ] EN/ZH local welcome after 30 updates; one per entry, actual version, color and bound/multiple/rebound/unbound shortcuts, entrance toggles, no automatic debug chat, death/respawn and reconnect.
- [ ] Native Config and LMC both cultures at ordinary and reduced UI scale: header order/icons, theme, complete labels, tooltip/risk headers, source attribution, long text, scrolling, resize, lock/reset and input focus. Test all 44 bounded members and 15 RGB channels: endpoints, step, typed/slider +/- agreement, invalid input, cancel, pending/commit, saved reload; MSL float and -1 launcher sentinel; SBM reload-required capacity never live-edited.
- [ ] Optional V1/V2 API: 203 stable IDs, same-sample V1 projection, eight typed states, truthful zero/No/Unavailable, malformed/throwing/missing/V1-only provider, upgrade/idempotence/conflict. Selected LMC panel polling only; status publish open only, invalid/empty clears, 180-tick expiry, one snapshot. Native hover chain and provider text; SBM Panel vs LMC Native Action, order LMC/SBM/MSL/OTC/EVS where supported; full Buff bar waits, death/respawn, no gameplay bonus.
- [ ] Debug default off; bounded local file events, explicit Print still works independently; no forced caches or startup dump.

## 3. MSL

- [ ] Six signed adjustments in both scopes, negative/zero/positive endpoints, separate formulas, no accumulation; jump, wings, mounted/unsupported paths as applicable. Global sync writes all six bases, individual edit exits sync, turning off retains values; scale affects effective signed values only, both enabled order, reset/restart and independent saved scopes.
- [ ] Movement statistics/Status Buff/LMC rows agree on scope and observed values; do not infer unsupported measurements. Native and LMC editing show precise floats; verify no unintended equipment or velocity replacement.

## 4. LMC

- [ ] Launcher with inventory only/always/anchor/drag, -1 and 0..100 coordinates, legacy appearance, native action Status Buff, Esc/draft/focus, window resize/lock/reset, navigation/search/favorites.
- [ ] Safe mode and own-settings risk; guests cannot relax; unregistered custom scalar guarded, reload/unsupported list excluded, native metadata/range/permission preserved. All supported scalar types, enums, text and HEX RGB/alpha retention; restore eligible native defaults including search-hidden fields, confirmation/cancel and preserve unsupported lists. Native server request/rejection/actual observed values and stale/favorite/reset permissions.
- [ ] External read-only panels, native and LMC label/tooltip parity, provider registration and missing/invalid state.

## 5. OTC

- [ ] 17 category multipliers 0/100/200 and independent armor/accessory/wings/shoes/held weapon/mount/hook and attached-layer behavior; visual only, emitted light/gameplay unchanged; hostile visibility. Four manual lists and four exclusions, precedence, unsupported/unclassified/native pass-through and shared slots.
- [ ] Global 18 base sync plus map 20..100 clamp, scale and retained values, master-independent map/Status Buff. Relative/final relative/experimental absolute path, supported hook/fallback, exclusions, dye/glow/independent draw limitations. Invisible vs visible portrait, all map modes, pulse/outline/color independent, no reveal of others.
- [ ] Statistics actual configured/effective values, hook availability and cache observation; no forced preparation.

## 6. SBM

- [ ] Capacity 44/99/200, native vs exact load-time, arrays/peer agreement, reload gate, larger requests/pruning compatibility; no runtime resize.
- [ ] FILO/FIFO/Smart modes, DropFirst/DropLast overlap and NativeOnly, native replacement/actual capacity-drop, fractional slots/complex summons, excluded or unknown fallback, FIFO Minions ownership; authoritative server permission and independent local policy; actual/forecast/unknown N/M, full/over capacity badges and reference forecast.
- [ ] Native HUD opt-in, safe/default/experimental, catalog complete/mixed/unknown and paging, Regular/Equipment/QoT hide recovery, native pass-through and reflow, native cancellation callback/veto, individual and group members, group search/scroll, split categories, custom 1/2/3 precedence over exclusions, RGB/rich title/default icon, native order, counter/badge controls, opacity, pause/retry and no duplication. Standalone preview read-only vs integrated interaction.
- [ ] Statistics, all provider status panels, LMC native-action status; read-only search, data replacement, expiry and no group cancellation of statuses.

## 7. EVS

- [ ] Independent local armor/accessory/Mod vanity visibility, native and supported Mod slots, locked/disabled/unsupported fallback; loadout/character save/reload; ordinary equipment unchanged.
- [ ] Functional master off/on, independently controlled armor base/special/set, parts, accessory effects/prefix, Mod callbacks, exclusions; ordinary set preserved, second native set pass/actual predicate, partial/identical sets; no dedup claims. Full Functionality opt-in red risk; run actual Antisocial A/B with identical gear and deterministic modifiers, compare each accepted execution/side effect and record limitation.
- [ ] Native 0..7 and Mod 0..250, unlimited/off, standard eligible vs full physical native rows, Mod slot permission/external owner, expert restrictions, wings/shoes/multiple-wing suppression and foreign occupancy. No extra actual slots; no claim of opaque stat measurement.
- [ ] Equipment and set tooltip status, source, callbacks and independent ShowSourceMod; statistics requested vs completed/observed, status and panel actions; no unsupported grant claim.

## 8. Multiplayer, lifecycle and compatibility

- [ ] Real host and ordinary guest: restricted/open/reclosed server protection, guest cannot mutate protection; native accepted/rejected requests, server/local scope, independent client visuals and summon policies. Disconnect/rejoin, death, world switch, reload and persistence. Dedicated server smoke for Both-side MSL/SBM/EVS, client-only LMC/OTC not required server-side; document unavailable test, never mark PASS.
- [ ] Actual selected large modpack and optional compatibility (Calamity, QoT, DragonLens, FIFO Minions, relevant equipment mods) where available; no blanket compatibility claim. Native fixture identity and ATS comparison are separate evidence. Retain prior feature-specific acceptance contracts, all 21 F.4 scenarios and scoped regressions, not replaced by this summary.

## 9. Native export, sign-off and publication boundary

- [ ] export after actual first build; actual second Build + Reload without source edits; export --previous-export export1.json. Review raw files, ten-path idempotence and complete effective HJSON maps; unknown value/shape/collision/missing key blocks. Only external target-compatible comparator/reviewer may attest FORMAT_ONLY; no fabricated parser evidence.
- [ ] Review sync.json, export1/2.json, actual manual results and scoped logs; publish only with explicit build/manual/localization attestations and semantic-review evidence where necessary. This means localization-only sync, not Workshop. If canonical bytes are adopted, repeat final Strict on the reviewed canonical candidate when necessary; record 10/10 raw strict against it.
- [ ] Capture screenshots separately using screenshot_capture_v4.1.0.md, outside worktrees. Report each scenario PASS/FAIL/NOT RUN, evidence references and approved deferrals; no forced full client.log upload.
- [ ] Maintainer signs joint acceptance and actual tested SHAs; only then Joint IV final resources, README/Workshop/changelog, version 4.1.1, package/build revalidation, merge/tag/release, EVS actual Workshop ID -> SBM catalog -> SBM publication -> collection. No early release.

## III-F — Manual polish regression (actual target, both cultures)

- [ ] Native precision: whole numeric box takes focus, ordinary and reduced UI scale. Enter commits a finite legal draft via the native pending member; Escape/invalid draft restores it; outside click commits valid input; switching page/window and focus loss release it. Verify backspace, paste, negative and decimal MSL values, integer endpoints, all 44 bounded scalar fields and 15 RGB byte channels; +/- and slider stay synchronized. Native reset/save/reload/host permission unchanged. Verify LMC overlay still independently accepts text, and native search does not retain/steal the previous draft.
- [ ] EVS: in a live local player context, 46 nonduplicated statistics rows in the standalone window, LMC V2 panel and SBM status consumers as applicable; same V1 projection, both languages, legal multiline GrantTip and correct state/value colors. Unavailable before world/death remains honest. Verify empty LMC fallback hover has no exposed empty color tag; provider footer remains last.
- [ ] Native section registry: all ten pages / 54 headers have a single correct item icon, no same-page duplicates, actual declared order and common bilingual titles match DS; compare LMC supported row headers. No added serialized config member or altered defaults. Capture actual final UI, replace stale screenshots rather than retouching them.
- [ ] Re-run relevant local/host-client, save/reset, equipment/ATS A/B regressions and a representative stress scenario. Prior R7 performance pass remains historical, not a new candidate assertion. Keep Shared Foundation and EVS / ATS A/B open until maintainer verifies these fixes; no Core Freeze or publish before all gates.
