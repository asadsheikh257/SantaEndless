from pathlib import Path
import json,subprocess,sys,hashlib
root=Path(__file__).resolve().parents[3];doc=root/'docs/AnimationRefresh';ev=doc/'Evidence'
def git(*a,**kw):return subprocess.check_output(['git',*a],cwd=root,text=True,**kw).strip()
mode=sys.argv[1]
if mode=='commit':
 p=json.loads((ev/'PRESERVATION_SOURCE_HASHES.json').read_text());assert p['status']=='PASS';assert json.loads((ev/'SAVE_RESTORATION_FINAL_READBACK.json').read_text())['identical']
 expected={r['path']for r in p['changed']}|{'docs/SantaUI/Tools/AuthorUI.cs'};modified=set(git('diff','--name-only').splitlines());assert modified==expected,sorted(modified^expected)
 untracked=git('ls-files','--others','--exclude-standard','-z').split('\0');assert all(not p or p.startswith('docs/AnimationRefresh/')for p in untracked)
 assert git('branch','--show-current')=='main';assert git('remote','get-url','origin')=='https://github.com/asadsheikh257/SantaEndless.git'
 assert not git('diff','--cached','--name-only')
 subprocess.run(['git','add','--',*sorted(expected),'docs/AnimationRefresh'],cwd=root,check=True)
 staged=git('diff','--cached','--name-only').splitlines();assert all(p in expected or p.startswith('docs/AnimationRefresh/')for p in staged)
 oversized=[str(p.relative_to(root))for p in doc.rglob('*')if p.is_file()and p.stat().st_size>=100_000_000];assert not oversized,oversized
 subprocess.run(['git','commit','-m','Refresh Santa roster animations and animated menu idle'],cwd=root,check=True)
 print(json.dumps(dict(commit=git('rev-parse','HEAD'),branch=git('branch','--show-current'),files=len(staged))))
elif mode=='verify':
 head=git('rev-parse','HEAD');remote=git('ls-remote','origin','refs/heads/main').split()[0];assert head==remote,(head,remote)
 record=dict(repository='https://github.com/asadsheikh257/SantaEndless',branch='main',commit=head,commitUrl='https://github.com/asadsheikh257/SantaEndless/commit/'+head,pushStatus='verified',remoteHead=remote,full40=len(head)==40)
 print(json.dumps(record));(root/'Temp/SantaAnimation_Publication_Verified.json').write_text(json.dumps(record,indent=2))
else:raise RuntimeError(mode)
