"""Rebuild the delivery evidence tables from private posed-geometry results.
No meshes, profiles, serialized stage content or personal paths are published.
Run after the triangle scan of each completed .bin under Temp/Hands/Review.
"""
from pathlib import Path
import csv,itertools,math,statistics,collections,sys,json
out=Path('docs/GiftStreet/BuyAndSend/HandContactCorrection')
src=Path('Temp/Hands')
def load(p):
 with p.open(newline='',encoding='utf-8-sig')as f:return list(csv.DictReader(f))
def put(p,rs):
 with p.open('w',newline='',encoding='utf-8')as f:
  w=csv.DictWriter(f,list(rs[0]),lineterminator='\n');w.writeheader();w.writerows(rs)
def number(x,k):return float(x[k]or 0)
cross=['gift_cross','forearm_cross','coat_cross','opposite_cross','other_cross','sack_cross','torso_gift_cross']
def combine(files,tag=''):
 hands=[];frames=[];doors=[];failures=[]
 for file in files:
  rows=load(file);first=rows[0]
  street=first['street'];house=int(first['house']);fps=int(first['fps'])
  code=file.stem
  prev=None;frm=[];want=[r for r in rows if int(r['expect'])]
  for f,block in itertools.groupby(rows,lambda x:int(x['frame'])):
   x=list(block);assert len(x)==4
   if prev is not None and f!=prev+1:failures.append([code,'frame sequence',prev,f])
   prev=f
   r=x[0];t=number(r,'t')
   loaded=[a for a in x if int(a['expect'])]
   active=[int(a['contact'])for a in x]
   bad=[a['actor'][0]+a['hand']for a in loaded if a['contact']=='0']
   tests={c:int(any(int(a[c]) for a in x))for c in cross}
   if bad or sum(tests.values())or not any(active):failures.append([code,f,t,bad,tests])
   obs=dict(run=code,street=street,house=house,gift=r['gift'],receiver=r['receiver'],fps=fps,rate=r['rate'],frame=f,t=r['t'],phase=r['phase'],lit=r['lit'],expected_hands=len(loaded),support=''.join(str(z)for z in active),donor_palms=sum(active[:2]),receiver_palms=sum(active[2:]),unsupported=int(not any(active)),four_way=int(sum(active)==4),missing_expected=' '.join(bad),worst_palm_mm=max(number(a,'palm_mm')for a in loaded),max_slip_mm=max(number(a,'slip_mm')for a in loaded),wrist_step_deg=max(number(a,'wrist_step_deg')for a in x),**tests)
   frm.append(obs);frames.append(obs)
   hands.extend(dict(run=code,**a)for a in x)
  shared=[x for x in frm if x['phase']=='shared']
  arrival=next(x for x in frm if x['receiver_palms']==2 and float(x['t'])>5.8)
  transfer=next(x for x in frm if x['donor_palms']==0 and float(x['t'])>6.62)
  near=lambda t:min(frm,key=lambda x:abs(float(x['t'])-t))
  release=[a for a in rows if int(a['frame'])==near(6.854)['frame']and a['actor']=='Santa']
  reach=[a for a in rows if int(a['frame'])==near(5.45)['frame']and a['actor']=='Receiver']
  def m(x,k):return round(min(number(a,k)for a in x),4)
  def M(x,k):return round(max(number(a,k)for a in x),4)
  knocks=[number(a,'knock_pad_mm')for a in rows if a['hand']=='R'and a['actor']=='Santa'and .54<float(a['t'])<1.22]
  doors.append(dict(run=code,street=street,house=house,gift=first['gift'],receiver=first['receiver'],fps=fps,rates='/'.join(sorted({x['rate']for x in frm})),frames=len(frm),start=frm[0]['t'],end=frm[-1]['t'],expected=len(want),missed=sum(q['contact']!='1' for q in want),unsupported=sum(x['unsupported']for x in frm),crossing_frames=sum(any(x[c]for c in cross)for x in frm),shared=len(shared),four_hands=sum(x['four_way']for x in shared),both_receiving=arrival['t'],both_released=transfer['t'],min_mm=m(want,'base_mm'),max_mm=M(want,'base_mm'),min_palm_mm=m(want,'palm_mm'),max_palm_mm=M(want,'palm_mm'),finger_max_mm=M(want,'finger_mm'),min_patch_vertices=m(want,'patch_n'),max_slip_mm=M(want,'slip_mm'),max_reach_loaded=M(want,'reach'),knock_min_mm=min(knocks),reach_time=reach[0]['t'],reach_min_bend=m(reach,'elbow_deg'),release_time=release[0]['t'],release_min_bend=m(release,'elbow_deg'),release_max_direction=M(release,'hand_deg'),max_wrist_step=M(rows,'wrist_step_deg')))
 if not tag:
  put(out/'HAND_CONTACT.csv',hands);put(out/'FRAME_ANALYSIS.csv',frames);put(out/'DOOR_SUMMARY.csv',doors)
 print(len(doors),'visits',len(frames),'frames',len(hands),'hands',len(failures),'flags',failures[:2])
 for k in ('expected','missed','unsupported','crossing_frames','shared','four_hands','min_mm','max_mm','min_palm_mm','max_palm_mm','finger_max_mm','min_patch_vertices','max_slip_mm','max_reach_loaded','reach_min_bend','release_min_bend','release_max_direction','max_wrist_step'):
  vals=[r[k]for r in doors];print(k,min(vals),max(vals),sum(vals)if k in ['expected','missed','shared','four_hands']else '')
 if not tag:
  assert len(doors)==43 and len({(r['street'],r['house'],r['rates'])for r in doors if r['fps']==30})==40
  assert not failures
  for day in ('G1-30','G2-30','L1-30','L2-30','G1-60'):
   timeline={(r['frame'],r['house']) for r in frames if r['run'].startswith(day+'-')}
   log={(int(r['frame']),int(r['house']))for p in (out/'Checks').glob(day+'-*visit.csv')for r in load(p)if int(r['house'])<=10}
   assert log==timeline,(day,len(log),len(timeline))
if __name__=="__main__":combine(sorted((src/(sys.argv[1]if len(sys.argv)>1 else 'Review')).glob('*.csv')),len(sys.argv)>1)
