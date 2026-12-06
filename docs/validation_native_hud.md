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
