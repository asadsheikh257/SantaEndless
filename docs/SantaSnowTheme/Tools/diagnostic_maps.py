"""Unaltered source previews and measured UV overlays; never authors Snow artwork."""
import json, pathlib, math
from PIL import Image, ImageDraw
ROOT=pathlib.Path(__file__).resolve().parents[3]
DOC=ROOT/'docs/SantaSnowTheme'
rows=json.loads((DOC/'Evidence/ASSIGNMENT_AUDIT.json').read_text(encoding='utf-8-sig'))
meshes=json.loads((DOC/'Evidence/UV_MESHES.json').read_text(encoding='utf-8-sig'))
used={}
for row in rows:
    for tx in row['textures']:
        used.setdefault(tx['path'],{})[(row['meshGuid']+':'+str(row['meshLocalId']),row['slot'])]=True
summary=[]
for source,pairs in used.items():
    p=ROOT/source
    im=Image.open(p); rgba=im.convert('RGBA'); w,h=im.size
    stem=p.stem.replace(' ','_')
    for folder in ['SourcePreviews','UVLayouts']:(DOC/'Evidence'/folder).mkdir(exist_ok=True)
    im.save(DOC/'Evidence/SourcePreviews'/f'{stem}_Source.png')
    overlay=rgba.convert('RGB'); draw=ImageDraw.Draw(overlay); count={'up':0,'vertical':0,'underside':0}
    for (key,slot) in pairs:
        mesh=meshes[key]
        if not mesh.get('readable'):continue
        uv=mesh['uv']; verts=mesh['vertices']; indices=mesh['submeshes'][slot]['indices']
        for t in range(0,len(indices),3):
            a,b,c=[indices[t+j] for j in range(3)]
            va,vb,vc=[verts[i] for i in [a,b,c]]
            u=[vb[k]-va[k] for k in range(3)]; v=[vc[k]-va[k] for k in range(3)]
            cross=[u[1]*v[2]-u[2]*v[1],u[2]*v[0]-u[0]*v[2],u[0]*v[1]-u[1]*v[0]]
            norm=math.sqrt(sum(x*x for x in cross)); ny=cross[1]/norm if norm else 0
            role='up' if ny>.25 else 'underside' if ny<-.25 else 'vertical';count[role]+=1
            color={'up':'#FF5555','vertical':'#55FF88','underside':'#A0A0FF'}[role]
            points=[(uv[i][0]*w,(1-uv[i][1])*h) for i in [a,b,c]]
            draw.line(points+[points[0]], fill=color,width=1)
    overlay.save(DOC/'Evidence/UVLayouts'/f'{stem}_UV.png')
    summary.append({'source':source,'size':[w,h],'mode':im.mode,'alphaExtrema':rgba.getchannel('A').getextrema(),'meshSlotPairs':[list(k) for k in pairs],**count})
(DOC/'Evidence/UV_LAYOUT_SUMMARY.json').write_text(json.dumps({'legend':'Diagnostic only: red normal.y > .25, green vertical, purple underside; original UVs unchanged','sources':summary},indent=2),encoding='utf-8')
print(json.dumps({'sources':len(summary),'nativeMeshes':len(meshes),'unreadable':sum(not m.get('readable',False) for m in meshes.values())}))
