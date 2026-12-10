# Joint III — test-summary contract correction r4

The maintainer's R3 sync reached EVS project 0 (VanitySlotPolicyTests.csproj) and stopped at the exact-result matcher, not at subprocess failure. This implies successful process exit, not independently reviewed 77/77 evidence. Earlier suites were accepted by that run's runner before this point (expected 1410 cases); retain the actual old logs and report for confirmation. No claim of full R3 acceptance.

Read all nine EVS project source files and csproj files at the unchanged candidate d30bf89842dba6044898db09d6aad8c557b147cd. The historical vanity fixture emits a bare "77/77 PASS"; all eight other project fixtures have named summaries. All nine declared counts match the authored Check call counts (77/54/26/12/31/78/41/31/18), and the three native fixture output labels match their 8/8/10 manifest sections. The two EVS Python suites retain 12/4 methods.

Pin each project's actual summary_label explicitly in the manifest (empty only for the vanity fixture). Match exactly one summary of the declared label, exact passed and total count, PASS result, and reject explicit per-case failure lines or duplicate summaries. Continue requiring successful subprocess exit. Keep other result formats unchanged. Expand the existing runner test_sections method with nine project-format positive and negative subtests, without changing the 12-method runner budget or total 1820 expected cases. No EVS runtime or fixture changes.

Only SBM runner, manifest, runner tests and this review change. Preserve all previous evidence; a new reviewed candidate and fresh evidence directory are required. R4 must execute the full joint sync and native fixture on the actual target before acceptance. No target build or manual approval claimed.
