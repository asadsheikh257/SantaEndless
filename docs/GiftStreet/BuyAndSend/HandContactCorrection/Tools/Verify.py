"""Recheck the published hand, timeline, screenshot and video records. Stdlib Python 3."""
from pathlib import Path
import csv, json, hashlib, collections, itertools

root = Path(__file__).resolve().parents[1]


def rows(name):
    with (root / name).open(encoding='utf-8-sig', newline='') as source:
        yield from csv.DictReader(source)


def digest(name):
    with (root / name).open('rb') as source:
        h = hashlib.sha256()
        for block in iter(lambda: source.read(1024 * 1024), b''):
            h.update(block)
        return h.hexdigest()


def check(ok, label):
    if not ok:
        raise SystemExit(f'Failed at {label}')


def key(row):
    return row['run'], row['frame']


samples = collections.Counter()
required = shared = total = 0
matrix = set()
receivers = set()
gifts = set()
last = {}
groups = itertools.groupby(rows('HAND_CONTACT.csv'), key)
for group, event in itertools.zip_longest(groups, rows('FRAME_ANALYSIS.csv')):
    check(group and event and group[0] == key(event), 'matching frame groups')
    run, frame = key(event)
    frame = int(frame)
    check(frame == last.get(run, frame - 1) + 1, (run, frame))
    last[run] = frame
    samples[run] += 1
    total += 1
    t = float(event['t'])
    expected = [t <= 6.62, t <= -0.43 or 4.06 <= t <= 6.62, t >= 6.12, t >= 6.12]
    block = list(group[1])
    order = [r['actor'][0] + r['hand'] for r in block]
    check(order == ['SL', 'SR', 'RL', 'RR'], (run, frame, 'hand order'))
    palms = []
    for r, need in zip(block, expected):
        check((r['expect'] == '1') == need, (run, frame, 'expectation'))
        check(all(int(v) == 0 for k, v in r.items() if k.endswith('_cross')), (run, frame, 'crossing'))
        palm = r['palm_mm']
        base = r['base_mm']
        hit = bool(palm and base and 0 <= float(palm) <= 3 and 0 <= float(base) <= 3 and int(r['patch_n']))
        check(not need or (hit and r['contact'] == '1' and 0 <= float(r['finger_mm']) <= 3), (run, frame, 'support'))
        required += need
        palms.append(hit)
    check(any(palms) and not int(event['unsupported']), (run, frame, 'floating'))
    if all(expected):
        check(all(palms) and event['four_way'] == '1', (run, frame, 'four hands'))
        shared += 1
    if event['fps'] == '30':
        matrix.add((event['street'], int(event['house']), int(event['rate'])))
        receivers.add(event['receiver'])
        gifts.add(event['gift'])

check(matrix == set(itertools.product(('gift-street','lantern-lane'), range(1,11), (1,2))), '40 route cases')
check(len(receivers) == 8 and len(gifts) == 6, 'cast and gifts')
check(samples == {r['run']: int(r['frames']) for r in rows('DOOR_SUMMARY.csv')}, 'door totals')
pairs = list(rows('BEFORE_AFTER/PAIRS.csv'))
check(len(pairs) == 132, 'matched views')
for p in pairs:
    for role in ('reference','final'):
        check(digest('BEFORE_AFTER/' + p[role]) == p[role + '_sha256'], p[role])
for file in (root / 'Videos').glob('*-encoded.json'):
    meta = json.loads(file.read_text())
    name = file.name.removesuffix('-encoded.json')
    check(digest(f'Videos/{name}.mp4') == meta['sha256'], name)
    frames = [int(r['unityFrame']) for r in rows(f'Videos/{name}.csv')]
    check(len(frames) == meta['decoded_frames'] and frames == list(range(frames[0],frames[-1]+1)), name)
for line in (root / 'SHA256SUMS.txt').read_text().splitlines():
    sha, path = line.split('  ', 1)
    check(digest(path) == sha, path)
print(f'{len(matrix)} route cases, {len(samples)} visits, {total} contiguous visit frames, '
      f'{required} required hand observations, {shared} four-hand frames, {len(pairs)} pairs. Checksums match.')
