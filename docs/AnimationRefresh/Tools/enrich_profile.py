from pathlib import Path
import subprocess,json,sys
root=Path(__file__).resolve().parents[3];out=root/'docs/AnimationRefresh/Evidence/Profiler'
prefix=['C:/Users/Free Soul/AppData/Local/Unity/bin/unity.exe','command','--project-path',str(root),'--caller','plugin','--skill','unity-pipeline','--format','json']
def call(label,suffix,args):
    p=subprocess.run(prefix+args,cwd=root,capture_output=True,text=True,encoding='utf-8',errors='replace')
    (out/(label+'.'+suffix+'.json')).write_text(p.stdout,encoding='utf-8')
    if p.stderr:(out/(label+'.'+suffix+'.stderr.txt')).write_text(p.stderr,encoding='utf-8')
    if p.returncode:raise RuntimeError(suffix+': '+p.stderr[:200])
    rows=[json.loads(line)for line in p.stdout.splitlines()if line.strip()]
    return rows[0]if len(rows)==1 else rows
for label in sys.argv[1:]:
    session=call(label,'enrich_session',['diagnostics','profiler_session','--capture',str(out/(label+'.data')),'--confirm','true']);sid=session['sessionId']
    try:
        inventory=call(label,'counter_inventory',['diagnostics','profiler_counters','--session',sid])
        names=[r['name']for r in inventory['counters']if any(t in r['name'].lower()for t in ['draw calls','setpass','triangles','batches','texture memory','gc used','gc reserved','gc allocated','ui','canvas','vertices','total used memory','render textures'])]
        call(label,'counters',['diagnostics','profiler_counters','--session',sid,'--counters',','.join(dict.fromkeys(names)),'--per-frame','true'])
        for key in ['Canvas','GC.Collect','UnloadUnused','LayoutRebuilder','D3GUIManager.Update','D3Controller.UpdateAction','Animator','Animation','Skin','D3AnimationManager']:
            call(label,'markers_'+key.replace('.','_'),['diagnostics','profiler_markers','--session',sid,'--thread','all','--filter',key,'--sort','total','--limit','12'])
        if 'Transition' in label:
            summary=json.loads((out/(label+'.summary.json')).read_text(encoding='utf-8-sig'))
            for i,row in enumerate(sorted(summary['spikes'],key=lambda x:x['cpuMs'],reverse=True)[:3]):
                call(label,'spike_'+str(i),['diagnostics','profiler_frame','--session',sid,'--frame',str(row['frame'])])
    finally:call(label,'enrich_close',['diagnostics','profiler_close','--session',sid])
    print(json.dumps({'label':label,'exported':True}),flush=True)
