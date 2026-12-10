# Joint IV.3-B - Final RC automated acceptance receipt (2026-12-11)

Status: AUTOMATED PASS, 1839/1839 across 31/31 suites. IV.3-A package/Strict and visual sign-off accepted. General final manual sign-off received from the maintainer. Specific runtime evidence/limitations and publication authorization remain separate. This receipt does not lift the release gate.

## Exact RC baseline

All five release/v4.1.1-rc refs were re-read at review and matched the accepted RC identities. Target tModLoader 2026.10.3.1. Canonical DS blob 67a3b0aee5facbf20dff04a7ef18342e317512f7; publication contract blob eda79c98bc1e1f7be09966e964a3cc112c5fe96b.

| Repository | RC commit | Tracked files | Cases | Suites |
| --- | --- | ---: | ---: | ---: |
| MovementSpeedLimiter | 703cd8c89de9ba91596011feff080eb11ddcef6a | 108 | 113/113 | 3/3 |
| LiveModConfig | f3f7317cba9b11bffe34123e88a85a66e24df7a6 | 144 | 170/170 | 3/3 |
| OpacityTransparencyController (internal ProjectileEffectOpacity) | a361eba0339441985c22f493fda910f0f46ac08c | 117 | 125/125 | 3/3 |
| EquipmentVanitySwitch | d6719543731a7bb0ed30048638452e936bd4abff | 151 | 418/418 | 12/12 |
| SummonBuffManager | cc219b82944d819e78ec04a392689556d24c6b29 | 176 | 1013/1013 | 10/10 |

## Evidence and provenance

Raw private evidence remains external; these are non-private digests and scoped summaries.

- Core Freeze acceptance: 1839/1839, historical receipt on audit/joint-iii-core-freeze-20261210.
- Typography-R1 accepted evidence SHA256: 378afb4dfd453fcb7e72929164bb575029980546b7ab15ebf6fbfb55f3297af3.
- IV.3-A Round 2 evidence SHA256: 13820cd9d0c156071451c92ad5cd7742ddf9f01877bd5bc4545b94c7840f2d4d. Two actual builds of each mod, 10/10 packages accepted, ten localization source paths Strict EXACT, maintainer visual/load sign-off 8/8.
- IV.3-B R2 evidence SHA256: b5b90ab794905a28b17d851fec2d1455d2c16ebec5da864db9e14ec6ef0bbde2. Actual 1714/1714 across 28 suites for MSL/LMC/EVS/SBM; OTC stopped before tests on a temporary index blob mismatch, not a product test failure.
- IV.3-B R3 combined evidence SHA256: 04e4cb675526e35d355a80f0fd8a7e65db5fcc204ef04344cbf70743097f5cc8. R3 archive contains 11 entries including the byte-identical R2 archive (48 entries). R3 runner SHA256 65c3a85185a17537ab8336f61a33d2819018a5083613b643b0c8fd9dd59b8f52 matches delivered runner.
- R3 executes OTC only: 24/24 config lifecycle, 71/71 statistics/status/map, 18/18 global opacity, 12/12 normalizer. Index audit 117/117 with zero mismatches. No second application of text conversion in the temporary repository.
- 31/31 original suite log SHA256 and actual summary counts independently rechecked; carried R2 records match original except explicit provenance. 5/5 normalizer zero writes; 5/5 checker exit 0; 5/5 final gate exit 1 with only the expected candidate rejection. No new product changes or builds. The 696 tracked-file inventory is from the accepted RC evidence; R3 reports recovery and verification, not independent execution by the reviewer.
- Target SHA256 a77d5c150323acb3cf12dd13c5ce2b928eeced9b99768cd59f71a81a68027141; Cecil SHA256 831dca77470d85cb6ffbea3072daa7a3df5b7c9fcfd9c3f43674a9be99d4bfcf. Target reports agree between R2 and R3. Actual EVS native fixture log records MVID 8805824b-0d0b-4ae4-a8c3-1512ad3fe91c and 8+8+10 PASS.

## Exact accepted Round 2 package digests

| Package | SHA256 |
| --- | --- |
| MovementSpeedLimiter.tmod | 2cf369edaabfbc02199cd2a3b10dc28074fdd7f560ec8dfb00d8ab3da45ebe8b |
| LiveModConfig.tmod | aa3a369d5baea810552228a4e5da0efd66b59a9a9f1f70e06ea73b37a3649f72 |
| ProjectileEffectOpacity.tmod | f626ae7411a48a3b07465f2a2ca058d76e1bfcc8325a9fbb824853cc9c093a7e |
| EquipmentVanitySwitch.tmod | 2925df84499bb1ee3baa1c51cbbead4d86db5904c77e5282754b15e252fa9fa1 |
| SummonBuffManager.tmod | 3d492999eee68d7fe91e9fafaae7214971243bce40fae144ce33f59c07cc71c6 |

All five actual archived package bytes independently hashed and matched R2/R3 package reports and Round 2 receipt. No new compilation or runtime execution by reviewer.

## Manual and publication boundary

Maintainer reports completion of final manual acceptance without issues. Retain as general maintainer attestation, alongside IV.3-A 8/8 visual/load sign-off and historical III-F/R7 scope. Do not invent case-level measurements, old upgrade specifics or new runtime log evidence. Dedicated-server smoke is not separately evidenced: require actual result or explicit maintainer acceptance of an untested limitation under DS Section 9.2. EVS E.4 controlled Antisocial A/B quantitative and scenario-level evidence remains unconfirmed; earlier subjective gameplay equivalence and native fixture checks are not numerical parity. Owning docs/ats_parity_acceptance.md remains release-blocking until its scoped evidence is reviewed or a deliberate revised acceptance contract is reviewed and authorized; no silent waiver. General manual sign-off does not establish these specific results.

IV.3-B automated scope accepted. Preserve all five RC refs, package hashes, and final-mode blockers. No main merge, tag, GitHub Release, Workshop upload, or collection publication on the strength of this receipt alone. Subsequent publication requires documented final scope and maintainer authorization. EVS first, real Workshop ID, scoped SBM catalog/consumer and package verification, then remaining mods and collection. This audit branch contains only the receipt and must not be used as the tested RC source pin.
