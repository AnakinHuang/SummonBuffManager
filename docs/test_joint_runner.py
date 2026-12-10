"""Pure runner boundary checks; actual Git, SDK and native evidence remain separate."""
import unittest
from pathlib import Path
from validate_joint_release import allowed_dirty, clean_index_flags, external_evidence, test_result, count, normalized, blob, sha
class RunnerTests(unittest.TestCase):
    def test_clean(self): self.assertTrue(allowed_dirty([],["a"]))
    def test_allowed(self): self.assertTrue(allowed_dirty([" M a"],["a"]))
    def test_staged(self):
        self.assertFalse(allowed_dirty(["M  a"],["a"]))
        self.assertTrue(clean_index_flags(["H a", "H b"]))
        for flag in ("h", "S", "s", "M"):
            self.assertFalse(clean_index_flags([flag + " a"]))
    def test_unrelated(self): self.assertFalse(allowed_dirty([" M b"],["a"]))
    def test_untracked(self): self.assertFalse(allowed_dirty(["?? a"],["a"]))
    def test_rename(self): self.assertFalse(allowed_dirty(["R  a","b"],["a"]))
    def test_evidence(self): self.assertTrue(external_evidence(Path("/a/mods"),Path("/a/evidence")))
    def test_evidence_inside(self): self.assertFalse(external_evidence(Path("/a/mods"),Path("/a/mods/log")))
    def test_evidence_ancestor(self): self.assertFalse(external_evidence(Path("/a/mods"),Path("/a")))
    def test_sections(self):
        t={"kind":"script","sections":[["One",2],["Two",3]]}
        self.assertTrue(test_result("One: 2/2 PASS\nTwo: 3/3 PASS\n",t))
        self.assertFalse(test_result("One: 2/2 PASS\nTwo: 2/3 PASS\n",t))
        self.assertFalse(test_result("Two: 3/3 PASS\nOne: 2/2 PASS\n",t))
        self.assertEqual(count(t),5)
        # All nine EVS project summaries, including the intentionally bare
        # VanitySlotPolicyTests output. No extra test-method budget.
        projects = (
            ("", 77),
            ("Functional accessory policy", 54),
            ("Accessory execution", 26),
            ("Accessory occupancy", 12),
            ("Functional armor policy and piece execution", 31),
            ("Armor set replay and tooltip policy", 78),
            ("Equipment observation / status / HUD policy", 41),
            ("Accessory tooltip policy", 31),
            ("Full Functionality runtime", 18),
        )
        for label, n in projects:
            with self.subTest(label=label, n=n):
                p = {"kind": "project", "count": n, "summary_label": label}
                prefix = label + ": " if label else ""
                good = f"{prefix}{n}/{n} PASS"
                self.assertTrue(test_result("PASS individual case\n" + good + "\n--- stderr ---\n", p))
                self.assertTrue(test_result(good + "\r\n", p))
                self.assertFalse(test_result(f"{prefix}{n-1}/{n} PASS", p))
                self.assertFalse(test_result(f"{prefix}{n+1}/{n+1} PASS", p))
                self.assertFalse(test_result(f"Wrong label: {n}/{n} PASS", p))
                self.assertFalse(test_result(good + "\n" + good, p))
                self.assertFalse(test_result(good + "\nFAIL: individual case", p))
                self.assertFalse(test_result(good + f"\n{prefix}{n}/{n} FAIL", p))
                self.assertFalse(test_result(good.replace("PASS", "FAIL"), p))
                if label:
                    self.assertFalse(test_result(f"{n}/{n} PASS", p))
                else:
                    self.assertFalse(test_result(f"Vanity slot policy: {n}/{n} PASS", p))
                self.assertEqual(count(p), n)
    def test_py(self):
        t={"kind":"unittest","count":12}
        self.assertTrue(test_result("Ran 12 tests in 0.1s\n\nOK\n",t))
        self.assertFalse(test_result("Ran 12 tests in 0.1s\n\nFAILED\n",t))
    def test_bytes(self):
        self.assertEqual(normalized(b"\xef\xbb\xbfa\r\n"),b"a\n")
        self.assertNotEqual(sha(b"a"),sha(b"a\n"))
        self.assertNotEqual(blob(b"a"),blob(b"a\n"))
if __name__=="__main__": unittest.main()
