#!/usr/bin/env python3
"""Joint candidate verification. No game launch, config writes, force push or package publication."""
import argparse
import datetime
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import tempfile
import xml.sax.saxutils as xml

from normalize_text import normalized

DOCS = Path(__file__).resolve().parent
MANIFEST = DOCS / "joint_release_manifest.json"
ENV = dict(os.environ, PYTHONDONTWRITEBYTECODE="1")

def require(ok, message):
    if not ok:
        raise RuntimeError(message)

def sha(data):
    return hashlib.sha256(data).hexdigest()

def blob(data):
    return hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()

def read_json(path):
    return json.loads(Path(path).read_text(encoding="utf-8"))

def save(path, obj):
    path = Path(path)
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(obj, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

def command(args, cwd=None, log=None, timeout=600, binary=False):
    proc = subprocess.run([str(a) for a in args], cwd=cwd, env=ENV, stdout=subprocess.PIPE,
                          stderr=subprocess.PIPE, timeout=timeout)
    if log:
        Path(log).parent.mkdir(parents=True, exist_ok=True)
        Path(log).write_bytes(proc.stdout + b"\n--- stderr ---\n" + proc.stderr)
    require(proc.returncode == 0, f"Command failed ({proc.returncode}): {args}; log={log}")
    return proc.stdout if binary else proc.stdout.decode("utf-8", errors="replace").strip()

def git(root, *args, binary=False, log=None):
    return command(["git", "-C", root, *args], binary=binary, log=log)

def status(root):
    raw = git(root, "status", "--porcelain=v1", "-z", "--untracked-files=all", binary=True)
    return [x.decode("utf-8", errors="strict") for x in raw.split(b"\0") if x]

def paths(spec):
    return [f"Localization/Config/{lang}_Mods.{spec['id']}.hjson" for lang in ("en-US", "zh-Hans")]

def allowed_dirty(entries, allowed):
    return all(x.startswith(" M ") and x[3:] in allowed for x in entries)

def clean_index_flags(entries):
    return all(entry.startswith("H ") for entry in entries)

def external_evidence(root, evidence):
    return evidence != root and root not in evidence.parents and evidence not in root.parents

def safe_file(root, relative):
    p = root / relative
    require(p.is_file() and not p.is_symlink() and p.resolve().is_relative_to(root),
            "Missing/unsafe file: " + str(p))
    return p

def remote_head(root, branch):
    result = git(root, "ls-remote", "--exit-code", "origin", "refs/heads/" + branch)
    parts = result.split()
    require(len(parts) == 2 and re.fullmatch(r"[0-9a-f]{40}", parts[0]), "Unexpected remote ref")
    return parts[0]

def safe_repo(root, spec):
    require(root.is_dir() and root.resolve() == root, "Missing/symlink repo: " + str(root))
    require(Path(git(root, "rev-parse", "--show-toplevel")).resolve() == root, "Wrong Git worktree")
    allowed = {f"https://github.com/AnakinHuang/{spec['repo']}{s}" for s in ("", ".git")}
    allowed |= {f"git@github.com:AnakinHuang/{spec['repo']}{s}" for s in ("", ".git")}
    allowed |= {f"ssh://git@github.com/AnakinHuang/{spec['repo']}{s}" for s in ("", ".git")}
    require(git(root, "remote", "get-url", "origin") in allowed and
            git(root, "remote", "get-url", "--push", "origin") in allowed, "Wrong origin identity")
    require(git(root, "branch", "--show-current") == spec["branch"], "Wrong/detached branch")
    flags = git(root, "ls-files", "-v", "-z", binary=True).decode("utf-8", errors="strict")
    require(clean_index_flags([entry for entry in flags.split("\0") if entry]), "Unexpected index flags (assume-unchanged, skip-worktree or unresolved index); inspect manually")
    for marker in ("MERGE_HEAD", "CHERRY_PICK_HEAD", "REVERT_HEAD", "rebase-merge", "rebase-apply", "sequencer"):
        location = Path(git(root, "rev-parse", "--git-path", marker))
        require(not (location if location.is_absolute() else root / location).exists(), "Git operation in progress: " + marker)

def target_identity(args, manifest):
    require(args.tml is not None and args.cecil is not None, "--tml directory and --cecil DLL required")
    target = (args.tml / "tModLoader.dll").resolve()
    cecil = args.cecil.resolve()
    require(target.is_file() and cecil.is_file(), "Target or Cecil missing")
    pins = manifest["target"]
    actual = {"target": str(target), "cecil": str(cecil), "sha256": sha(target.read_bytes()),
              "cecil_sha256": sha(cecil.read_bytes()), "mvid_expected": pins["mvid"]}
    require(actual["sha256"] == pins["sha256"] and actual["cecil_sha256"] == pins["cecil_sha256"],
            "Pinned native fixture target differs; do not bypass; review actual target first")
    return actual

def test_result(text, test):
    if test["kind"] == "unittest":
        return bool(re.search(r"(?m)^Ran " + str(test["count"]) + r" tests? in ", text) and re.search(r"(?m)^OK\s*$", text))
    if test["kind"] == "project":
        # The project owns its exact summary spelling. One historical EVS
        # suite emits a bare count; the other eight emit named summaries.
        # Require exactly one summary, the declared label and exact counts.
        actual = [(label or "", int(n), int(d), result) for label,n,d,result in
                  re.findall(r"(?m)^(?:([^\r\n]+?): )?(\d+)/(\d+) (PASS|FAIL)[ \t]*\r?$", text)]
        return (actual == [(test["summary_label"], test["count"], test["count"], "PASS")] and
                not re.search(r"(?m)^FAIL(?:[: \t]|\r?$)", text))
    actual = [(label, int(n), int(d)) for label,n,d in re.findall(r"(?m)^([^\r\n]+?): (\d+)/(\d+) PASS\s*$", text)]
    return actual == [(label,n,n) for label,n in test["sections"]]

def count(test):
    return test.get("count", sum(n for _,n in test.get("sections", [])))

def snapshot(root, spec, folder):
    record = {}
    for relative in paths(spec):
        data = safe_file(root, relative).read_bytes()
        p = folder / spec["id"] / relative
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_bytes(data)
        record[relative] = {"sha256": sha(data), "blob": blob(data), "bytes": len(data)}
    return record

def native_fixture(root, target, test, log):
    with tempfile.TemporaryDirectory(prefix="qol-evs-native-") as temp:
        p = Path(temp)
        for name in ("native_argument_layout_tests","native_functional_anchors_tests","native_armor_set_anchors_tests"):
            shutil.copyfile(root / "docs" / (name + ".cs.txt"), p / (name + ".cs"))
        shutil.copyfile(root / "Common/Vanity/NativeArgumentLayout.cs", p / "NativeArgumentLayout.cs")
        (p / "Probe.csproj").write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework></PropertyGroup><ItemGroup><Reference Include="Mono.Cecil"><HintPath>' +
            xml.escape(target["cecil"]) + '</HintPath></Reference></ItemGroup></Project>', encoding="utf-8")
        (p / "Program.cs").write_text('using System;\nusing Mono.Cecil;\ninternal static class Program { static int Main(string[] args) { using var a=AssemblyDefinition.ReadAssembly(args[0]); if(a.MainModule.Mvid!=new Guid("' +
            target["mvid_expected"] + '")) throw new InvalidOperationException("Target MVID mismatch"); Console.WriteLine("Target MVID: "+a.MainModule.Mvid); NativeArgumentLayoutTests.Run(a);NativeFunctionalAnchorsTests.Run(a);NativeArmorSetAnchorsTests.Run(a);return 0; }}', encoding="utf-8")
        command(["dotnet","build",p/"Probe.csproj","-c","Release","--ignore-failed-sources","-v:q"],log=log.with_suffix(".build.txt"))
        return command(["dotnet",p/"bin/Release/net8.0/Probe.dll",target["target"]],log=log)

