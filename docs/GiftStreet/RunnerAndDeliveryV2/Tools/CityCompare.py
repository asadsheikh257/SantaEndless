from pathlib import Path
import json
from PIL import Image,ImageChops,ImageStat
p=Path('docs/GiftStreet/RunnerAndDeliveryV2');rows=[]
for i in range(2):
 a=Image.open(p/f'CityMatch/Street{i}.png').convert('RGB');b=Image.open(p/f'CityCopyMatched/Street{i}.png').convert('RGB');d=ImageChops.difference(a,b);stat=ImageStat.Stat(d)
 rows.append(dict(street=i,changed_channels=sum(x!=0 for x in d.tobytes()),total_channels=a.width*a.height*3,mean_absolute_rgb=stat.mean,rms_rgb=stat.rms,native_source=json.load(open(p/f'CityMatch/Street{i}.json')),city_free=json.load(open(p/f'CityCopyMatched/Street{i}.json'))))
result=dict(source_conditions=json.load(open(p/'CityMatch/Conditions.json')),copy_conditions=json.load(open(p/'CityCopyMatched/Conditions.json')),rows=rows)
(p/'CITY_MATCH_COMPARISON.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps([dict(street=r['street'],changed_channels=r['changed_channels'],mean=r['mean_absolute_rgb'])for r in rows],indent=2))
