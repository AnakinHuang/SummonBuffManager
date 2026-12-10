from pathlib import Path
import hashlib, json, os, runpy, subprocess, sys

OLD_HASH = '5b732e7a9c35fd65a0030097437a87cf608db936a12081e86680a6e5c67d2216'
NEW_HASH = 'f616e26609eda23ce5ca8003bce787e2bda8041b6b5e027d370f6b5f94e962b4'
PAIRS = (
    ('2d3c8a3af526a240c121379ce468e79c41e6d4b4', '0a6d2cc03085b0fdc8ddca29b61481b6f592e5c2'),
    ('e5b74de14cc221bcade249444bc24ad3eb8dc78a', 'cb1dadb058568cef668b3aefe3e8c91a6dd4b52e'),
    ('be3f488682a2c77376fd7939174fe0a2a20ffe37', 'db85356201fd64edefdbe325cd9506e5c1fd0b16'),
    ('7c8d91566ce2393aa56a66d197b3c998d1f43059', '2c5e0d99bdc3cfe999e2098e6b997b5fcea3bd26'),
)
CHANGES = {
    'MovementSpeedLimiter': {'docs/check_release.py'},
    'SummonBuffManager': {'docs/joint_release_manifest.json', 'docs/review_joint_checker_r2.md'},
}

def require(ok, msg):
    if not ok: raise RuntimeError(msg)

def sha(b): return hashlib.sha256(b).hexdigest()

def refresh_wrapper(current):
    current = current.resolve(strict=True)
    if sha(current.read_bytes()) == NEW_HASH:
        current = current.with_name('joint_validation_v4_1_0_icon_v2_r1.py')
    data = current.read_bytes()
    require(sha(data) == OLD_HASH, 'Original R1 runner SHA256 differs: ' + str(current))
    for a,b in PAIRS:
        require(data.count(a.encode()) == 1, 'Unexpected R1 pin: ' + a)
        data = data.replace(a.encode(), b.encode())
    require(sha(data) == NEW_HASH, 'R2 SHA256 differs')
    dst = current.with_name('joint_validation_v4_1_0_icon_v2_r2.py')
    compile(data, str(dst), 'exec')
    if dst.exists(): require(dst.read_bytes() == data, 'Existing R2 differs; preserve it')
    else:
        with dst.open('xb') as f: f.write(data)
    print('RUNNER R2 VERIFIED:', dst, flush=True)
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
    print('ALL FIVE R2 CANDIDATES VERIFIED',flush=True)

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
