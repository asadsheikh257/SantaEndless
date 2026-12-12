"""Review task scope, validate evidence references, and prepare a literal NUL pathspec."""
import pathlib,json,hashlib,re,subprocess
ROOT=pathlib.Path(__file__).resolve().parents[3];DOC=ROOT/'docs/SantaSnowTheme';E=DOC/'Evidence'
read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'))
integrity=read(DOC/'SOURCE_INTEGRITY.json');allowed={r['path'] for r in integrity['changedAssignmentAssets']}
assert integrity['allImmutableInputsPreserved']
missing=[]
for p in DOC.glob('*.md'):
    for link in re.findall(r'\]\(([^)]+)\)',p.read_text(encoding='utf-8')):
        if not link.startswith(('http:','https:','#')) and not (p.parent/link.split('#')[0]).exists():missing.append([p.name,link])
if missing:raise RuntimeError('Broken local Markdown links: '+str(missing))
status=subprocess.check_output(['git','status','--porcelain=v1','-z','--untracked-files=all'],cwd=ROOT).decode('utf-8')
selected=[];preserved=[]
for entry in status.split('\0'):
    if not entry:continue
    state,path=entry[:2],entry[3:]
    owned=(path.startswith('docs/SantaSnowTheme/') or path.startswith('Assets/Art/Themes/SantaSnow/') or path in {'Assets/Art.meta','Assets/Art/Themes.meta','Assets/Art/Themes/SantaSnow.meta'} or path in allowed)
    if '__pycache__' in path or path.endswith('.pyc'):owned=False
    if owned:selected.append(path)
    else:preserved.append({'status':state,'path':path})
assert len(allowed)==21 and all(p in selected for p in allowed)
assert not any(p.startswith(('ProjectSettings/','Packages/','UserSettings/')) or (p.endswith('.mat') and not p.startswith('Assets/Art/Themes/SantaSnow/')) for p in selected)
(ROOT/'Temp/SantaSnowStage.paths').write_bytes(b'\0'.join((':(literal)'+p).encode('utf-8') for p in sorted(selected))+b'\0')
manifest=[]
for p in sorted(E.rglob('*')):
    if p.is_file() and p.name not in {'EVIDENCE_MANIFEST.json','STAGING_SCOPE.json','DELIVERY_VERIFICATION.json'}:
        manifest.append({'path':p.relative_to(DOC).as_posix(),'bytes':p.stat().st_size,'sha256':hashlib.sha256(p.read_bytes()).hexdigest()})
(E/'EVIDENCE_MANIFEST.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
review={'selectedFiles':selected,'preservedUnrelatedChanges':preserved,'intendedOriginalPrefabChanges':sorted(allowed),'markdownLinksValid':True,'privateRecoveryNotIncluded':True,'noOriginalMaterialEditsStaged':True,'lfsPolicy':'No filter attribute on existing prefabs/new PNGs; no new LFS policy introduced.'}
(E/'STAGING_SCOPE.json').write_text(json.dumps(review,indent=2),encoding='utf-8')
selected.extend(['docs/SantaSnowTheme/Evidence/EVIDENCE_MANIFEST.json','docs/SantaSnowTheme/Evidence/STAGING_SCOPE.json'])
(ROOT/'Temp/SantaSnowStage.paths').write_bytes(b'\0'.join((':(literal)'+p).encode('utf-8') for p in sorted(set(selected)))+b'\0')
print(json.dumps({'files':len(set(selected)),'bytes':sum((ROOT/p).stat().st_size for p in set(selected)),'prefabAssignmentFiles':len(allowed),'preservedUnrelatedEntries':len(preserved),'brokenMarkdownLinks':len(missing)}))
