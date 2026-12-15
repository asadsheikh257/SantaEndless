from pathlib import Path
import subprocess,json,sys,time
root=Path(__file__).resolve().parents[4];out=root/'docs/SantaUI/CorrectionPass_256a3e9a/Evidence/Profiler'
direction=sys.argv[1];assert direction in ['HomeToGame','GameToHome'];label='after_Transition_'+direction
prefix=['C:/Users/Free Soul/AppData/Local/Unity/bin/unity.exe','command','--project-path',str(root),'--caller','plugin','--skill','unity-pipeline','--format','json']
def call(suffix,args):
 p=subprocess.run(prefix+args,cwd=root,capture_output=True,text=True,encoding='utf-8',errors='replace');(out/(label+'.'+suffix+'.json')).write_text(p.stdout,encoding='utf-8')
 if p.stderr:(out/(label+'.'+suffix+'.stderr.txt')).write_text(p.stderr,encoding='utf-8')
 if p.returncode:raise RuntimeError(suffix+': '+p.stderr[:200])
 rows=[json.loads(x)for x in p.stdout.splitlines()if x.strip()];return rows[0]if len(rows)==1 else rows
(root/'Temp/SantaCorrection_ProfileTag.txt').write_text(label+'|before');call('checkpoint',['script','eval','--file','docs/SantaUI/CorrectionPass_256a3e9a/Tools/ProfileCheckpoint.cs'])
path=out/(label+'.data');call('record',['diagnostics','profiler_record','--frames','300','--areas','CPU,Rendering,Memory,UI','--callstacks','none','--output-path',str(path),'--timeout-seconds','60'])
(root/'Temp/SantaCorrection_Transition.txt').write_text(direction);call('action',['script','run','--file','docs/SantaUI/CorrectionPass_256a3e9a/Tools/TransitionProbe.generated.cs','--entry','TransitionProbe.Run','--timeout','150'])
end=time.monotonic()+70
while True:
 time.sleep(.4);status=call('status',['diagnostics','profiler_record_status'])
 if status['status']=='completed':break
 if status['status']in ['failed','interrupted']or time.monotonic()>end:raise RuntimeError(status)
call('freeze',['editor.playmode','pause']);s=call('session',['diagnostics','profiler_session','--capture',str(path),'--confirm','true']);sid=s['sessionId']
try:
 summary=call('summary',['diagnostics','profiler_summary','--session',sid,'--spikes','10'])
 call('markers',['diagnostics','profiler_markers','--session',sid,'--thread','all','--sort','total','--limit','30'])
finally:call('close',['diagnostics','profiler_close','--session',sid])
print(json.dumps({'direction':direction,'bytes':path.stat().st_size,'cpu':summary['cpuFrameMs'],'gc':summary['gcAllocBytes']}))
