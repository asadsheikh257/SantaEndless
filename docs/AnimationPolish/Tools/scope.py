from data import *
import subprocess
def git(*args):return subprocess.check_output(['git',*args]).decode().splitlines()
if __name__=='__main__':
 paths=git('diff','--cached','--name-only')
 name='docs/AnimationPolish/CHANGED_FILES_REGISTER.csv'
 rows=[['path','purpose','bytes','sha256_working_file']]
 for path in sorted(set(paths+[name])):
  p=Path(path)
  if path.startswith('Assets/'):
   assert path in [a['path']for a in load(E/'Preservation.json')['diff']]
   role='Native normal-run tree cadence' if path.endswith('.controller') else p.stem
  elif path=='docs/AnimationRefresh/README.md':role='Repair baseline image link'
  else:
   assert path.startswith('docs/AnimationPolish/')
   role='Editor evidence' if '/Evidence/'in path else 'Offline or Editor harness' if '/Tools/'in path else 'Report'
  rows.append([path,role,p.stat().st_size if path!=name else '',digest(p)if path!=name else 'self'])
 save('CHANGED_FILES_REGISTER.csv',rows)
 print('Scope OK',len(paths))
 for p in list(D.glob('*.md'))+[Path('docs/AnimationRefresh/README.md')]:
  for link in re.findall(r'\]\(([^)]+)\)',p.read_text(encoding='utf-8-sig')):
   if '://' in link:continue
   assert (p.parent/link).exists(),(p,link)
 for folder in ['Videos','Profiler','Screenshots']:
  for p in (E/folder).glob('*'):
   assert p.as_posix()in paths and p.stat().st_size<100*1024*1024,p
 print('Links, media and size checks passed')
