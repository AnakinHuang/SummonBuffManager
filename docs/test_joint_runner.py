"""Pure runner boundary checks; actual Git, SDK and native evidence remain separate."""
import unittest
from unittest.mock import patch
from tempfile import TemporaryDirectory
from pathlib import Path
import validate_joint_release as runner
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
        # Independent failures must not hide later suites. A dirty/changed
        # identity must still abort rather than enter the failure collector.
        spec = {"id": "EVS", "tests": [
            {"kind": "project", "path": "first.csproj", "count": 1, "summary_label": ""},
            {"kind": "project", "path": "second.csproj", "count": 2, "summary_label": "Second"}]}
        with TemporaryDirectory() as temp:
            folder = Path(temp)
            def fake_command(args, cwd, log):
                log.write_bytes(b"checker passed\n")
            def fake_suite(root, target, test, log):
                log.write_bytes(b"fixture output\n")
                if test["path"] == "first.csproj": raise RuntimeError("fixture failure")
            record, report = {"tests": []}, {"passed": 0, "failures": []}
            with patch.object(runner, "command", side_effect=fake_command), \
                 patch.object(runner, "run_suite", side_effect=fake_suite) as suite, \
                 patch("builtins.print"):
                runner.collect_repo_tests(folder, spec, {}, folder, record, report,
                                          lambda: None, lambda: None)
                self.assertEqual(suite.call_count, 2)
                self.assertEqual(report["passed"], 2)
                self.assertEqual(len(report["failures"]), 1)
                self.assertEqual(record["tests"][0]["path"], "second.csproj")
                self.assertEqual(record["checker"], "PASS")
                with self.assertRaisesRegex(RuntimeError, "identity changed"):
                    runner.collect_repo_tests(folder, spec, {}, folder, {"tests":[]},
                                              {"passed":0,"failures":[]}, lambda:None,
                                              lambda: (_ for _ in ()).throw(RuntimeError("identity changed")))
                self.assertEqual(suite.call_count, 2)
            with patch.object(runner, "command", side_effect=RuntimeError("bad checker")), \
                 patch.object(runner, "run_suite") as suite, patch("builtins.print"):
                record, report = {"tests":[]}, {"passed":0,"failures":[]}
                runner.collect_repo_tests(folder,spec,{},folder,record,report,lambda:None,lambda:None)
                suite.assert_not_called()
                self.assertEqual(record["checker"], "FAIL")
                self.assertEqual(len(report["failures"]), 1)
            locations = []
            def project_command(args, cwd, log):
                artifacts = Path(args[args.index("--artifacts-path")+1])
                self.assertTrue(artifacts.is_dir())
                locations.append(artifacts)
                log.write_bytes(b"1/1 PASS\n")
            with patch.object(runner,"command",side_effect=project_command):
                runner.run_suite(folder,{},spec["tests"][0],folder/"project.txt")
                runner.run_suite(folder,{},spec["tests"][0],folder/"project.txt")
            self.assertNotEqual(locations[0],locations[1])
            self.assertTrue(all(not p.exists() for p in locations))
        # Native manifest patterns are logical source descriptors, not paths
        # that Windows permits on disk. Sync and publish must agree.
        from pathlib import PureWindowsPath
        native = {"kind": "native", "path": "docs/native_*_tests.cs.txt",
                  "sections": [["Native argument layout", 8],
                               ["Native functional anchors", 8],
                               ["Native armor set anchors", 10]]}
        folder = Path("evidence") / "tests" / "EquipmentVanitySwitch"
        log = runner.test_log_path(folder, 11, native)
        self.assertEqual(log.name, "11-native_anchor_fixtures.txt")
        self.assertEqual(log.with_suffix(".build.txt").name,
                         "11-native_anchor_fixtures.build.txt")
        self.assertNotRegex(PureWindowsPath(log.name).name, r'[<>:"/\\|?*]')
        self.assertEqual(runner.test_log_path(folder, 2, spec["tests"][0]).name,
                         "2-first.csproj.txt")
        with self.assertRaisesRegex(RuntimeError, "Unsafe test log basename"):
            runner.test_log_path(folder, 0, {"kind":"project","path":"docs/bad*.csproj"})
        with TemporaryDirectory() as temp:
            dest = runner.test_log_path(Path(temp), 11, native)
            output = "Native argument layout: 8/8 PASS\nNative functional anchors: 8/8 PASS\nNative armor set anchors: 10/10 PASS\n"
            def fake_native(root, target, test, log):
                self.assertEqual(log, dest)
                log.with_suffix(".build.txt").write_bytes(b"build log\n")
                log.write_text(output, encoding="utf-8")
                return output
            with patch.object(runner,"native_fixture",side_effect=fake_native):
                runner.run_suite(Path(temp),{},native,dest)
            self.assertTrue(dest.with_suffix(".build.txt").is_file())
            self.assertEqual(runner.test_log_path(Path(temp),11,native).read_text(encoding="utf-8"), output)
            self.assertEqual(count(native),26)
    def test_py(self):
        t={"kind":"unittest","count":12}
        self.assertTrue(test_result("Ran 12 tests in 0.1s\n\nOK\n",t))
        self.assertFalse(test_result("Ran 12 tests in 0.1s\n\nFAILED\n",t))
    def test_bytes(self):
        self.assertEqual(normalized(b"\xef\xbb\xbfa\r\n"),b"a\n")
        self.assertNotEqual(sha(b"a"),sha(b"a\n"))
        self.assertNotEqual(blob(b"a"),blob(b"a\n"))
if __name__=="__main__": unittest.main()