def test_log_path(folder, index, test):
    # The native fixture path describes a set of source files, not a filename.
    # Use one explicit portable basename for both sync and publish verification.
    name = "native_anchor_fixtures" if test["kind"] == "native" else Path(test["path"]).name
    require(re.fullmatch(r"[A-Za-z0-9_.-]+", name) is not None and name not in (".", ".."),
            "Unsafe test log basename: " + name)
    return folder / (str(index) + "-" + name + ".txt")

def run_suite(root, target, test, log):
    if test["kind"] == "native":
        output = native_fixture(root, target, test, log)
    elif test["kind"] == "project":
        # EVS projects share a source directory; never share their build/restore
        # outputs or reuse artifacts from a previous validation attempt.
        with tempfile.TemporaryDirectory(prefix="qol-project-") as artifacts:
            command(["dotnet", "run", "--project", test["path"], "-c", "Release",
                     "--artifacts-path", artifacts, "--no-launch-profile"],
                    cwd=root, log=log)
        output = log.read_text(encoding="utf-8", errors="replace")
    else:
        command([sys.executable, test["path"]], cwd=root, log=log)
        output = log.read_text(encoding="utf-8", errors="replace")
    require(test_result(output, test), "Exact test result missing: " + str(log))

def collect_repo_tests(root, spec, target, folder, record, report, persist, verify):
    # Collect independent test failures without weakening candidate integrity.
    # verify is outside the catch: an identity/source change stops immediately.
    def failed(path, log, exc):
        entry = {"id": spec["id"], "path": path, "error": str(exc), "log": str(log)}
        if log.is_file():
            entry["log_sha256"] = sha(log.read_bytes())
        report["failures"].append(entry)
        print("TEST FAIL", spec["id"], path, ":", exc, flush=True)
        if log.is_file():
            lines = log.read_text(encoding="utf-8", errors="replace").splitlines()
            relevant = [line for line in lines if re.search(r"\b(?:FAIL|ERROR)\b", line, re.I)]
            for line in (relevant or lines[-10:])[:20]:
                print(line, flush=True)
        persist()

    caught = (RuntimeError, ValueError, OSError, subprocess.SubprocessError)
    verify()
    checker = folder / "checker.txt"
    try:
        command([sys.executable, "docs/check_release.py"], cwd=root, log=checker)
    except caught as exc:
        record["checker"] = "FAIL"
        failed("docs/check_release.py", checker, exc)
        verify()
        return
    record["checker"] = "PASS"
    print("CHECKER PASS", spec["id"], flush=True)
    persist()
    verify()
    for i, test in enumerate(spec["tests"]):
        log = test_log_path(folder, i, test)
        try:
            run_suite(root, target, test, log)
        except caught as exc:
            failed(test["path"], log, exc)
        else:
            n = count(test)
            report["passed"] += n
            record["tests"].append({"path": test["path"], "passed": n,
                                    "log_sha256": sha(log.read_bytes())})
            print("TEST PASS", spec["id"], test["path"], n, flush=True)
            persist()
        verify()

