# BSM v1.0.0 — capacity milestone validation (0/20)

Do not test first with a main character/world. Back up .plr/.tplr and .wld/.twld and configs; use disposable test copies. Do not intentionally overfill the main save. Run checks in both languages. No tests below are claimed passed yet.

## Static and build
- [ ] Shared standard synchronized to exact four-mod blob.
- [ ] Static Checker passes; Final Checker intentionally fails at 1.x.
- [ ] Build + Reload succeeds on installed 1.4.4 Stable; no new compile/runtime issues.
- [ ] HJSON serializer normalization reviewed; keys and both languages align.
- [ ] Copper Orange theme, native Section icon, risk red, bilingual name correct.

## Native capacity
- [ ] Clean standalone default: /bsmstatus requested 200 / actual 200 / arrays 200 and 200.
- [ ] 44, 99, 150, 200 after reload; actual and arrays agree.
- [ ] A second native provider requesting total 99 does not reduce 200.
- [ ] A second native provider requesting >200 wins in native mode; diagnostic identifies discrepancy.
- [ ] Multiple buffs/debuffs beyond 44 and 99 remain valid, native cancellation and durations work.
- [ ] Death, save/load, world exit/re-entry and disable/re-enable do not corrupt save.
- [ ] Reduced capacity with a backup character handled safely by native loading semantics.

## Experimental exact capacity (only on disposable test saves)
- [ ] Off: no private capacity hook; native path normal.
- [ ] On: actual 200 with larger native provider; both arrays equal 200; no runtime mutation.
- [ ] On: configured lower value (e.g. 99) with larger native provider, exact capacity and arrays agree; use only a provider known not to require its larger value.
- [ ] Repeated unload/reload and toggling exact mode restores native selection when off.
- [ ] Independent pruning mod conflict observed/documented; no unsupported claim of immunity or override.

## Multiplayer / compatibility
- [ ] Host + guest matching config; actual capacity agrees for both; differing server config triggers native reload.
- [ ] Dedicated server + client; join/reconnect/save/load, no capacity mismatch or packet error.
- [ ] Calamity/Quality of Terraria/DragonLens/LMC/OTC/MSL smoke test; LMC does not live-edit reload-required fields; no unrelated gameplay change.
