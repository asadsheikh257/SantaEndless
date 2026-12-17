"""Create the porch table directly from the fixed-step capture and the authoring index."""
from pathlib import Path
import csv,json
doc=Path('docs/GiftStreet/V1')
rows=list(csv.DictReader((doc/'TenHomes.csv').open()))
with (doc/'Doors.csv').open('w',newline='') as f:
 w=csv.writer(f)
 w.writerow('door family wish price reaction outfit scale heightBindMetres shots firstFrame lastFrame walkM hingeMinProxyM knock1ErrorM knock2ErrorM knock3ErrorM carryPeakM sharedPeakM guestPeakM contactFrames headsInFrame image'.split())
 for i,family in enumerate('Patels Okafors Chens Riveras Khans Bell Ahmeds Silvas Parks Morenos'.split()):
  rr=[r for r in rows if int(r['door'])==i]
  def at(r):return float(r['elapsed'])
  def dist(phase,fields):return max(float(r[k]) for r in rr if phase(at(r)) for k in fields)
  impacts=[min(float(r['knock']) for r in rr if abs(at(r)-.62-t)<.039) for t in [.0649,.2694,.5039]]
  shared=[r for r in rr if 6.12<=at(r)<=6.62]
  h=[1,.944,1.045,1.02,.963,1.034,.99,.973][i%8]
  w.writerow([i+1,family,'chocolates bear car football train chocolates bear car football bicycle'.split()[i],
     [0,100,150,200,300,50,100,150,200,500][i],'Delight Surprise Happy Nod ThankYou Happy Delight ThankYou Surprise Nod'.split()[i],
     'resident'+str(i%8)+('Cap' if i>=8 else ''),h,round(h*(1.811 if i%2==0 else 1.767),3),
     len(set(r['shot'] for r in rr)),rr[0]['output'],rr[-1]['output'],round((-at(rr[0])+(1/30 if i==0 else 0))*1.48,3),
     min(float(r['hingeClearance']) for r in rr),*impacts,dist(lambda x:x<6.12,['santaL']),
     dist(lambda x:6.12<=x<=6.62,'santaL santaR guestL guestR'.split()),dist(lambda x:6.12<=x,['guestL','guestR']),
     len(shared),all(float(r['screenXmin'])>.01 and float(r['screenXmax'])<.99 for r in shared),'TenHomes-'+str(i+1)+'.jpg'])