class Joint:
    def __init__(self,args):
        self.args=args
        self.manifest=read_json(MANIFEST)
        self.root=args.root.resolve()
        self.evidence=args.evidence.resolve()
        require(external_evidence(self.root,self.evidence),"Evidence must be outside ModSources and not its ancestor")
        self.evidence.mkdir(parents=True,exist_ok=True)
        self.runner=DOCS.parent
        require(self.runner == self.root/"SummonBuffManager","Use tracked SBM runner in this ModSources root")
        current_runner_head=git(self.runner,"rev-parse","HEAD")
        self.runner_head=current_runner_head
        if args.phase=="retry-push":
            require(args.receipt is not None,"--receipt required")
            self.runner_head=read_json(args.receipt)["identity"]["runner_head"]
            if current_runner_head!=self.runner_head:
                own_receipt=read_json(self.evidence/"SummonBuffManager.push.json")
                require(own_receipt["old"]==self.runner_head and own_receipt["head"]==current_runner_head and
                        git(self.runner,"rev-parse","HEAD^")==self.runner_head and
                        sorted(git(self.runner,"diff","--name-only",self.runner_head,current_runner_head).splitlines())==sorted(own_receipt["paths"]) and
                        all(x in paths({"id":"SummonBuffManager"}) for x in own_receipt["paths"]),"Runner HEAD no longer matches candidate")
        for p in ("docs/validate_joint_release.py","docs/joint_release_manifest.json"):
            require(safe_file(self.runner,p).read_bytes()==git(self.runner,"show",self.runner_head+":"+p,binary=True),"Runner/manifest differs from candidate")
        self.specs=self.manifest["repos"]
        require(self.manifest["status"]=="AUTHORED_NOT_EXECUTED" and self.manifest["candidate_version"]=="4.1.0" and len(self.specs)==5 and all(s["branch"]=="dev/v4.1.0" for s in self.specs), "Unexpected joint candidate manifest")
        self.manifest_hash=sha(MANIFEST.read_bytes())
        self.target=target_identity(args,self.manifest)
    def repo(self,spec): return self.root/spec["id"]
    def pin(self,spec): return self.runner_head if spec["head"]=="RUNNER_HEAD" else spec["head"]
    def identity(self): return {"manifest_sha256":self.manifest_hash,"runner_head":self.runner_head,"root":str(self.root),"target":self.target}
    def evidence_report(self,path):
        r=read_json(path)
        require(r["identity"]==self.identity(),"Evidence identity differs")
        return r
    def preflight(self):
        require(not (self.evidence/"preflight.json").exists() and not (self.evidence/"preflight-local").exists(), "Use a new evidence directory; preserve prior preflight")
        report={"identity":self.identity(),"repos":{},"status":"REVIEW_REQUIRED"}
        for spec in self.specs:
            root=self.repo(spec)
            safe_repo(root,spec)
            pin=self.pin(spec)
            remote=remote_head(root,spec["branch"])
            require(remote==pin,"Remote candidate changed: "+spec["id"])
            head=git(root,"rev-parse","HEAD")
            entries=status(root)
            local=snapshot(root,spec,self.evidence/"preflight-local")
            git(root,"diff","--binary","HEAD","--",log=self.evidence/"preflight-local"/(spec["id"]+".diff.txt"))
            # fetch only updates Git refs, never working files.
            git(root,"fetch","--no-tags","origin",spec["branch"])
            require(git(root,"rev-parse","FETCH_HEAD")==pin,"Remote changed during fetch")
            command(["git","-C",root,"merge-base","--is-ancestor",head,pin])
            equivalent=allowed_dirty(entries,paths(spec))
            if equivalent:
                for rel in paths(spec):
                    try: equivalent &= normalized(safe_file(root,rel).read_bytes())==git(root,"show","HEAD:"+rel,binary=True)
                    except (ValueError,UnicodeError): equivalent=False
            report["repos"][spec["id"]]={"head":head,"pin":pin,"status":entries,"local":local,"byte_equivalent_only":equivalent}
            save(self.evidence/"preflight.json",report)
        report["status"]="READY_FOR_REVIEW" if all(r["byte_equivalent_only"] for r in report["repos"].values()) else "BLOCKED_UNKNOWN_CHANGES"
        save(self.evidence/"preflight.json",report)
        print(report["status"],self.evidence/"preflight.json")
    def sync(self):
        require(self.args.reviewed_preflight is not None,"--reviewed-preflight required")
        pre=self.evidence_report(self.args.reviewed_preflight)
        require(pre["status"]=="READY_FOR_REVIEW","Preflight blocked; preserve and resolve differences")
        require(not (self.evidence/"sync.json").exists(), "Use a new evidence directory; preserve prior sync")
        expected=sum(count(t) for spec in self.specs for t in spec["tests"])
        report={"identity":self.identity(),"repos":{},"status":"RUNNING","passed":0,
                "expected":expected,"failures":[]}
        # Revalidate all before changing any source.
        for spec in self.specs:
            root=self.repo(spec); safe_repo(root,spec); r=pre["repos"][spec["id"]]
            require(git(root,"rev-parse","HEAD")==r["head"] and status(root)==r["status"] and
                    remote_head(root,spec["branch"])==r["pin"]==self.pin(spec),"Preflight became stale")
            require(snapshot(root,spec,self.evidence/"sync-review")==r["local"],"Localization changed after review")
            require(not r["status"] or self.args.confirm_reviewed_localization,"Explicit byte-only normalization approval needed")
        for spec in self.specs:
            root=self.repo(spec); r=pre["repos"][spec["id"]]
            for entry in r["status"]:
                rel=entry[3:]; p=safe_file(root,rel); original=git(root,"show","HEAD:"+rel,binary=True)
                require(normalized(p.read_bytes())==original,"Unknown local edit; stop")
                p.write_bytes(original)
            require(not status(root),"Working tree not clean")
            git(root,"fetch","--no-tags","origin",spec["branch"])
            require(git(root,"rev-parse","FETCH_HEAD")==self.pin(spec),"Remote changed")
            git(root,"merge","--ff-only",self.pin(spec))
            require(git(root,"rev-parse","HEAD")==self.pin(spec) and not status(root),"Sync identity failure")
            require(blob(safe_file(root,"docs/development_standard.md").read_bytes())==self.manifest["ds"] and
                    blob(safe_file(root,"Common/UI/StatisticsRows.cs").read_bytes())==self.manifest["shared_rows"],"Shared source pin mismatch")
            build=dict(line.split(" = ",1) for line in safe_file(root,"build.txt").read_text(encoding="utf-8").splitlines() if " = " in line)
            require(build.get("version")==self.manifest["candidate_version"], "Wrong build version")
            baseline=snapshot(root,spec,self.evidence/"before-build")
            record={"head":self.pin(spec),"baseline":baseline,"tests":[]}
            report["repos"][spec["id"]]=record
            save(self.evidence/"sync.json",report)
        # All five baselines and candidate identities are established before tests.
        def persist(): save(self.evidence/"sync.json",report)
        for spec in self.specs:
            root=self.repo(spec); record=report["repos"][spec["id"]]
            def verify():
                safe_repo(root,spec)
                require(not status(root) and git(root,"rev-parse","HEAD")==record["head"],
                        "Test changed source or identity: "+spec["id"])
            collect_repo_tests(root,spec,self.target,self.evidence/"tests"/spec["id"],
                               record,report,persist,verify)
            require(remote_head(root,spec["branch"])==record["head"],"Remote candidate changed during testing")
        if report["failures"] or report["passed"]!=expected:
            report["status"]="BLOCKED";persist()
            raise RuntimeError(f"Automated validation incomplete: {report['passed']}/{expected}; "
                               f"{len(report['failures'])} failed suites/checkers; report={self.evidence/'sync.json'}")
        report["status"]="PASS";persist()
        print("AUTOMATED PASS",report["passed"],"; target game Build + Reload/manual acceptance still required")
    def export(self):
        sync=self.evidence_report(self.evidence/"sync.json")
        require(sync["status"]=="PASS","No successful sync")
        previous=self.evidence_report(self.args.previous_export) if self.args.previous_export else None
        require(previous is None or (previous["status"]=="EXPORTED" and previous.get("previous_export_sha256") is None and
                self.args.previous_export.resolve()==self.evidence/"export1.json"),"Invalid first export")
        stage="after-build-2" if previous else "after-build-1"
        report={"identity":self.identity(),"status":"EXPORTED","repos":{},"strict":0}
        for spec in self.specs:
            root=self.repo(spec); safe_repo(root,spec)
            old=sync["repos"][spec["id"]]; require(git(root,"rev-parse","HEAD")==old["head"] and remote_head(root,spec["branch"])==old["head"],"Build source changed")
            entries=status(root)
            require(allowed_dirty(entries,paths(spec)),"Unrelated or staged changes; review, no publication")
            after=snapshot(root,spec,self.evidence/stage)
            changes={}
            for rel,info in after.items():
                before=old["baseline"][rel]
                data=safe_file(root,rel).read_bytes()
                original=(self.evidence/"before-build"/spec["id"]/rel).read_bytes()
                require(sha(original)==before["sha256"],"Evidence baseline corrupted")
                try: equivalent=normalized(data)==normalized(original)
                except (ValueError,UnicodeError): equivalent=False
                classification="EXACT" if info["sha256"]==before["sha256"] else "BYTE_NORMALIZATION_ONLY" if equivalent else "SEMANTIC_REVIEW_REQUIRED"
                stable=previous is not None and previous["repos"][spec["id"]]["after"][rel]==info
                report["strict"]+=int(stable)
                changes[rel]={"classification":classification,"strict":stable,"before":before,"after":info}
            git(root,"diff","--binary","HEAD","--",log=self.evidence/stage/(spec["id"]+".diff.txt"))
            report["repos"][spec["id"]]={"head":old["head"],"after":after,"changes":changes}
        if self.args.build_log:
            source=self.args.build_log.resolve()
            require(source.is_file(),"Explicit build log missing")
            shutil.copyfile(source,self.evidence/stage/"build-log.txt")
            report["build_log_sha256"]=sha(source.read_bytes())
        report["previous_export_sha256"]=sha(self.args.previous_export.read_bytes()) if previous else None
        save(self.evidence/("export2.json" if previous else "export1.json"),report)
        print("Native raw idempotence",report["strict"],"/10 (two actual builds must be attested); semantic review is separate")
    def publish(self):
        require(self.args.build_pass and self.args.manual_pass and self.args.confirm_reviewed_localization,
                "Explicit build, manual and localization attestations required")
        sync=self.evidence_report(self.evidence/"sync.json")
        require(sync["status"]=="PASS","Automated acceptance missing")
        for spec in self.specs:
            records=sync["repos"][spec["id"]]["tests"]
            require(len(records)==len(spec["tests"]),"Incomplete test evidence")
            for i,test in enumerate(spec["tests"]):
                log=test_log_path(self.evidence/"tests"/spec["id"], i, test)
                require(records[i]["path"]==test["path"] and records[i]["passed"]==count(test) and
                        sha(log.read_bytes())==records[i]["log_sha256"],"Test evidence changed")
        r=self.evidence_report(self.evidence/"export2.json")
        require(r["strict"]==10 and r["previous_export_sha256"]==sha((self.evidence/"export1.json").read_bytes()),"Two exact native output snapshots required")
        review=read_json(self.args.semantic_review) if self.args.semantic_review else {}
        # Evidence is an explicit external semantic review, not an in-run HJSON parser.
        if review:
            require(review.get("export_sha256")==sha((self.evidence/"export2.json").read_bytes()) and review.get("target_sha256")==self.target["sha256"],"Semantic review identity mismatch")
        for spec in self.specs:
            root=self.repo(spec); safe_repo(root,spec); rec=r["repos"][spec["id"]]
            require(git(root,"rev-parse","HEAD")==rec["head"] and remote_head(root,spec["branch"])==rec["head"],"Candidate changed")
            require(allowed_dirty(status(root),paths(spec)) and snapshot(root,spec,self.evidence/"publish-review")==rec["after"],"Export stale")
            for rel,change in rec["changes"].items():
                if change["classification"]=="SEMANTIC_REVIEW_REQUIRED":
                    entry=review.get("files",{}).get(spec["id"]+"/"+rel,{})
                    require(entry.get("before_sha256")==change["before"]["sha256"] and entry.get("after_sha256")==change["after"]["sha256"] and entry.get("complete_effective_maps_equal") is True and entry.get("collision_free") is True and entry.get("target_compatible_parser") and entry.get("reviewed_by"),"External verified semantic comparator/review required: "+rel)
        # Commit all reviewed localizations before pushing any repository.
        # Each commit gets its own recovery receipt; remote updates are not atomic.
        receipts=[]
        for spec in self.specs:
            root=self.repo(spec); rec=r["repos"][spec["id"]]; old=rec["head"]
            for rel in paths(spec):
                p=safe_file(root,rel); p.write_bytes(normalized(p.read_bytes()))
            dirty=status(root); require(allowed_dirty(dirty,paths(spec)),"Unexpected edits")
            command([sys.executable,"docs/check_release.py"],cwd=root,log=self.evidence/"publish-review"/(spec["id"]+".checker.txt"))
            selected=[x[3:] for x in dirty]
            if not selected: continue
            git(root,"add","--",*selected)
            require(sorted(git(root,"diff","--cached","--name-only").splitlines())==sorted(selected),"Unexpected staged path")
            git(root,"commit","-m","chore: adopt reviewed native localization")
            head=git(root,"rev-parse","HEAD")
            hashes={rel:sha(git(root,"show",head+":"+rel,binary=True)) for rel in selected}
            receipt={"identity":self.identity(),"id":spec["id"],"old":old,"head":head,"paths":selected,"file_sha256":hashes,"status":"PENDING_PUSH"}
            receipt_path=self.evidence/(spec["id"]+".push.json")
            save(receipt_path,receipt)
            receipts.append((spec,receipt,receipt_path))
        for spec,receipt,receipt_path in receipts:
            self.push(spec,receipt,receipt_path)
        print("Reviewed localization synchronization complete; final package/Workshop release is separate")
    def push(self,spec,receipt,path):
        root=self.repo(spec); safe_repo(root,spec)
        require(git(root,"rev-parse","HEAD")==receipt["head"] and not status(root),"Receipt local HEAD/working tree mismatch")
        require(git(root,"rev-parse","HEAD^")==receipt["old"] and sorted(git(root,"diff","--name-only",receipt["old"],receipt["head"]).splitlines())==sorted(receipt["paths"]) and all(p in paths(spec) for p in receipt["paths"]),"Receipt commit scope mismatch")
        require(all(sha(git(root,"show",receipt["head"]+":"+rel,binary=True))==receipt["file_sha256"][rel] for rel in receipt["paths"]),"Receipt blob differs")
        remote=remote_head(root,spec["branch"])
        require(remote in (receipt["old"],receipt["head"]),"Remote diverged; do not force")
        if remote!=receipt["head"]:
            git(root,"push","origin",receipt["head"]+":refs/heads/"+spec["branch"],log=path.with_suffix(".log.txt"))
        require(remote_head(root,spec["branch"])==receipt["head"],"Push remote verification failed")
        receipt["status"]="PUSHED";save(path,receipt)
    def retry(self):
        require(self.args.receipt is not None,"--receipt required")
        r=self.evidence_report(self.args.receipt)
        require(r["status"] in ("PENDING_PUSH","PUSHED"),"Invalid receipt")
        spec=next(s for s in self.specs if s["id"]==r["id"])
        self.push(spec,r,self.args.receipt)

def main():
    p=argparse.ArgumentParser()
    p.add_argument("phase",choices=["review-preflight","sync","export","publish","retry-push"])
    p.add_argument("--root",type=Path,default=DOCS.parent.parent)
    p.add_argument("--evidence",type=Path,required=True)
    p.add_argument("--tml",type=Path,required=True)
    p.add_argument("--cecil",type=Path,required=True)
    p.add_argument("--reviewed-preflight",type=Path)
    p.add_argument("--previous-export",type=Path)
    p.add_argument("--semantic-review",type=Path)
    p.add_argument("--receipt",type=Path)
    p.add_argument("--build-log",type=Path)
    p.add_argument("--confirm-reviewed-localization",action="store_true")
    p.add_argument("--build-pass",action="store_true")
    p.add_argument("--manual-pass",action="store_true")
    args=p.parse_args()
    j=Joint(args)
    {"review-preflight":j.preflight,"sync":j.sync,"export":j.export,"publish":j.publish,"retry-push":j.retry}[args.phase]()

if __name__=="__main__":
    try: main()
    except (RuntimeError,ValueError,OSError,subprocess.SubprocessError) as exc:
        print("BLOCKED:",exc,file=sys.stderr)
        sys.exit(1)
