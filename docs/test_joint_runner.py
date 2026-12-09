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
    def test_py(self):
        t={"kind":"unittest","count":12}
        self.assertTrue(test_result("Ran 12 tests in 0.1s\n\nOK\n",t))
        self.assertFalse(test_result("Ran 12 tests in 0.1s\n\nFAILED\n",t))
    def test_bytes(self):
        self.assertEqual(normalized(b"\xef\xbb\xbfa\r\n"),b"a\n")
        self.assertNotEqual(sha(b"a"),sha(b"a\n"))
        self.assertNotEqual(blob(b"a"),blob(b"a\n"))
if __name__=="__main__": unittest.main()
