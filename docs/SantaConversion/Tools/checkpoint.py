from pathlib import Path
import os,sys,json,hashlib,zipfile,subprocess,winreg,base64,ctypes,datetime
from ctypes import wintypes
ROOT=Path(__file__).resolve().parents[3]
OUT=Path(os.environ['TEMP'])/'SantaConversion_20261210'/'PrivateRecovery'
OUT.mkdir(parents=True,exist_ok=True)
KEY=r'Software\Unity\UnityEditor\DefaultCompany\SheruKiAseiTesi'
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
    paths=[p for root in ['Assets','Packages','ProjectSettings'] for p in (ROOT/root).rglob('*') if p.is_file()]
    manifest=[dict(path=p.relative_to(ROOT).as_posix(),bytes=p.stat().st_size,sha256=hashlib.sha256(p.read_bytes()).hexdigest())for p in paths]
    archive=OUT/'Current_Project_Before_Santa.zip'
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
    write(ROOT/'docs/SantaConversion/Evidence/SAVE_RESTORATION.json',result);print(json.dumps(result))
elif mode=='brand-before':
    target=KEY.rsplit('\\',1)[0]+r'\Santa Endless Runner'
    destination=OUT/'Santa_Editor_Namespace_Before.json'
    if destination.exists():raise RuntimeError('Do not overwrite the target namespace checkpoint')
    prior=values(target)
    write(destination,dict(key=target,values=prior))
    print(json.dumps(dict(existingDestinationValues=len(prior),checkpointed=True)))
elif mode=='verify-brand':
    original=json.loads((OUT/'Saves_Before.json').read_text())['values']
    target=json.loads((OUT/'Santa_Editor_Namespace_Before.json').read_text())
    actual={r['name']:r for r in values(target['key'])}
    mismatches=sum(actual.get(row['name'])!=row for row in original)
    result=dict(originalLegacyNamespaceIdentical=values(KEY)==original,
                originalValues=len(original),destinationValues=len(actual),
                originalValueMismatches=mismatches,
                preexistingDestinationValues=len(target['values']),
                byteExactMigration=mismatches==0)
    write(ROOT/'docs/SantaConversion/Evidence/EDITOR_SAVE_NAMESPACE_VERIFICATION.json',result)
    print(json.dumps(result))
elif mode=='restore-brand':
    target=json.loads((OUT/'Santa_Editor_Namespace_Before.json').read_text())
    if target['values']:raise RuntimeError('Existing target progress requires a separate restoration policy')
    prior=json.loads((OUT/'Saves_Before.json').read_text())['values']
    with winreg.CreateKeyEx(winreg.HKEY_CURRENT_USER,target['key'],0,winreg.KEY_SET_VALUE)as key:
        names={r['name']for r in prior}
        for row in values(target['key']):
            if row['name']not in names:winreg.DeleteValue(key,row['name'])
        for row in prior:
            data=base64.b64decode(row['data_base64']);buf=ctypes.create_string_buffer(data)
            assert adv.RegSetValueExW(int(key),row['name'],0,row['type'],buf,len(data))==0
    result=dict(identical=values(target['key'])==prior,values=len(prior),
                intent='Restore original progress in the new Editor display-name namespace after final visual validation')
    write(ROOT/'docs/SantaConversion/Evidence/FINAL_SANTA_SAVE_RESTORATION.json',result)
    print(json.dumps(result))
else:raise RuntimeError(mode)
