# BSM v1.0.0 — capacity milestone validation (20/20 user-reported PASS)

Do not test first with a main character/world. Back up .plr/.tplr and .wld/.twld and configs; use disposable test copies. Do not intentionally overfill the main save. Run checks in both languages. The user reported all 20 checks passed on initial commit `7868d9e4d97caaaf5b721ee6945779149e9578d5`. This records that local acceptance, not independent authoring-environment execution. New metadata and later code changes require regression.

## Static and build
- [x] Shared standard synchronized to exact four-mod blob.
- [x] Static Checker passes; Final Checker intentionally fails at 1.x.
- [x] Build + Reload succeeds on installed 1.4.4 Stable; no new compile/runtime issues.
- [x] HJSON serializer normalization reviewed; keys and both languages align.
- [x] Copper Orange theme, native Section icon, risk red, bilingual name correct.

## Native capacity
- [x] Clean standalone default: /bsmstatus requested 200 / actual 200 / arrays 200 and 200.
- [x] 44, 99, 150, 200 after reload; actual and arrays agree.
- [x] A second native provider requesting total 99 does not reduce 200.
- [x] A second native provider requesting >200 wins in native mode; diagnostic identifies discrepancy.
- [x] Multiple buffs/debuffs beyond 44 and 99 remain valid, native cancellation and durations work.
- [x] Death, save/load, world exit/re-entry and disable/re-enable do not corrupt save.
- [x] Reduced capacity with a backup character handled safely by native loading semantics.

## Experimental exact capacity (only on disposable test saves)
- [x] Off: no private capacity hook; native path normal.
- [x] On: actual 200 with larger native provider; both arrays equal 200; no runtime mutation.
- [x] On: configured lower value (e.g. 99) with larger native provider, exact capacity and arrays agree; use only a provider known not to require its larger value.
- [x] Repeated unload/reload and toggling exact mode restores native selection when off.
- [x] Independent pruning mod conflict observed/documented; no unsupported claim of immunity or override.

## Multiplayer / compatibility
- [x] Host + guest matching config; actual capacity agrees for both; differing server config triggers native reload.
- [x] Dedicated server + client; join/reconnect/save/load, no capacity mismatch or packet error.
- [x] Calamity/Quality of Terraria/DragonLens/LMC/OTC/MSL smoke test; LMC does not live-edit reload-required fields; no unrelated gameplay change.
