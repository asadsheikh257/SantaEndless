"""Compare immutable original inputs with the fresh durable backup, never Git defaults."""
import hashlib,json,pathlib,datetime
ROOT=pathlib.Path(__file__).resolve().parents[3]
DOC=ROOT/'docs/SantaSnowTheme'
BACKUP=pathlib.Path('D:/Projects/SantaEndless_Backups/BeforeSnow_20261212_1725')
before=json.loads((BACKUP/'Project_Inputs_Before.json').read_text(encoding='utf-8-sig'))
registry=json.loads((ROOT/'Assets/Art/Themes/SantaSnow/Editor/SantaSnowAssignments.json').read_text(encoding='utf-8-sig'))
allowed={r['prefabPath'] for r in registry['assignments']}
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
rows=[];unexpected=[];changed=[]
for row in before:
    p=ROOT/row['path']; now=sha(p) if p.exists() else None
    result={**row,'currentSha256':now,'unchanged':now==row['sha256'],'authorizedAssignmentAsset':row['path'] in allowed}
    if not result['unchanged']:
        changed.append(result)
        if not result['authorizedAssignmentAsset']:unexpected.append(result)
    if row['path'].endswith(('.mat','.mat.meta')) or '/Texture' in row['path'] or row['path'].lower().endswith(('.fbx','.fbx.meta','.unity','.unity.meta')) or row['path'].startswith(('Packages/','ProjectSettings/')):
        rows.append(result)
result={'utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'baseline':'Fresh local bytes, including owner instancing edits','backup':str(BACKUP),'checkedOriginalFiles':len(before),'changedAssignmentAssets':changed,'unexpectedOriginalDifferences':unexpected,'originalMaterialsAndMetas':sum(r['path'].endswith(('.mat','.mat.meta')) for r in rows),'allImmutableInputsPreserved':not unexpected,'files':rows}
(DOC/'SOURCE_INTEGRITY.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print(json.dumps({k:result[k] for k in ['checkedOriginalFiles','originalMaterialsAndMetas','allImmutableInputsPreserved']}))
print(json.dumps({'authorizedChangedPrefabs':sum(r['authorizedAssignmentAsset'] for r in changed),'unexpected':[r['path'] for r in unexpected]}))
