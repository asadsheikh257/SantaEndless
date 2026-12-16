from data import *
d=load(R/'SoleProbe.json')
def sat(x):return max(0,min(x,1))
def contact(t,a,b,c,e):
 w=min(sat((t-a)/(b-a)),sat((t-e)/(c-e)));return w*w*(3-2*w)
for motion in ['run','slide']:
 results=[]
 for r in d:
  if not r[motion]:continue
  t=r['normalizedTime']%1
  lift=.022*contact(t,.245,.31,.51,.56) if motion=='run'else .015*contact(t,.09,.15,.27,.36)+.005*contact(t,.26,.32,.45,.5)+.027*contact(t,.43,.56,.59,.65)
  results.append((r['y']+lift,t,r['y']))
 print(motion,sorted(results)[:6])
