"""Measure fixed source boot vertices; never infer drift from extracted FBX travel."""
import csv,json,math,statistics
from pathlib import Path
root=Path('docs/GiftStreet/RunnerAndDeliveryV2/Gait')
records=[]
for speed in [7,12.5,18]:
 for version in ['Before','After']:
  rows=list(csv.DictReader((root/f'{version}{speed}.csv').open()))
  # The protected solver is centred at .40/.90 (AlignStride's phase+.10),
  # while the authored clips use .33/.83. Compare each actual full-support
  # interval with the same +/- .035 width and dressed-sole threshold.
  for side,center in [('left',.40 if version=='Before' else .33),('right',.90 if version=='Before' else .83)]:
   for mode in ['measured-contact','inner-support']:
    for marker in ['Heel','Toe']:
     rates=[];phases=[]
     for a,b in zip(rows,rows[1:]):
      if int(b['unityFrame'])!=int(a['unityFrame'])+1:continue
      velocity=(float(b['z'])-float(a['z']))*240
      if abs(velocity-speed)>.07:continue
      def valid(r):
       phase=((float(r['phase'])-center+.5)%1)-.5
       return r['grounded']=='True' and r['transition']=='False' and abs(float(r['y'])-.03)<.005 and -.005<float(r[side+'SoleY'])<( .035 if mode=='inner-support' else .015) and (mode!='inner-support' or abs(phase)<.035)
      if not valid(a) or not valid(b):continue
      distance=math.dist([float(a[side+marker+x])for x in 'XZ'],[float(b[side+marker+x])for x in 'XZ'])
      rates.append(distance*240000);phases.append(float(a['phase'])%1)
     rates.sort()
     records.append(dict(version=version,speed=speed,side=side,marker=marker,window=mode,pairs=len(rates),median_mm_per_s=statistics.median(rates)if rates else None,p95_mm_per_s=rates[round((len(rates)-1)*.95)]if rates else None,worst_mm_per_s=max(rates)if rates else None,observed_phase_min=min(phases)if phases else None,observed_phase_max=max(phases)if phases else None,min_sole_m=min(float(r[side+'SoleY'])for r in rows),max_sole_m=max(float(r[side+'SoleY'])for r in rows)))
result=dict(method='Actual dressed mesh, identical source heel/toe vertex IDs across versions/speeds. Diagnostic fixed capture clock 240 Hz, not hardware throughput. Consecutive Unity frames only, actual root velocity within 0.07 of intended speed, grounded ordinary Rum with no transition, root Y=.03. Measured-contact: actual sole -5..15 mm, regardless of support phase, so touchdown and flight recovery can be included. Inner-support: protected solver centres .40/.90; authored solver .33/.83; same +/- .035 width and sole -5..35 mm. XZ velocity of each fixed vertex includes anatomical rolling. No baseline pair means unavailable, never zero drift. Screenshots introduce frame gaps; those pairs are excluded.',rows=records)
(root/'SUPPORT_METRICS.json').write_text(json.dumps(result,indent=2)+'\n')
with (root/'SUPPORT_METRICS.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=records[0]);w.writeheader();w.writerows(records)
print(json.dumps([r for r in records if r['speed']==18],indent=2))
