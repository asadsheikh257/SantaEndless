from pathlib import Path
import subprocess,json,csv,datetime
root=Path(__file__).resolve().parents[4];doc=root/'docs/SantaUI/CorrectionPass_256a3e9a';ev=doc/'Evidence'
def git(args):
 p=subprocess.run(['git']+args,cwd=root,capture_output=True,text=True,encoding='utf-8',errors='replace');assert p.returncode==0,p.stderr;return p.stdout.strip()
head=git(['rev-parse','HEAD']);branch=git(['branch','--show-current']);remote=git(['remote','get-url','origin']);raw=git(['ls-remote','origin','refs/heads/'+branch]);tip=raw.split()[0]
assert head=='540261a04a1022c702a71b53579ea49b7959e70d' and tip==head and branch=='main'
receipt=dict(status='VERIFIED',implementationCommit=head,branch=branch,repository='https://github.com/asadsheikh257/SantaEndless',remote=remote,remoteTip=tip,command=['git','ls-remote','origin','refs/heads/'+branch],stdout=raw,exitCode=0,checkedUtc=datetime.datetime.now(datetime.timezone.utc).isoformat(),scope='Actual implementation push completed successfully. Remote main equals this implementation revision. The following nonempty documentation-only commit records this receipt; its final tip is separately reverified and returned to the owner.')
(ev/'IMPLEMENTATION_REMOTE_VERIFICATION.json').write_text(json.dumps(receipt,indent=2),encoding='utf-8')
(doc/'PUBLICATION.md').write_text(f'''# Verified implementation publication

Repository: [{receipt['repository']}]({receipt['repository']}) · branch `main`.

Implementation and genuine evidence commit: [`{head}`]({receipt['repository']}/commit/{head}). The actual push returned success; a subsequent `git ls-remote origin refs/heads/main` returned `{tip}` at **{receipt['checkedUtc']}**. [Raw reachability receipt](Evidence/IMPLEMENTATION_REMOTE_VERIFICATION.json).

All Editor tests and preserved asset/code hashes refer to that implementation. The containing follow-up commit records publication and updates the Git acceptance row only; it does not change game code/assets or any test result. The final delivered follow-up tip is separately pushed/verified and its full 40-character SHA is returned in the final response. A commit cannot embed its own eventual hash without changing it.

No force push or history rewrite. Owner unrelated changes remain unstaged. No APK/device work. [Implementation report](IMPLEMENTATION_REPORT.md), [acceptance](EDITOR_TEST_RESULTS.csv), [fresh evidence](EVIDENCE_INDEX.md), [profiling limits](PROFILING.md).
''',encoding='utf-8')
path=doc/'EDITOR_TEST_RESULTS.csv'
with path.open(encoding='utf-8-sig',newline='')as f:reader=csv.DictReader(f);fields=reader.fieldnames;rows=list(reader)
for row in rows:
 if row['id']=='GIT-01':row.update(status='PASS',evidence='PUBLICATION.md; Evidence/IMPLEMENTATION_REMOTE_VERIFICATION.json',result=f'Implementation commit {head} pushed and equals remote main; final documentation-only delivered tip is independently verified after this receipt commit.')
with path.open('w',encoding='utf-8',newline='')as f:writer=csv.DictWriter(f,fieldnames=fields);writer.writeheader();writer.writerows(rows)
path=doc/'README.md';text=path.read_text(encoding='utf-8-sig');text=text.replace('Publication verification is added after the first real push; final delivered full SHA is returned with the remote reachability check.','[Implementation publication verified](PUBLICATION.md); the final documentation-only delivered tip is separately pushed/reverified and returned with its full SHA.');path.write_text(text,encoding='utf-8')
print(json.dumps(receipt))
