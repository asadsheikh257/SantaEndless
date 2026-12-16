from pathlib import Path
import subprocess,json,sys,time,datetime
root=Path(__file__).resolve().parents[3];doc=root/'docs/AnimationPolish';out=doc/'Evidence/Profiler';out.mkdir(parents=True,exist_ok=True)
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
    return call(phase+'.command',['script','eval','--file','docs/AnimationPolish/Tools/ProfileCheckpoint.cs','--timeout','60'])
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
print(status)
