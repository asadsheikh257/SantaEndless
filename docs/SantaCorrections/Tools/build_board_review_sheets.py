"""Make labeled review sheets from this task's full-range board captures.

These resized contact sheets supplement the unmodified native PNGs and complete
24 fps movies. They are not screenshots of the production gameplay camera.
"""
from pathlib import Path
import json
from PIL import Image, ImageDraw

doc = Path(__file__).resolve().parents[1]
out = doc / 'Evidence/BoardReview'
out.mkdir(exist_ok=True)
index = []
for board in range(10):
    rows = json.loads((doc / f'Evidence/Boards_Capture_0_{board}.json').read_text())
    assert len(rows) == 5
    sheet = Image.new('RGB', (1728, 48 + 5 * 350), '#eeeeee')
    draw = ImageDraw.Draw(sheet)
    draw.text((8, 8), f'BOARD {board:02} / FULL-SOURCE-RANGE REVIEW / FRONT | SIDE | REAR / native-key derivatives', fill='black')
    for y, row in enumerate(rows):
        for x, key in enumerate(row['keyFrames'][1:]):
            path = doc / 'Evidence' / key['evidence']
            with Image.open(path) as im:
                sheet.paste(im.convert('RGB').resize((576, 320)), (576*x, 48+350*y))
            draw.text((576*x+4, 48+350*y+322), f"{row['name']}  t={key['time']:.3f}  frame={key['frame']}", fill='black')
    target = out / f'board_{board:02}.jpg'
    sheet.save(target, quality=93)
    index.append({'board': board, 'sheet': target.relative_to(doc).as_posix(),
                  'motions': [{k: row[k] for k in ['index', 'name', 'duration', 'frameCount', 'video', 'keyFrames']} for row in rows],
                  'status': 'CAPTURED_AWAITING_VISUAL_REVIEW'})
(doc/'Evidence/BOARD_REVIEW_INDEX.json').write_text(json.dumps(index, indent=2)+'\n')
print(json.dumps({'boards': len(index), 'fullRangeCaptures': 50}))
