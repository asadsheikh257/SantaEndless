from pathlib import Path
import csv,statistics as st,json
D=Path('docs/ChaserValidation')
def read(p):return list(csv.DictReader(p.open(encoding='utf-8-sig')))
def F(r,k):return float(r[k])
out=[]
for p in (D/'Verification').glob('FootFinal_*_Feet.csv'):
 rows=read(p);g={r['frame']:r for r in read(p.with_name(p.name.replace('Feet','Ground')))}
 for side,phase in [('l',.4),('r',.9)]:
  for test,half,height in [('central',.045,None),('wider',.09,None),('road1cm',None,.01),('road2cm',None,.02),('road4cm',None,.04)]:
   pick=[]
   for r in rows:
    if r['state']!='-248335462' or r['ground']!='True' or r['roll']=='True' or r['board']=='True' or F(r,'phase')<.5 or abs(F(r,'x')-1.8*F(r,'lane'))>.05 or F(r,'y')>.06:continue
    if half is not None and abs(F(r,'phase')%1-phase)>half:continue
    if height is not None and float(g[r['frame']]['leftMin' if side=='l'else 'rightMin'])>height:continue
    pick.append(r)
   pairs=[(a,b)for a,b in zip(pick,pick[1:])if int(b['frame'])==int(a['frame'])+1]
   step=[abs(F(b,side+'z')-F(a,side+'z'))*1000 for a,b in pairs]
   lateral=[abs(F(b,side+'x')-F(a,side+'x'))*1000 for a,b in pairs]
   heelKey='leftHeelZ'if side=='l'else 'rightHeelZ'
   heels=[abs(float(g[b['frame']][heelKey])-float(g[a['frame']][heelKey]))*1000 for a,b in pairs]
   knee=[abs(F(b,side+'ky')-F(a,side+'ky'))*1000 for a,b in pairs]
   mins=[float(g[r['frame']]['leftMin' if side=='l'else 'rightMin']) for r in pick]
   out.append(dict(source=p.name,side=side,window=test,samples=len(pick),pairs=len(pairs),seconds=sum(F(b,'dt')for a,b in pairs),toeMeanMm=st.mean(step)if step else None,toeWorstMm=max(step,default=None),toeLateralMeanMm=st.mean(lateral)if lateral else None,heelProxyMeanMm=st.mean(heels)if heels else None,heelProxyWorstMm=max(heels,default=None),kneeVerticalWorstMm=max(knee,default=None),minMeshY=min(mins,default=None),status='SAMPLED'if len(pairs)>=5 else 'INCONCLUSIVE_SPARSE'))
with (D/'Verification/Contact120.csv').open('w',newline='')as f:
 w=csv.DictWriter(f,fieldnames=out[0]);w.writeheader();w.writerows(out)
print(json.dumps(out,indent=1))
