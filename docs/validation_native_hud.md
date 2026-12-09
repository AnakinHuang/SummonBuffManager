# Phase III-B.1 — native layout preflight

Target release: v4.0.1. Frozen Phase III-A functional source: 7943073.
This candidate is a shadow adapter only. It never suppresses native drawing or changes click behavior. A ready shadow result proves only snapshot/call-coordinate matching, not third-party visibility or hitbox correctness.

- [ ] SBM clean HEAD, canonical standard and static checker pass.
- [ ] Minion planner 12/12, grouping planner 94/94, native shadow layout planner 14/14.
- [ ] Build + Reload and exact en-US/zh-Hans HJSON review.
- [ ] /sbmhud audit logs installed assembly/MVID, regular/equipment entry points, DrawBuffIcon, native tooltip/cancel and RightClick signatures and hashes, interface layers.
- [ ] /sbmhud probe samples regular and equipment contexts with QoT hide-infinite-buffs OFF; native drawing and clicks unchanged. Record shadow reasons and coordinates.
- [ ] Repeat both contexts with QoT hide-infinite-buffs ON; ambiguous/partial observations fail closed; no synthetic effects or suppressed original calls.
- [ ] Master switch OFF, explicit probe reports master-disabled where a sample is available; ordinary HUD remains native.
- [ ] LMC SBM read-only panel displays active native buff slots, occupied minion slots / capacity and native minion count; changes reflect current counters.
- [ ] LMC rows localized in both languages, no edit controls; optional integration loads without LMC and on dedicated server.
- [ ] Debug off by default, explicit audit/probe bounded, no idle spam; probe disposes after timeout or /sbmhud stop; world transition clears preview.

Subsequent native rendering, group interaction, summon roster, opacity and linked MSL/SBM windows are not yet accepted. Keep Final Checker blocked.

## 257c2ed maintainer report and r2 retest

Reported 5/10 (static checks, all three planners, Build + Reload/HJSON, LMC live statistics, bilingual/standalone/server checks). Remaining audit/probe/master/debug checks open. Uploaded log lacks new SHADOW/MVID format; no claim of runtime shadow acceptance. Retest the original checklist with r2 and also verify requested/actual/configured capacity mode rows, reload-only editing stays native, preview auto-closes and refuses reopening while disabled, independent stats and explicit diagnostics remain available. Capture fresh schema=III-B.1-r2 log entries.

## Phase III-B.1 accepted baseline — f308f62

Maintainer reported r2 7/12 followed by Final Supplement 5/5, closing the five outstanding items with the complete Final diagnostic export and explicit QoT on/off and native hover/right-click confirmations. Final r2 acceptance 12/12 (combined evidence), planners 12/12, 94/94, 14/14. Assembly 1.4.4.9, MVID 8805824b-0d0b-4ae4-a8c3-1512ad3fe91c, schema III-B.1-r2. Three complete audits with seven native method signatures/hashes and interface layers. Final export 195 nonempty records, including all 106 earlier records; count once. Eleven probe starts and stops, five complete dual-context sessions; six regular ready plans (86–87 calls, 13 groups), six equipment ambiguous-coordinate rejections (86–88 calls), four regular disabled rejections (85–87 calls, equal individual groups), two approximately 45-second stops. No FALLBACK/EXCEPTION records in filtered export. QoT states and native interaction are maintainer observations, not independently encoded by logs. Disabled equipment sampling not captured; world-unload cleanup and independent profiler verification not established by this export. These remain regression coverage, not claimed passes.

Freeze preflight and read-only statistics functional baseline only. Next III-B.2: regular HUD group rendering and banner-style roster first; equipment retains native behavior until independent visibility/input validation. A shadow-ready result alone cannot authorize suppression: verify actual native outer draw path and input, third-party visibility, complete same-frame plan and atomic fallback before replacing original rendering. Preserve grouping, capacity, cancellation semantics, API row IDs, standard SHA and final release blocker. No production replacement or release is accepted at this gate.

## Visual Review A.1 — compatibility mode consolidation

Maintainer approved the v4.1.1 three-mode design: Safe (Conservative=0), Default (3, former Experimental), new Experimental (NativeFirst=4). Retire Standard and Enhanced; migrate their old names/numbers and old Experimental to Default. Explicit Safe and new NativeFirst selections persist; missing/invalid values default except historical QoTEquipmentCompatibility=false with no explicit mode. Preserve explicit allowlist OFF and existing native-integration setting; new/reset mode Default and allowlist true. Field-local JSON converter reads old names/numbers, writes only canonical names; obsolete choices are not exposed. Default+all catalog foreign outer hooks selects NativeFirst; Safe never elevates. Existing native execution behavior in Default and NativeFirst is identical in A.1 by design. A.2 changes NativeFirst only. No new API version. The EVS catalog uses actual internal identity, not a synthetic publication ID. Source-level test budget 527 (515 + 12); require target serializer migration fixtures, native enum/reset and catalog pagination, mode switching and scoped HUD regression together with A.2/B. No runtime acceptance or release authorization implied.
