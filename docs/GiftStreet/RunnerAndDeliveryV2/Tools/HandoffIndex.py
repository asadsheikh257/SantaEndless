"""Join real contact observations with explicitly scoped individual review notes."""
from pathlib import Path
import csv,json,re,collections
d=Path('docs/GiftStreet/RunnerAndDeliveryV2')
fields=['inside_closed_components','proper_gift_triangle_crossings','own_torso_triangle_crossings','other_actor_hand_crossings','own_opposite_hand_or_forearm_crossings','own_torso_interior_crossings']
out=[];summary=[]
sources=[('Before/HANDOFF.csv','protected baseline'),('After/HANDOFF.csv','final historical replay')]+[(f'After/{n}-CONTACT.csv','final tour '+n)for n in ['GiftStreet_1x','GiftStreet_2x','LanternLane_1x','LanternLane_2x']]+[('After/House7Contact.csv','final focus/switches')]
for file,condition in sources:
 rows=list(csv.DictReader((d/file).open()));bad=0
 for r in rows:
  hit=any(int(r.get(f,0)or 0)>0 for f in fields);bad+=hit
  t=float(r['visit_seconds']);phase='walking'if t<0 else'knocking'if t<2.8 else'door/one-handed support'if t<4.85 else'offer'if t<6.12 else'shared hold'if t<6.62 else'release'if t<7.10 else'confirmed/reaction'if t<9.6 else'wave/departure'
  visual='Measured reproduced defect; see protected close views'if condition=='protected baseline'and hit else'Measured source candidate; proxy alone is not a clipping verdict'if condition=='protected baseline'else'Four native diagnostic angles reviewed for this exact historical pose'if condition=='final historical replay'else'Selected nearby phase frames reviewed per house; this exact probe frame has numerical geometry coverage, not an automatic visual pass'
  if condition.startswith('final tour'):
   nearest=min([.71,3.67,6.35,6.85,8.85,12.5],key=lambda q:abs(q-t))
   if abs(nearest-t)<.075:visual='Trace-indexed native gameplay phase visually reviewed for this house; see matching ReviewSheets image'
  row=dict(condition=condition,source_csv=file,phase=phase,measured_result='intersection detected'if hit else'no counted intersections',visual_verdict=visual,proxy_interpretation='envelope warning only'if float(r['proxy_min_mm'])<0 and not hit else'actual geometry counters retained')
  row.update(r);out.append(row)
 summary.append(dict(source=file,condition=condition,poses=len({r['label']for r in rows}),region_rows=len(rows),intersection_rows=bad,max_depth_mm=max(float(r['max_depth_mm'])for r in rows),minimum_proxy_mm=min(float(r['proxy_min_mm'])for r in rows),regions=sorted({r['actor']+'/'+r['region']for r in rows})))
all_fields=list(dict.fromkeys(k for r in out for k in r))
with(d/'HANDOFF.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=all_fields);w.writeheader();w.writerows(out)
(d/'CONTACT_COVERAGE.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps([{k:v for k,v in r.items()if k!='regions'}for r in summary],indent=2))
