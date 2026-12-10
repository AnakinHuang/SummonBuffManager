from pathlib import Path
import hashlib, json, os, runpy, subprocess, sys

OLD_HASH = 'ddec424f27964fb41e1c3202111c3eaf3c07736d1e1589d1ded1bc1b82636472'
NEW_HASH = '71fe97828808fe3dd544ca1213be83c139088a409aa03f85b1442a6499c33e5d'
PAIRS = (
    ('d9ab93136d5ff7861db5bed1cdc8f69de7c08b6e', '5d15dec29ba9b65ca28c745c613f8521a3789ce8'),
    ('44e824cf6998920cee39a11a20c378c6388d0d88', '96627359c2990f14cdbb88909e7f890b38b08f37'),
    ('33679feddcc5b5faaf522ca04f2c6a4b67cb6d20', '9308ad28175d03b5815f1d2c1c695e166b5e91fd'),
)
CHANGES = {
    'SummonBuffManager': {'docs/validate_joint_release.py', 'docs/joint_release_manifest.json', 'docs/test_joint_runner.py', 'docs/review_joint_runner_r4.md'},
}

def require(ok, msg):
    if not ok: raise RuntimeError(msg)

def sha(b): return hashlib.sha256(b).hexdigest()

def refresh_wrapper(current):
    current = current.resolve(strict=True)
    data = current.read_bytes()
    require(sha(data) == OLD_HASH, 'Original R3 runner SHA256 differs: ' + str(current))
    for a,b in PAIRS:
        require(data.count(a.encode()) == 1, 'Unexpected R3 pin: ' + a)
        data = data.replace(a.encode(), b.encode())
    require(sha(data) == NEW_HASH, 'R4 SHA256 differs')
    dst = current.with_name('joint_validation_v4_1_0_icon_v2_r4.py')
    compile(data, str(dst), 'exec')
    if dst.exists(): require(dst.read_bytes() == data, 'Existing R4 differs; preserve it')
    else:
        with dst.open('xb') as f: f.write(data)
    print('RUNNER R4 VERIFIED:', dst, flush=True)
    return current,dst

def sync_candidates(root, old, new):
    git = new['git']
    previous = {s[0]: s for s in old['SPECS']}
    pending = []
    # Verify all current worktrees and all remote pins before any merge.
    for s in new['SPECS']:
        name, p = s[0],root/s[0]
        h = git(p,'rev-parse','HEAD')
        if h == s[2]: new['verify_checkout'](p,s)
        else:
            require(name in CHANGES and h == previous[name][2], 'Unexpected old HEAD: '+name)
            old['verify_checkout'](p,previous[name])
            pending.append(s)
        require(git(p,'ls-remote','--exit-code','origin','refs/heads/'+new['BRANCH']).split() == [s[2],'refs/heads/'+new['BRANCH']], 'Remote candidate differs: '+name)
    for s in pending:
        name,p=s[0],root/s[0]
        before=previous[name][2]
        git(p,'fetch','--no-tags','origin',new['BRANCH'])
        require(git(p,'rev-parse','FETCH_HEAD')==s[2], 'Fetch pin differs: '+name)
        git(p,'merge-base','--is-ancestor',before,s[2])
        require(git(p,'rev-list','--count',before+'..'+s[2])=='1', 'Unexpected commit count: '+name)
        require(set(git(p,'diff','--name-only',before,s[2]).splitlines())==CHANGES[name], 'Unexpected change scope: '+name)
    for s in pending:
        p=root/s[0]
        old['verify_checkout'](p,previous[s[0]])
        git(p,'merge','--ff-only',s[2])
    for s in new['SPECS']: new['verify_checkout'](root/s[0],s)
    new['tracked_runner'](root)
    print('ALL FIVE R4 CANDIDATES VERIFIED',flush=True)

def sweep(root, evidence, new):
    evidence=evidence.resolve()
    require(new['external'](root,evidence),'Evidence must be outside ModSources')
    evidence.mkdir(parents=False,exist_ok=False)
    results=[]
    for s in new['SPECS']:
        name=s[0]; log=evidence/(name+'.checker.txt')
        print('\n=== '+name+' ===',flush=True)
        try:
            p=subprocess.run([sys.executable,'docs/check_release.py'],cwd=root/name,env=new['ENV'],stdout=subprocess.PIPE,stderr=subprocess.PIPE,timeout=600)
            data=p.stdout+b'\n--- stderr ---\n'+p.stderr
            code=p.returncode
        except (OSError,subprocess.SubprocessError) as e:
            data=str(e).encode('utf-8',errors='replace');code=-1
        log.write_bytes(data)
        results.append({'id':name,'head':s[2],'exit_code':code,'log':log.name,'sha256':sha(data)})
        print(('PASS' if code==0 else 'FAIL')+' '+name+' (exit '+str(code)+')',flush=True)
        if code: print(data.decode('utf-8',errors='replace'),flush=True)
    report={'status':'PASS' if all(r['exit_code']==0 for r in results) else 'BLOCKED','results':results}
    (evidence/'checker_sweep.json').write_text(json.dumps(report,indent=2)+'\n',encoding='utf-8')
    print('\nCHECKER SWEEP:',sum(r['exit_code']==0 for r in results),'/ 5 PASS',flush=True)
    print('Evidence:',evidence,flush=True)
    for s in new['SPECS']: new['verify_checkout'](root/s[0],s)
    return report['status']=='PASS'

def main():
    a,b=refresh_wrapper(Path(sys.argv[1]))
    old,new=runpy.run_path(str(a)),runpy.run_path(str(b))
    root=new['get_root'](Path(sys.argv[2])); evidence=Path(sys.argv[3]).resolve()
    require(new['external'](root,evidence) and not evidence.exists(),'Use a NEW external audit directory')
    sync_candidates(root,old,new)
    return 0 if sweep(root,evidence,new) else 1

if __name__=='__main__':
    try: sys.exit(main())
    except (RuntimeError,ValueError,OSError,subprocess.SubprocessError) as e:
        print('BLOCKED:',e,file=sys.stderr);sys.exit(1)
