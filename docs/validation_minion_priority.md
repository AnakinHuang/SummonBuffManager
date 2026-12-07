# SBM v2.0.0 — Phase II candidate validation

Previous three-mod freeze: 132/132 user PASS. Previous SBM capacity: 20/20 user PASS.
All new checks below are pending local validation, not inferred from static source review.
Use a disposable character/world, backups, and the actual installed tML 1.4.4 Stable.

## Build and settings
- [ ] Shared standard exact hash and Static Checker; Final Checker intentionally blocks.
- [ ] Pure C# planner tests 12/12 via python docs/test_minion_policy.py.
- [ ] Build + Reload, both languages, no unintended HJSON changes or new errors.
- [ ] Server and local defaults; native projectile selector supports loaded mods and ordering.
- [ ] Saved order, duplicate rule precedence, unresolved definitions retained, reset defaults.
- [ ] Debug off is quiet; debug on logs removal/fallback without per-frame spam.

## Standard minion removal
- [ ] FIFO oldest first even when projectile array slots are reused.
- [ ] DropFirst order, unlisted FIFO, DropLast order; same-type FIFO.
- [ ] NativeOnly wins over both lists; no false promise of immunity.
- [ ] New summon replacement and capacity reduction independently switchable.
- [ ] Equipment/buff loss and hit-induced capacity reduction choose intended victims.
- [ ] Fractional slots, thirds, multi-slot summons and multiple removed slots.
- [ ] Insufficient eligible slots causes no proactive partial plan; native fallback.
- [ ] No unrelated projectiles, zero-slot helpers, pets, light pets, sentries or mounts removed.
- [ ] Vanilla dragon, optics, tiger, Abigail, guardian native special behavior intact.
- [ ] Native staff behavior including nine-minion achievement event and alternate use intact.
- [ ] Buff right-click, death, respawn, world change and reload preserve native behavior.
- [ ] Actual Calamity/Stars Above minion mix; exclude unverified composite types as needed.
- [ ] FIFO Minions co-loaded: staff path yields; capacity path independently verified.

## Multiplayer and regression
- [ ] Host and guest each use their own local lists without affecting others.
- [ ] Host-only server permission, guest denial and dedicated-server config/reconnect.
- [ ] Native Kill synchronizes; no duplicates, ghost minions or respawn loops.
- [ ] Normal disabled mode matches native behavior; enable again mid-session.
- [ ] Previous 20-point capacity baseline regression, including exact-mode load and networking.
- [ ] MSL/LMC/OTC independent and combined smoke test; LMC edits supported scalars only.
- [ ] Profile large projectile counts; no full scan per player per tick, no idle log flood.
- [ ] Review final metadata, stable identities, pending HUD ordering plan and release gate.

## r6 removal mode configuration and status API
- [ ] Fresh/missing or reset local config defaults to strict FILO; native and LMC display FILO, SM FILO, FIFO, SM FIFO in that order, both languages.
- [ ] Existing explicitly saved numbers 0/1/2/3 retain FIFO/FILO/SmartFIFO/SmartFILO respectively; named inputs preserved; invalid number yields native handling. Test save/reload after changing each mode. A prior omitted default becomes FILO by design.
- [ ] Debug Mode appears in Diagnostics; old settings retain values and authority; both new-summon and capacity-drop paths use the chosen mode.
- [ ] Complete remaining r4 strict FILO staff, explicit ranks/native-only, sentry independence, and settled roster checks. Preserve prior PROFILE and historical logs; no automatic mapping from priority events.
- [ ] Test isolated provider and no-provider native regression per status_buff_api.md; both locales, scale/search/scroll, close/unload and native safety. No new direct gameplay writes by SBM.
- [ ] Review actual target serializer output against both candidate HJSON before accepting or changing hashes; no reset/stash or automatic reformat.
