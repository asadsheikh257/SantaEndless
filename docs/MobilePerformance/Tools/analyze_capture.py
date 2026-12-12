"""Run supported live-Editor Profiler analysis commands; retain raw outputs and metadata."""
from pathlib import Path
import datetime, json, subprocess, sys
ROOT=Path(__file__).resolve().parents[3];DOC=ROOT/'docs/MobilePerformance';UNITY=r'C:/Users/Free Soul/AppData/Local/Unity/bin/unity.exe'
def call(name,args):
    full=['command','--project-path',str(ROOT),'--caller','plugin','--skill','unity-pipeline','--format','json']+args
    p=subprocess.run([UNITY]+full,capture_output=True,text=True,encoding='utf-8',errors='replace',creationflags=subprocess.CREATE_NO_WINDOW)
    raw=p.stdout;ext='.txt';data=None
    try:data=json.loads(raw);ext='.json'
    except ValueError:
        try:data=[json.loads(s)for s in raw.splitlines()if s.strip()];ext='.jsonl'
        except ValueError:pass
    output=DOC/'Evidence'/(name+ext);output.write_text(raw,encoding='utf-8')
    stderr=None
    if p.stderr:stderr=name+'.stderr.txt';(DOC/'Evidence'/stderr).write_text(p.stderr,encoding='utf-8')
    (DOC/'Evidence'/(name+'.command.json')).write_text(json.dumps({'utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'arguments':args,'exitCode':p.returncode,'output':output.name,'stderr':stderr},indent=2)+'\n')
    if p.returncode:raise RuntimeError(f'{name}: exit {p.returncode}: {p.stderr[:500]}')
    return data
if __name__=='__main__':
    label=sys.argv[1];capture=sys.argv[2];session=call(label+'_Session',['diagnostics','profiler_session','--','--capture',capture,'--confirm','true'])['sessionId']
    summary=call(label+'_Summary',['diagnostics','profiler_summary','--','--session',session,'--target-frame-ms','16.6667','--spikes','5'])
    call(label+'_Counters',['diagnostics','profiler_counters','--','--session',session,'--counters','Render/Draw Calls Count,Render/SetPass Calls Count,Render/Triangles Count,Render/Vertices Count,Render/Shadow Casters Count,Render/Visible Skinned Meshes Count,Memory/GC Allocated In Frame,Memory/GC Used Memory,Memory/GC Reserved Memory,Memory/Total Used Memory,Memory/Total Reserved Memory,Memory/Texture Memory,Memory/Mesh Memory,Memory/Material Count,Memory/Material Memory,Memory/Object Count,Memory/Profiler Used Memory','--per-frame','true'])
    excluded='WaitForTargetFPS,Gfx.WaitForPresentOnGfxThread,Gfx.WaitForGfxCommandsFromMainThread,EditorLoop,Profiler.ParseThreadData,Profiler.CollectEditorStats'
    call(label+'_Markers',['diagnostics','profiler_markers','--','--session',session,'--thread','all','--sort','self','--limit','30','--exclude',excluded])
    call(label+'_ScriptMarkers',['diagnostics','profiler_markers','--','--session',session,'--filter','D3','--sort','gc','--limit','25'])
    call(label+'_MedianFrame',['diagnostics','profiler_frame','--','--session',session,'--frame',str(summary['medianFrame']),'--limit','12','--exclude',excluded])
    call(label+'_WorstFrame',['diagnostics','profiler_frame','--','--session',session,'--frame',str(summary['spikes'][0]['frame']),'--limit','12','--exclude',excluded])
    print(json.dumps({'label':label,'session':session,'analyzed':summary['analyzedRange'],'cpu':summary['cpuFrameMs'],'render':summary['renderActiveMs'],'gpu':summary['gpuFrameMs'],'gc':summary['gcAllocBytes']}),flush=True)
