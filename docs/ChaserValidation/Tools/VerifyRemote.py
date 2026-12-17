"""Stream public revision files to verify uploaded bytes without retaining media."""
import argparse
import concurrent.futures
import hashlib
import json
import subprocess
import urllib.parse
import urllib.request
from datetime import datetime, timezone
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument('revision')
args = parser.parse_args()
assert len(args.revision) == 40 and all(c in '0123456789abcdef' for c in args.revision)
root = Path(__file__).resolve().parents[3]
evidence = root / 'docs/ChaserValidation'
origin = 'https://github.com/asadsheikh257/SantaEndless'
base = 'https://raw.githubusercontent.com/asadsheikh257/SantaEndless/' + args.revision + '/'
paths = ['docs/ChaserValidation/README.md', 'docs/ChaserValidation/Tests.csv']
paths += [p.relative_to(root).as_posix() for p in (evidence / 'Videos').glob('*.mp4')]
source = json.loads((evidence / 'Verification/PublicationSource.json').read_text())
paths += [r['path'] for r in source['source']]


def check(path):
    expected = subprocess.check_output(['git', 'show', args.revision + ':' + path], cwd=root)
    expected_hash = hashlib.sha256(expected).hexdigest()
    expected_size = len(expected)
    del expected
    url = base + urllib.parse.quote(path, safe='/')
    digest = hashlib.sha256()
    size = 0
    with urllib.request.urlopen(url, timeout=30) as stream:
        status = stream.status
        for chunk in iter(lambda: stream.read(1024 * 1024), b''):
            digest.update(chunk)
            size += len(chunk)
    record = dict(path=path, status=status, bytes=size, sha256=digest.hexdigest(),
                  expectedSha256=expected_hash, matches=size == expected_size and digest.hexdigest() == expected_hash,
                  url=url)
    print(json.dumps(record), flush=True)
    return record


with concurrent.futures.ThreadPoolExecutor(max_workers=3) as executor:
    results = list(executor.map(check, paths))
result = dict(utc=datetime.now(timezone.utc).isoformat(), repository=origin,
              revision=args.revision, branch='main',
              method='Public HTTPS GET at exact revision; streamed SHA-256 and byte-count comparison to committed Git objects',
              files=results, allMatch=all(r['matches'] for r in results))
(evidence / 'Verification/RemoteBytes.json').write_text(json.dumps(result, indent=2) + '\n')
assert result['allMatch'], result
