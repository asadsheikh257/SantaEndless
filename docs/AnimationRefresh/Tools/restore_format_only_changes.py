from pathlib import Path
import json,hashlib,zipfile
root=Path(__file__).resolve().parents[3];ev=root/'docs/AnimationRefresh/Evidence';backup=Path('D:/Projects/SantaEndless_Backups/BeforeSmoothAnimation_20261215_1226Z')
report=json.loads((ev/'PRESERVATION_SOURCE_HASHES.json').read_text());rows=report['unexpectedChanges'];sha=lambda b:hashlib.sha256(b).hexdigest()
assert rows and not report['newGameFiles']
copy=backup/'Unintended_Format_Rewrites_Before_Restore.zip'
with zipfile.ZipFile(backup/'Project_Before_UI.zip')as original,zipfile.ZipFile(copy,'x',zipfile.ZIP_DEFLATED)as changed:
 for r in rows:
  p=root/r['path'];assert p.resolve().is_relative_to(root.resolve());current=p.read_bytes();prior=original.read(r['path']);assert sha(current)==r['after']and sha(prior)==r['before']
  assert not prior.startswith(b'%YAML')and current.startswith(b'%YAML'),r['path']
  changed.writestr(r['path'],current)
with zipfile.ZipFile(backup/'Project_Before_UI.zip')as original:
 for r in rows:
  p=root/r['path'];p.write_bytes(original.read(r['path']));assert sha(p.read_bytes())==r['before']
(ev/'UNRELATED_FORMAT_RESTORATION.json').write_text(json.dumps(dict(files=len(rows),beforeRestoreCopy=str(copy),copySha256=sha(copy.read_bytes()),allFormatChangesBinaryToYaml=True,allRestoredToExactFreshCheckpointBytes=True,scope='Only unintended binary-to-YAML rewrites outside the authorized animation path whitelist were restored. Current animation edits excluded; legitimate owner bytes come from the fresh task-start checkpoint, not a Git reset.'),indent=2))
print(json.dumps(dict(filesRestored=len(rows),verified=True,animationEditsRetained=True)))
