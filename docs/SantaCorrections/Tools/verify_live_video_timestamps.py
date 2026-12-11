"""Check every diagnostic movie's decoded timestamps against source game time."""
from pathlib import Path
import json, re, subprocess

doc = Path(__file__).resolve().parents[1]
ff = next(Path('D:/SantaConversion_Recovery_20261210/LegacyArchive/Documentation/SheruBhai/Recording_Colour_Correction_2026-12-09/Tools/vendor/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
rows = []
for meta in sorted((doc/'Evidence/LivePose').glob('*.json')):
    data = json.loads(meta.read_text())
    assert data['presentationRetimedToGameTime']
    samples = data['samples']
    expected = [s['relative']-samples[0]['relative'] for s in samples]
    result = subprocess.run([str(ff), '-hide_banner', '-i', str(meta.with_suffix('.mp4')),
                             '-vf', 'showinfo', '-fps_mode', 'passthrough', '-f', 'null', '-'],
                            capture_output=True, creationflags=subprocess.CREATE_NO_WINDOW)
    assert result.returncode == 0, result.stderr
    actual = [float(v) for v in re.findall(rb' n:\s*\d+\s+pts:\s*\S+\s+pts_time:([\d.eE+-]+)', result.stderr)]
    assert len(actual) == len(expected), (meta, len(actual), len(expected))
    error = max(abs(a-b) for a, b in zip(actual, expected))
    assert error < .002, (meta, error)
    assert all(b > a for a, b in zip(actual, actual[1:])), meta
    rows.append({'video': meta.with_suffix('.mp4').relative_to(doc).as_posix(),
                 'frames': len(actual), 'maxTimestampErrorSeconds': error,
                 'sourceGameTimeSpan': expected[-1], 'decodedLastPts': actual[-1], 'passed': True})
(doc/'Evidence/LIVE_TIMESTAMP_VALIDATION.json').write_text(json.dumps(rows, indent=2)+'\n')
print(json.dumps({'movies': len(rows), 'allPassed': all(r['passed'] for r in rows),
                  'maxTimestampErrorSeconds': max(r['maxTimestampErrorSeconds'] for r in rows)}))
