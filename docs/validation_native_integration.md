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
