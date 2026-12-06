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
