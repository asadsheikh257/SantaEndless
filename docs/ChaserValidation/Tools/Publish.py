"""Preserve local material work and prepare an independently compilable chaser index."""
import argparse
import hashlib
import json
import subprocess
import zipfile
from datetime import datetime, timezone
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument('operation', choices=['backup', 'index', 'verify'])
parser.add_argument('--archive', type=Path)
parser.add_argument('--test-project', type=Path)
args = parser.parse_args()
root = Path(__file__).resolve().parents[3]
report = root / 'docs/ChaserValidation/Verification'
game = 'Assets/3D Runner Engine/Scripts/Gameplay/'
scripts = [game + name + '.cs' for name in
           ['D3EnemyController', 'D3Controller', 'D3AnimationManager', 'D3GameController']]
binding = b'        SantaEndlessRunner.SantaSurface.Apply(Player, false);'


def git(*commands, data=None):
    return subprocess.run(['git', *commands], cwd=root, input=data,
                          check=True, capture_output=True).stdout


def sha(data):
    return hashlib.sha256(data).hexdigest()


def chase_bytes(path):
    data = (root / path).read_bytes()
    if path.endswith('/D3GameController.cs'):
        assert data.count(binding) == 1
        data = b''.join(line for line in data.splitlines(keepends=True)
                        if line.strip() != binding.strip())
    return data


if args.operation == 'backup':
    assert args.archive and not args.archive.exists()
    paths = [game + 'D3GameController.cs',
             'Assets/Runner/Scripts/SantaPreviewCamera.cs',
             'Assets/Runner/Scripts/SantaSurface.cs',
             'Assets/Runner/Scripts/SantaSurface.cs.meta',
             'Assets/Runner/Shaders/CurvedCharacter.shader',
             'Assets/Runner/Shaders/CurvedCharacterTransparent.shader',
             'Assets/Runner/Shaders/SantaSurface.cginc',
             'Assets/Runner/Shaders/SantaSurface.cginc.meta',
             'Assets/Runner/Resources.meta']
    paths += [p.relative_to(root).as_posix() for p in
              (root / 'Assets/Runner/Resources').rglob('*') if p.is_file()]
    paths += [p.relative_to(root).as_posix() for p in
              (root / 'docs/SantaMaterials').rglob('*') if p.is_file()]
    records = {p: sha((root / p).read_bytes()) for p in paths}
    with zipfile.ZipFile(args.archive, 'w', zipfile.ZIP_DEFLATED) as archive:
        for path in paths:
            archive.write(root / path, path)
    with zipfile.ZipFile(args.archive) as archive:
        assert archive.testzip() is None
        assert all(sha(archive.read(p)) == value for p, value in records.items())
    result = dict(utc=datetime.now(timezone.utc).isoformat(),
                  archive=args.archive.name, archiveSha256=sha(args.archive.read_bytes()),
                  verified=True, files=records,
                  policy='Material work remains local; only the chaser binding-free source is staged.')
    (report / 'MaterialPreservation.json').write_text(json.dumps(result, indent=2) + '\n')
    print(json.dumps({k: v for k, v in result.items() if k != 'files'}, indent=2))
elif args.operation == 'index':
    for path in scripts:
        data = chase_bytes(path)
        blob = git('hash-object', '-w', '--stdin', '--path', path, data=data).decode().strip()
        git('update-index', '--add', '--cacheinfo', '100644', blob, path)
    print('Staged four chaser scripts. Owner working files were not rewritten.')
else:
    prior = json.loads((report / 'MaterialPreservation.json').read_text())
    changed = [p for p, value in prior['files'].items()
               if sha((root / p).read_bytes()) != value]
    source = []
    for path in scripts:
        data = chase_bytes(path)
        test = (args.test_project / path).read_bytes() if args.test_project else data
        index = git('show', ':' + path)
        normalize = lambda b: b.replace(b'\r\n', b'\n')
        source.append(dict(path=path, sha256=sha(normalize(data)),
                           sameAsTest=normalize(data) == normalize(test),
                           sameAsIndex=normalize(data) == normalize(index)))
    result = dict(materialChangesSinceBackup=changed, source=source)
    (report / 'PublicationSource.json').write_text(json.dumps(result, indent=2) + '\n')
    print(json.dumps(result, indent=2))
    assert not changed and all(r['sameAsTest'] and r['sameAsIndex'] for r in source)
