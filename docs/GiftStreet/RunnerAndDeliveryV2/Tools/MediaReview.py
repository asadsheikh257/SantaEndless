"""Bind manually observed review notes to the exact final encoded bytes."""
from pathlib import Path
import json,hashlib
d=Path('docs/GiftStreet/RunnerAndDeliveryV2')
notes=json.loads((d/'VISUAL_REVIEW_NOTES.json').read_text())
for name,review in notes.items():
 p=d/'Videos'/f'{name}.mp4';encoded=json.loads((d/'Videos'/f'{name}-encoded.json').read_text());native=json.loads((d/'Videos'/f'{name}.json').read_text())
 sha=hashlib.sha256(p.read_bytes()).hexdigest();assert encoded['sha256']==sha and encoded['decoded_frames']==native['frames'] and native['dropped']==0
 result=dict(**review,video_sha256=sha,decoded_frames=encoded['decoded_frames'],native_frames=native['frames'],actual_capture_seconds=native['seconds'],actual_capture_wall_seconds=native['wall'],audio_review='Offline native mixer samples and waveform timing checks are separate; no subjective listening pass is claimed. Audio input was unsupported by the review tool.',method='Actual decoded/native images inspected by the agent. This script records manually supplied observations and checks their byte identity; it does not infer visual quality from file existence.')
 (d/'Videos'/f'{name}-review.json').write_text(json.dumps(result,indent=2)+'\n')
print(len(notes),'manual media observations bound to verified final video bytes')
