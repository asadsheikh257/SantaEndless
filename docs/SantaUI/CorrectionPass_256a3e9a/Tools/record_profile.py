from pathlib import Path
import subprocess,json,sys,time,datetime
root=Path(__file__).resolve().parents[4];doc=root/'docs/SantaUI/CorrectionPass_256a3e9a';out=doc/'Evidence/Profiler';out.mkdir(parents=True,exist_ok=True)
label=sys.argv[1];frames=int(sys.argv[2])if len(sys.argv)>2 else 180;stacks=sys.argv[3]if len(sys.argv)>3 else'none'
prefix=['C:/Users/Free Soul/AppData/Local/Unity/bin/unity.exe','command','--project-path',str(root),'--caller','plugin','--skill','unity-pipeline','--format','json']
calls=[]
def call(suffix,args):
    p=subprocess.run(prefix+args,cwd=root,capture_output=True,text=True,encoding='utf-8',errors='replace')
    (out/(label+'.'+suffix+'.json')).write_text(p.stdout,encoding='utf-8')
    if p.stderr:(out/(label+'.'+suffix+'.stderr.txt')).write_text(p.stderr,encoding='utf-8')
    calls.append(dict(utc=datetime.datetime.now(datetime.timezone.utc).isoformat(),args=args,exit=p.returncode))
    (out/(label+'.commands.json')).write_text(json.dumps(calls,indent=2),encoding='utf-8')
    if p.returncode:raise RuntimeError(suffix+': '+p.stderr[:500])
    records=[json.loads(line)for line in p.stdout.splitlines()if line.strip()]
    return records[0]if len(records)==1 else records
def checkpoint(phase):
    (root/'Temp/SantaCorrection_ProfileTag.txt').write_text(label+'|'+phase)
    return call(phase+'.command',['script','eval','--file','docs/SantaUI/CorrectionPass_256a3e9a/Tools/ProfileCheckpoint.cs','--timeout','60'])
checkpoint('before')
capture=out/(label+'.data')
start=call('record',['diagnostics','profiler_record','--frames',str(frames),'--areas','CPU,Rendering,Memory,UI','--callstacks',stacks,'--output-path',str(capture),'--timeout-seconds','60'])
end=time.monotonic()+80
while True:
    time.sleep(.4)
    status=call('status',['diagnostics','profiler_record_status'])
    if status['status']=='completed':break
    if status['status']in['failed','interrupted','unreadable','malformed']or time.monotonic()>end:raise RuntimeError(status)
call('freeze',['editor.playmode','pause']);checkpoint('after')
session=call('session',['diagnostics','profiler_session','--capture',str(capture),'--confirm','true'])
sid=session['sessionId']
summary=call('summary',['diagnostics','profiler_summary','--session',sid,'--sort','gc','--spikes','5'])
markers=call('markers',['diagnostics','profiler_markers','--session',sid,'--thread','all','--sort','gc','--limit','30'])
if isinstance(markers,dict):markers=[markers]
if stacks!='none':
    for i,row in enumerate(markers[:12]):
        heavy=row.get('heaviestGc')
        if heavy:
            call('allocation_'+str(i),['diagnostics','profiler_sample','--session',sid,'--frame',str(heavy['frame']),'--thread',heavy['thread'],'--sample-id',str(heavy['sampleId']),'--callstacks','true','--max-children','8'])
call('close',['diagnostics','profiler_close','--session',sid])
print(json.dumps(dict(label=label,frames=status.get('framesSaved'),bytes=capture.stat().st_size,cpu=summary.get('cpuFrameMs'),gc=summary.get('gcAllocBytes'),top=[dict(name=r['name'],gc=r.get('gcAllocBytes'))for r in markers[:5]])))
