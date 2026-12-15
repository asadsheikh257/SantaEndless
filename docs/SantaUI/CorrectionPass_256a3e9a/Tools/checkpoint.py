from pathlib import Path
import os,sys,json,hashlib,zipfile,subprocess,winreg,base64,ctypes,datetime
from ctypes import wintypes
ROOT=Path(__file__).resolve().parents[4]
OUT=Path('D:/Projects/SantaEndless_Backups/BeforeUICorrections_20261215_0915Z')
OUT.mkdir(parents=True,exist_ok=True)
KEY=r'Software\Unity\UnityEditor\DefaultCompany\Santa Endless Runner'
adv=ctypes.WinDLL('advapi32',use_last_error=True)
adv.RegQueryValueExW.argtypes=[wintypes.HKEY,wintypes.LPCWSTR,wintypes.LPDWORD,wintypes.LPDWORD,ctypes.c_void_p,wintypes.LPDWORD]
adv.RegSetValueExW.argtypes=[wintypes.HKEY,wintypes.LPCWSTR,wintypes.DWORD,wintypes.DWORD,ctypes.c_void_p,wintypes.DWORD]
def values(key_path=KEY):
    result=[]
    try:
        with winreg.OpenKey(winreg.HKEY_CURRENT_USER,key_path,0,winreg.KEY_READ) as key:
            for i in range(winreg.QueryInfoKey(key)[1]):
                name=winreg.EnumValue(key,i)[0]; kind=wintypes.DWORD(); size=wintypes.DWORD()
                assert adv.RegQueryValueExW(int(key),name,None,ctypes.byref(kind),None,ctypes.byref(size))==0
                buf=ctypes.create_string_buffer(size.value)
                assert adv.RegQueryValueExW(int(key),name,None,ctypes.byref(kind),buf,ctypes.byref(size))==0
                result.append(dict(name=name,type=kind.value,data_base64=base64.b64encode(buf.raw[:size.value]).decode()))
    except FileNotFoundError:pass
    return sorted(result,key=lambda v:v['name'])
def write(p,obj):p.write_text(json.dumps(obj,indent=2),encoding='utf-8')
mode=sys.argv[1]
if mode=='start':
    before=OUT/'Saves_Before.json'
    if before.exists():raise RuntimeError('Do not overwrite the original snapshot')
    write(before,dict(key=KEY,values=values()))
    branch=subprocess.check_output(['git','branch','--show-current'],cwd=ROOT,text=True).strip()
    base=subprocess.check_output(['git','rev-parse','HEAD'],cwd=ROOT,text=True).strip()
    status=subprocess.check_output(['git','status','--porcelain=v1','--untracked-files=all'],cwd=ROOT,text=True)
    write(OUT/'Git_Before.json',dict(branch=branch,base=base,status=status))
    import shutil
    shutil.copytree(ROOT/'UserSettings',OUT/'UserSettings',dirs_exist_ok=True)
    paths=[p for root in ['Assets','Packages','ProjectSettings'] for p in (ROOT/root).rglob('*') if p.is_file()]
    manifest=[dict(path=p.relative_to(ROOT).as_posix(),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest())for p in paths]
    archive=OUT/'Project_Before_UI.zip'
    with zipfile.ZipFile(archive,'x',zipfile.ZIP_DEFLATED,compresslevel=3) as z:
        for p in paths:z.write(p,p.relative_to(ROOT).as_posix())
    with zipfile.ZipFile(archive)as z:
        assert z.testzip() is None
        for row in manifest:assert hashlib.sha256(z.read(row['path'])).hexdigest()==row['sha256']
    write(OUT/'Project_Inputs_Before.json',manifest)
    print(json.dumps(dict(files=len(paths),archive=str(archive),sha256=hashlib.sha256(archive.read_bytes()).hexdigest(),saves=len(values()),base=base,branch=branch,verified=True)))
elif mode=='restore':
    saved=json.loads((OUT/'Saves_Before.json').read_text())
    target=saved['key'];prior=saved['values']
    with winreg.CreateKeyEx(winreg.HKEY_CURRENT_USER,target,0,winreg.KEY_SET_VALUE)as key:
        names={r['name']for r in prior}
        for r in values(target):
            if r['name']not in names:winreg.DeleteValue(key,r['name'])
        for row in prior:
            data=base64.b64decode(row['data_base64']);buf=ctypes.create_string_buffer(data)
            assert adv.RegSetValueExW(int(key),row['name'],0,row['type'],buf,len(data))==0
    result=dict(identical=values(target)==prior,values=len(prior))
    write(ROOT/'docs/SantaUI/CorrectionPass_256a3e9a/Evidence/SAVE_RESTORATION.json',result);print(json.dumps(result))

elif mode=='verify':
    saved=json.loads((OUT/'Saves_Before.json').read_text())
    current=values(saved['key'])
    result=dict(identical=current==saved['values'],values=len(current),expectedValues=len(saved['values']),method='Read-only raw registry comparison after typed cache restoration and exact raw-value restoration; no project reload performed')
    write(ROOT/'docs/SantaUI/CorrectionPass_256a3e9a/Evidence/SAVE_RESTORATION_FINAL_READBACK.json',result)
    print(json.dumps(result))
    if not result['identical']:raise RuntimeError('Original raw preferences differ after reload')
else:raise RuntimeError(mode)
