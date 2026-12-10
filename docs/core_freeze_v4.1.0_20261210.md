# Joint III — Core Freeze baseline (2026-12-10)

Status: core implementation baseline frozen for Joint IV, based on audited III-F automated evidence and maintainer's scoped manual sign-off. Candidate version 4.1.0. Not a v4.1.1 package release, GitHub release, or Workshop publication.

## Exact accepted source identities

| Repository | Internal source identity | Tested commit on dev/v4.1.0 | Accepted automated cases |
|---|---|---|---:|
| MovementSpeedLimiter | MovementSpeedLimiter | 6b59df2c3962bf315a0f252d3d991be5461b0425 | 113/113 |
| LiveModConfig | LiveModConfig | b7836a9a9a2d5aa90fbecd6538f1156091643a5b | 170/170 |
| OpacityTransparencyController | ProjectileEffectOpacity | 7ec682576d9a27b52e5ce764fdedcfc6225d524a | 125/125 |
| SummonBuffManager | SummonBuffManager | 71e2dbdba88e0ccfecdfe9cd48c6b79df6f854db | 1013/1013 |
| EquipmentVanitySwitch | EquipmentVanitySwitch | f73869efdc86f2b4579e091df7d5f5e842e68330 | 418/418 |

All five remote refs verified identical to the tested commits at review. Canonical DS blob bf5a1e552604c883cf4e6bd21d1f5008b229817b; native section registry 598b9faed7bd6be014dffcdd158ab555526f224a; shared statistics rows ad5ac30f1b7da341b78a1c86550a9796f988ac37; all identical across five. Four status buff textures exactly match their native 30px icon_small assets. 203 statistics IDs and existing Icon v2 source identities retained.

## Evidence audit

The maintainer-supplied external archive is joint_v4_1_0_evidence_20261210_192235_iii_f.zip (106 files). Keep raw logs and snapshots external, as required by the validation contract; this receipt contains only non-private summaries and digests.

- Archive SHA256: 5695eb9f492e9e4169f95a1ccda691f09405498a5b9ab46a453c6f42c53a6bf0
- preflight.json SHA256: 9cbc834ae1d9a21d7ffe53f624bb63e19ef05df53f7cfe611daac0d46bff333e
- sync.json SHA256: e62ef4b909da0fe00bde0d5e3fe5c75cca2b365c5427cd7cb179b300c5a14f7e
- export1.json SHA256: f54c93472a0456d3ba84650c52c7801173f46f04fe38d7770d87b638d22edc41
- export2.json SHA256: 60a11fc13783e0a2b33de09936ee21bb43a50349595c63b0f8d1b9b5b491235a
- Manifest blob 8ebe923942c22512eb3223e9e79f8adaac5d610e; SHA256 5cbe0825e16972e5d3058326c094e2ab948dc44f94c0748f0a44967b9e2628fa. Independently reconstructed exact manifest bytes from accepted suite summaries and pinned metadata.
- Target SHA256 a77d5c150323acb3cf12dd13c5ce2b928eeced9b99768cd59f71a81a68027141; Cecil SHA256 831dca77470d85cb6ffbea3072daa7a3df5b7c9fcfd9c3f43674a9be99d4bfcf; observed native fixture MVID 8805824b-0d0b-4ae4-a8c3-1512ad3fe91c.

Independent review: ZIP CRC PASS; five clean preflight worktrees; 5/5 checkers; 31/31 accepted suite log hashes and actual summary counts; 1839/1839 with zero reported failures; native anchor fixture 8+8+10 PASS, zero compile warnings/errors. All four report identities agree. All 50 localization snapshots (five stages x ten paths) independently checked by byte equality, size, SHA256 and Git blob; ten raw paths exactly match the tested remote Git tree. All 15 preflight/export diff reports empty apart from stderr delimiter. Export2 links exact export1 digest and reports 10/10 strict, all EXACT. No localization adoption commit or external semantic review needed. The 11 LMC CS0649 and one EVS CS0219 warnings remain confined to test fixtures; no new product warning claim.

## Maintainer sign-off and review boundary

R7 historical acceptance: 1820/1820, 10/10 EXACT; maintainer reports three real multiplayer Calamity Legendary+Death Boss Rush runs, two with all five mods enabled, one of those at DragonLens 10x time acceleration, with stable combat/attributes/equipment and no crash or observed performance issue. This is historical qualitative performance evidence, not a numerical benchmark for III-F.

III-F maintainer explicitly marks all seven final validation items PASS: native precise keyboard input in all five mods; EVS standalone statistics and LMC read-only statistics; absence of empty rich-text labels; all 54 native Section icons; first native export; second native export; Strict 10/10 EXACT. These close the reported R7 manual polish defects. Maintainer also reports supplementary EVS screenshots. The uploaded archive does not include screenshot image files or complete actual game build logs; game interaction and the two real builds are maintainer attestations, not independently replayed here. No claim that each of the longer scenario-level checklists has a separate evidence record, nor that III-F repeated the entire R7 stress test. Preserve earlier manual evidence and scoped sign-off; record any still-unrun individual scenario honestly before stable publication.

## Joint IV hand-off

Do not advance the tested dev branches for this audit receipt. Keep the five exact commit identities as the accepted core baseline; no code, HJSON, assets, version, test budget or runner changes. This audit branch is documentation-only and must not be substituted for the tested runner HEAD. No main merge, release tag or public release performed.

Next: process real F12 originals (preserve original files, precise crops, bilingual names, no AI retouch or color adjustments); prepare final documentation and package metadata, then version 4.1.1 stable candidates and revalidate actual builds/packages. Preserve previously passed evidence; rerun affected checks if final changes require it. Publish EVS first, obtain its real Workshop ID, update/validate SBM catalog before SBM publication, then update existing mods and collection according to the agreed release sequence. Verify actual ID, dependencies, public metadata and release links before final approval. No invented ID or premature publication.
