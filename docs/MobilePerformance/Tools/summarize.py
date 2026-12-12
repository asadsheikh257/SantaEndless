"""Build a compact measured comparison from native Profiler exports, never from inventories."""
import csv,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[3];DOC=ROOT/'docs/MobilePerformance';E=DOC/'Evidence'
KEYS=['EditorFrameMs','TotalMs/Main Thread/PlayerLoop','TotalMs/Main Thread/UpdateScene','TotalMs/Main Thread/RenderPlayModeViewCameras','TotalMs/Main Thread/EditorLoop','CPU Main Thread Active Time','CPU Render Thread Active Time','GPUAlignedMs','Draw Calls Count','SetPass Calls Count','Triangles Count','Vertices Count','GC Allocated In Frame','GC Used Memory','Total Used Memory','Texture Memory','Mesh Memory','Material Count','Object Count','Visible Skinned Meshes Count','Shadow Casters Count','Audio Used Memory','Physics Used Memory','Static Colliders','Physics Queries']
def read(path):return json.loads(path.read_text(encoding='utf-8-sig'))
def main():
    rows=[]
    for p in sorted(E.glob('*_NativeAnalysis.json')):
        d=read(p);label=d['label'];
        if not label.startswith(('before_','retained60','delivered_','endless_before_verified')):continue
        context=E/(label+'_Context.json');c=read(context) if context.exists() else {}
        before=c.get('before',{});after=c.get('after',{});bg=before.get('game') or {};ag=after.get('game') or {}
        for key in KEYS:
            m=d['metrics'].get(key)
            status='retained rendering/music/hotpath; shadow 60; captured before final deferred-player initialization guard'if label.startswith('retained60')else'intermediate scripts/music; shadow 150; original material flags'if label.startswith('delivered_')else'baseline'if label.startswith(('before_','endless_before_verified'))else'rejected or diagnostic instancing experiment; not delivery'
            if m:rows.append(dict(label=label,configurationStatus=status,phase=c.get('phase',''),scenario=c.get('scenario',''),width=c.get('width',720),height=c.get('height',1280),seed=c.get('seed',''),sourceFrameStart=c.get('sourceFrameStart',''),sourceFrameEnd=c.get('sourceFrameEnd',''),gameTimeStart=c.get('gameTimeStart',''),gameTimeEnd=c.get('gameTimeEnd',''),distanceStart=bg.get('distance',''),distanceEnd=ag.get('distance',''),speedStart=bg.get('speed',''),speedEnd=ag.get('speed',''),lifeEnd=ag.get('life',''),metric=key,**m,evidence=p.relative_to(DOC).as_posix()))
    if rows:
        with (DOC/'BEFORE_AFTER.csv').open('w',newline='',encoding='utf-8') as f:
            w=csv.DictWriter(f,fieldnames=rows[0].keys());w.writeheader();w.writerows(rows)
    for p in sorted(E.glob('before_*_NativeAnalysis.json')):
        d=read(p);out={k:round(d['metrics'][k]['median'],3) for k in KEYS[:16] if k in d['metrics']};print(d['label'],d['analyzed'],out)
    for name in ['before_Ordinary_720','before_Magnet_720']:
        p=E/(name+'_NativeAnalysis.json')
        if p.exists():
            d=read(p);print(name,'script direct allocations', {k:v for k,v in d['directGcBytes'].items() if 'D3' in k});print('waits', {k:v for k,v in d['metrics'].items() if any(t in k for t in ['WaitForTargetFPS','Gfx.WaitForPresent','Gfx.WaitForGfxCommands','Profiler.ParseThreadData']) and k.startswith('TotalMs/')})
if __name__=='__main__':main()
