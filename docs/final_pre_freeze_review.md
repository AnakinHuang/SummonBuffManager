# III-B.6c — final pre-freeze engineering review

## Scope and result

Runtime baseline eadb0cb5822d1a20f491cd5730a6edc363145e54; review source at 389db585c4064fc1093cc5ecdb80ce924f738d0f (documentation-only descendants). Maintainer accepts III-B.6b 8/8: four-player real play and matching mod setup, 60s PROFILE, host/guest authority, owner independence, server switch, independent client preferences, reconnect and reload. This is maintainer functional evidence; no peer/server logs or dedicated-server test supplied. Prior III-B.5c 43/43 and 838/838 reported executed/passed remain applicable. New runtime test execution is not claimed.

Latest Strict JSON 2026-12-07 23:53:07 +08:00 PASS, four pinned clean source trees, eight raw HJSON before/after hashes equal. The JSON pins eadb0cb rather than later documentation HEAD; no runtime diff. The diagnostic export 23:52:57 contains 274/1887 filtered lines, MVID 94fe1347-b61b-454f-abe7-2bbd93820b07 (same prior accepted assembly); tML selected local SBM 2.0.0, capacity requested/actual 200 exact True. This is not a new build attestation.

## Production performance and compatibility

| Session | Elapsed | Snapshot samples | P50 / P95 (microseconds) | Max (ms) | P50 bytes | Dropped | RosterMember |
| --- | ---: | ---: | --- | ---: | ---: | ---: | ---: |
| World unload | 22.907s | 657 | 42.9 / 56.5 | 1.3156 | 39160 | 0 | 0 |
| Complete A | 60.015s | 1693 | 47.3 / 59.9 | 1.1709 | 47544 | 0 | 0 |
| Complete B | 60.000s | 1626 | 48.2 / 60.9 | 1.6327 | 47488 | 0 | 0 |

Timer frequency 10MHz, both complete windows reason=window-complete and idle. 3319 full-window Snapshot calls, no dropped samples. RosterMember zero on all three (no observed hover calls); do not call this a production roster performance pass. Prior r4 measured a nonzero roster path on an earlier implementation; current standalone replays are not production evidence. Estimated median-based magnitude ~1.3ms CPU per second and ~1.3MB transient allocation per second for measured Snapshot path only, not total cost, mean, memory retention, or controlled speedup. Do not claim zero overhead or require an arbitrary allocation target. The current source and maintainer experience do not justify a speculative hot-path rewrite before freeze.

Two completed compact sessions 2586 + 4177 = 6763 successful frames, 0 fallback, 0 hover, 16 blocked native hits. World unload stops active profile (first session) and compact; rejoin reinstalls scoped hooks and preflight. ImproveGame 1.8.3 reviewed named regular hooks, qot-layout-reviewed=False in this log; not evidence of equipment layout admission. Inventory/options suspension and regular resume observed. User reports host/guest permissions and reload pass, no independent peer/server traces or new full mod unload/reload in this export. SBM icon_small missing; loader reports 146ms asset-load blocking; third-party SurgeProtector obsolete hook, Wikithis call errors, Calamity cooldown discrepancy and other loader warnings retained. No SBM-tagged ERROR in filtered export; not full clean-log claim. Rapid typing context transitions consume bounded diagnostic quota (32 per session); potential future log-only debounce, not a functional error. Earlier AssemblyLoadContext retention warning still un-attributed; no heap/root evidence. Dedicated server and actual future MSL Status Buff consumer untested.

## Repository-wide review

All 67 authored C# files were fetched from the pinned source and included in a structural review (load/unload, hooks, reflection, foreign calls, mutation, resource/cache and diagnostic patterns). Prior detailed review of capacity, minion planner/authority/ownership, native HUD transactions/cancellation, status registration, roster accounting, API/Statistics, and profiling paths was carried forward with unchanged runtime. This is a repository-wide coverage scan plus targeted semantic review, not a full line-by-line formal verification. Relevant protections: native signature/load capacity, owner-scoped Kill/preflight/revalidation and bounded search; display-only grouping, stable registered identities, source-reviewed compatibility and fallback; copy-only public data and known/unknown accounting; native callbacks and balanced hook/UI/content/world cleanup; bounded and explicit diagnostics. No proven gameplay defect requiring new runtime changes was identified. Do not treat lexical absence as proof against all indirect mutations or all future mod conflicts.

## Standard consolidation

Shared DS now topic-based with MUST/SHOULD/MAY, scoped exceptions, stable heading hierarchy, common invariants separated from owning-mod behavior and validation history. Original DS archived byte-identically at docs/development_standard_history_2026_12_07.md, blob 3bb157ce5bb47d40a72cae9536546882232016f9, with later approved decisions superseding historical ones. Keep accepted feature constraints, existing checker assertions, shared code and API contracts. No change to C#, HJSON, tests, release metadata or other runtime. Update the four canonical pins only; no new arbitrary formatting/performance thresholds. Full final publication gates still apply. Prior local tests not rerun here (no .NET/tML/PowerShell; no Git network in container).

## Freeze decision

Core feature/runtime freeze recommended on the accepted baseline, with explicit outstanding limitations above. No need to rebuild or replay historical interactive acceptance for documentation-only sync. Final packaging/artwork, optional nonzero production roster sample (recommended before series publication), dedicated server verification or explicit maintainer acceptance of untested limitation, and series-wide consumer integration remain later gates. Do not publish or mark a final series release accepted now. Maintainer final sign-off requested for the reorganized DS and core freeze.
