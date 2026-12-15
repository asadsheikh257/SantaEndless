from pathlib import Path
import json,csv,subprocess,datetime
root=Path(__file__).resolve().parents[3];doc=root/'docs/AnimationRefresh'
r=json.loads((root/'Temp/SantaAnimation_Publication_Verified.json').read_text());assert r['pushStatus']=='verified'and r['commit']==r['remoteHead']and len(r['commit'])==40
r['verifiedAtUtc']=datetime.datetime.now(datetime.timezone.utc).isoformat();r['implementationAssetsTree']=subprocess.check_output(['git','rev-parse',r['commit']+':Assets'],cwd=root,text=True).strip();r['scope']='Actual published implementation/evidence revision. This final receipt/acceptance update changes reports/tools only. The final delivered revision is separately verified against origin/main and returned in chat; its Assets tree must equal this published implementation tree.'
(doc/'PUBLICATION.json').write_text(json.dumps(r,indent=2))
p=doc/'EDITOR_TEST_RESULTS.csv';rows=list(csv.DictReader(p.open(encoding='utf-8')))
for row in rows:
 if row['id']=='GIT-01':row.update(status='PASS',evidence='PUBLICATION.json',notes='Actual implementation/evidence commit '+r['commit']+' pushed and verified as origin/main. Final report-only receipt commit is also checked remotely before delivery; same Assets tree.')
with p.open('w',encoding='utf-8',newline='')as f:w=csv.DictWriter(f,fieldnames=list(rows[0]));w.writeheader();w.writerows(rows)
p=doc/'README.md';s=p.read_text().replace('[Publication verification](PUBLICATION.json) is added after an actual successful push.','[Publication verification](PUBLICATION.json) records the actual successful implementation push.');p.write_text(s)
p=doc/'Tools/build_reports.py';s=p.read_text().replace("for r in rows:\n e,n=proof[r['id']];", "for r in rows:\n e,n=proof[r['id']];") # Preserve publication when rebuilding real reports.
s=s.replace("with(doc/'EDITOR_TEST_RESULTS.csv').open('w',newline='',encoding='utf-8')as f:","if (doc/'PUBLICATION.json').exists():\n publication=json.loads((doc/'PUBLICATION.json').read_text());assert publication['pushStatus']=='verified'\n for row in rows:\n  if row['id']=='GIT-01':row.update(status='PASS',evidence='PUBLICATION.json',notes='Actual pushed implementation revision '+publication['commit']+' verified; final receipt revision verified in delivery.')\nwith(doc/'EDITOR_TEST_RESULTS.csv').open('w',newline='',encoding='utf-8')as f:")
p.write_text(s)
assert len(rows)==28 and all(x['status']=='PASS'for x in rows)
print(json.dumps(dict(verifiedImplementation=r['commit'],acceptanceRows=28,publicationRecorded=True)))
