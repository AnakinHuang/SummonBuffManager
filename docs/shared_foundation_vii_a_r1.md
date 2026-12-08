# VII-A-r1 — shared series foundation (candidate)

2026-12-08. Scoped source candidate after VI-D2-r2f; not target runtime acceptance.

- Local default-on ShowWelcomeMessage in HUD General. Native OnEnterWorld, runtime version, configured native-group and dynamic keyboard/controller entries, ordinary statistics command and settings. No own Status Buff entry until it exists.
- A single default-on RestrictServerConfigChanges in MinionAuthorityConfig governs both server pages. Active sender/current policy required; only recognized host may change the protection itself; native reload check still governs BuffCapacityConfig. Local HUD and priority remain independent.
- Exact GetServerConfigGuestEditV1(configName) query supports LMC only as a read-only UI signal. No summon, capacity, HUD algorithm or packet change.
- Pending target build/reload, native HJSON integrity, solo/host/guest/dedicated server, enabled/disabled welcome and LMC scoped acceptance. No final release approval.
