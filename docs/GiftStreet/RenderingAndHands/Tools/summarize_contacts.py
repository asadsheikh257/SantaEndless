"""Select problem frames from StreetTrace CSV. This never grants visual approval."""
import argparse,csv,itertools,math,sys
from pathlib import Path
def phase(t):
    for end, name in ((0,"walk"),(.62,"turn"),(2.8,"knock"),(4.85,"approach"),(6.12,"offer"),
                      (6.62,"shared"),(7.10,"release"),(8.24,"draw_in"),(9.6,"reaction"),
                      (10.94,"wave"),(12.1,"retreat")):
        if t < end:return name
    return "close"

def analyze(src, dest, expected):
    roles=('santa','resident')
    regions=('left_hand','right_hand','left_forearm','right_forearm','torso')
    keys=set(itertools.product(roles,regions))
    worst={}
    coverage=set()
    seen=set()
    previous=None
    frames=0
    for frame,rr in itertools.groupby(csv.DictReader(src),lambda r:int(r['frame'])):
        rows=list(rr)
        if len(rows)!=10 or {(r['role'],r['region']) for r in rows}!=keys:
            raise ValueError(f'Incomplete sample at {frame}')
        if previous is not None and frame!=previous+1: raise ValueError(f'Trace gap before {frame}')
        previous=frame
        frames+=1
        house=int(rows[0]['house'])
        t=float(rows[0]['visitSec'])
        if house not in expected or not math.isfinite(t): raise ValueError(f'Bad house or time at {frame}')
        seen.add(house)
        part=phase(t)
        coverage.add((house,part))
        for r in rows:
            if int(r['samples'])<1 or int(r['house'])!=house or float(r['visitSec'])!=t:
                raise ValueError(f'Invalid coverage at frame {frame}')
            role,region=r['role'],r['region']
            def note(metric,key,vertex,gap=False):
                val=float(r[key])
                if not math.isfinite(val) or int(r[vertex])<0: raise ValueError(f'Invalid probe at {frame}')
                k=(house,part,role,region,metric)
                score=-val if gap else val
                if k not in worst or score<worst[k][0]:
                    worst[k]=(score,frame,t,val,r[vertex])
            note('deepest_box','minBoxMm','minBoxVertex')
            if region!='torso':note('deepest_own_torso','minOwnTorsoMm','minOwnTorsoVertex')
            support=(role=='resident' and t>=6.12) or (role=='santa' and t<=6.62 and
                        (region=='left_hand' or t<=-.24 or t>=4.85))
            if region.endswith('_hand') and support:
                note('largest_support_gap','minBoxMm','minBoxVertex',True)
    if seen!=set(expected): raise ValueError('Wrong set of houses')
    phases={'walk','turn','knock','approach','offer','shared','release','draw_in','reaction','wave','retreat','close'}
    missing=set(itertools.product(expected,phases))-coverage
    if missing: raise ValueError('Missing phases '+str(sorted(missing)))
    out=csv.writer(dest)
    out.writerow('house,phase,role,region,metric,frame,visitSec,signedMm,vertex'.split(','))
    for k in sorted(worst):
        out.writerow((*k,*worst[k][1:]))
    return frames,len(worst)
if __name__=='__main__':
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument('trace',type=Path)
    ap.add_argument('summary',type=Path)
    ap.add_argument('--houses',default='1,2,3,4,5,6,7,8,9,10')
    a=ap.parse_args()
    import io
    out=io.StringIO()
    with a.trace.open(encoding='utf-8-sig',newline='') as f:
        frames,n=analyze(f,out,[int(x) for x in a.houses.split(',')])
    with a.summary.open('x',newline='',encoding='utf-8') as f:f.write(out.getvalue())
    print(f'{frames} complete samples. Review {n} extrema with the native frames. No visual approval inferred.')
