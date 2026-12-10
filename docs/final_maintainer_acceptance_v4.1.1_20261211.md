# Joint IV.3 - Final maintainer acceptance (2026-12-11)

Status: ACCEPTED for the reviewed v4.1.1 RC and the scoped community release described below. This is an addendum to [the earlier RC freeze receipt](rc_freeze_v4.1.1_20261211.md), not a rewrite of that historical record. The earlier open manual items are resolved by maintainer attestation, within the stated limits.

## Final manual acceptance

- Dedicated Server: actual test completed and passed, as expressly reported by the maintainer. No independent server log, machine/OS inventory or individual scenario transcript was supplied; record as maintainer-attested PASS, not reviewer-executed PASS.
- EVS E.4: maintainer expressly confirms completion and passage of actual A/B testing. The reported reload-based comparison used ATS (Antisocial) with EVS unloaded, then EVS with ATS unloaded. Reported total damage bonus in ATS was 2249%; EVS was described as the same value (the second numeric field was omitted in the written message). The reported character used more than 50 accessories with modifiers, two armor sets and accessories from multiple mods.
- The reported damage bonus is one measured aggregate in a complex loadout. No complete per-attribute, per-slot or P1-P14 numerical transcript was supplied. Do not infer exact floating-point equality or universal ATS parity, or claim individual unreported cases were independently replayed. Preserve the original E.4 protocol as the historical detailed investigation contract.
- The maintainer explicitly considers this completed acceptance sufficient for a community Workshop release. For this release, accept the reported controlled aggregate comparison, general manual sign-off, earlier controlled/native tests and exact RC evidence as the scoped release acceptance. The unreproduced individual numerical details remain unreported, not additional measured PASS results. Standard and Full Functionality Mode retain their existing warnings, native eligibility, exclusions and compatibility boundaries. No promise of all-mod numerical parity.

## Unchanged baseline and publication handoff

The five RC commits and five accepted Round 2 package digests in the earlier receipt remain the approved runtime baseline. Final automatic gate 1839/1839 across 31 suites; actual package checks 10/10; Strict HJSON 10/10; visual sign-off 8/8. No further full-series test rerun is required solely for this addendum.

IV.3 final maintainer acceptance is closed. IV.4 must separately reconcile final publication metadata, any changed packaged text, actual Workshop identifiers and corresponding checker stages. EVS first; then actual EVS Workshop ID and affected SBM catalog/consumer verification; then remaining releases and collection. Do not fabricate an ID, mark publication as completed before it occurs, or claim that changing package inputs leaves the package byte-identical. Preserve RC branch and evidence. This audit branch is not the tested source or an instruction to bypass release checks.
