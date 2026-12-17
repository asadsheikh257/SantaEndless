from pathlib import Path
import csv,json,collections
from PIL import Image,ImageDraw
d=Path('docs/GiftStreet/RunnerAndDeliveryV2');groups=collections.defaultdict(dict)
for r in csv.DictReader((d/'After/HANDOFF.csv').open()):groups[int(r['house'])][r['label']]=r
out=d/'ReviewSheets/Historical';out.mkdir(parents=True,exist_ok=True)
for house,poses in sorted(groups.items()):
 sheet=Image.new('RGB',(1440,300*len(poses)),(13,30,40));draw=ImageDraw.Draw(sheet)
 for k,(label,r)in enumerate(sorted(poses.items())):
  draw.text((8,k*300+2),label+' | actual visit '+r['visit_seconds']+' | Unity frame '+r['unity_frame'],fill='white')
  for angle in range(4):
   p=d/'After/Contacts'/f'{label}-View{angle}.jpg';image=Image.open(p);image.thumbnail((360,270));sheet.paste(image,(angle*360,k*300+28))
 sheet.save(out/f'H{house:02}.jpg',quality=94)
 print('House',house,len(poses),'exact historical poses')
