"""Regression tests for the exact offline analyzer used on old ENTRY exports."""
import unittest
from analyze_summon_trace import analyze, read_traces, Trace


def buff(sample, key="M/B", type_id=1, before=0, after=1):
    return dict(sample=str(sample), kind="buff", key=key, type=str(type_id),
                before=str(before), after=str(after))


def projectile(sample, key="M/P", type_id=2, weight="1", invalid=0,
               minion=True, sentry=False, before=0, after=1):
    return dict(sample=str(sample), kind="projectile", key=key, type=str(type_id),
                before=str(before), after=str(after), minion=str(minion), sentry=str(sentry),
                weightAfter=str(weight), invalid=str(invalid))


def trace(*rows, samples=30, dropped=0, footer=True):
    records = [dict(sample="1", kind="slots", baseline="True")]
    records.extend(sorted(rows, key=lambda r: int(r["sample"])))
    header = dict(reason="window-complete", samples=str(samples), rows=str(len(records)),
                  dropped=str(dropped), schema="III-B.4a-entry")
    return Trace("1", header, records, dict(header) if footer else {})


class TraceTests(unittest.TestCase):
    def test_same_sample(self):
        self.assertEqual(analyze(trace(buff(5), projectile(5)))[1][0][2], "single-isolated")

    def test_both_directions(self):
        self.assertEqual(analyze(trace(buff(5), projectile(7)))[1][0][3], [(5, 7)])
        self.assertEqual(analyze(trace(buff(7), projectile(5)))[1][0][3], [(7, 5)])

    def test_baseline_excluded(self):
        self.assertEqual(analyze(trace(buff(1), projectile(1)))[1], [])

    def test_ambiguous_cluster(self):
        _, rows, counts, examples = analyze(trace(buff(5), projectile(5), projectile(7, "M/Q", 3)))
        self.assertFalse(rows)
        self.assertEqual(counts["ambiguous"], 1)
        self.assertEqual(len(examples[0]), 3)

    def test_adjacent_burst_not_split(self):
        self.assertFalse(analyze(trace(buff(5), projectile(7), buff(9, "M/C", 3)))[1])

    def test_zero_sentry_nonminion_ignored(self):
        _, rows, _, _ = analyze(trace(buff(5), projectile(5), projectile(5, "M/Q", 3, weight="0"),
                                   projectile(5, "M/R", 4, sentry=True),
                                   projectile(5, "M/S", 5, minion=False)))
        self.assertEqual(len(rows), 1)

    def test_invalid_blocks(self):
        self.assertFalse(analyze(trace(buff(5), projectile(5), projectile(5, "M/Q", 3, invalid=1)))[1])

    def test_repeated_and_conflict(self):
        # Explicit removal between independent starts.
        removal = [buff(10, before=1, after=0), projectile(10, before=1, after=0)]
        repeated = trace(buff(5), projectile(5), *removal, buff(15), projectile(15))
        self.assertEqual(analyze(repeated)[1][0][2], "repeated-isolated")
        conflict = trace(buff(5), projectile(5), *removal, buff(15), projectile(15, "M/Q", 3))
        self.assertEqual({row[2] for row in analyze(conflict)[1]}, {"conflicted"})

    def test_edge_windows(self):
        self.assertFalse(analyze(trace(buff(2), projectile(2), buff(29, "M/C", 3),
                                       projectile(29, "M/Q", 4)))[1])

    def test_dropped_or_incomplete_rejected(self):
        for bad in (trace(buff(5), dropped=1), trace(buff(5), footer=False)):
            with self.assertRaises(ValueError):
                analyze(bad)

    def test_type_reuse_and_duplicate_rejected(self):
        for bad in (trace(buff(5), buff(6, "M/C")), trace(buff(5), buff(5))):
            with self.assertRaises(ValueError):
                analyze(bad)

    def test_continuity_rejected(self):
        with self.assertRaisesRegex(ValueError, "continuity"):
            analyze(trace(buff(5), buff(15), projectile(15)))

    def test_repeated_trace_ids_not_merged(self):
        prefix = "[SBM][HUD][ENTRY] trace=1 "
        def lines_for(t):
            encode = lambda d: " ".join(f"{k}={v}" for k, v in d.items())
            return [prefix + encode(t.header), *[prefix + encode(r) for r in t.rows],
                    prefix + "result=complete " + encode({k:v for k,v in t.footer.items() if k != "schema"})]
        sessions = list(read_traces(lines_for(trace(buff(5), projectile(5))) * 2))
        self.assertEqual(len(sessions), 2)
        self.assertTrue(all(analyze(s)[1][0][2] == "single-isolated" for s in sessions))


if __name__ == "__main__":
    unittest.main(verbosity=2)
