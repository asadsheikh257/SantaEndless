"""Standalone .NET 8 checks for the review revision. No Unity data is written."""
import argparse
import pathlib
import shutil
import subprocess
import tempfile

def main():
    here = pathlib.Path(__file__).resolve().parent
    parser = argparse.ArgumentParser()
    parser.add_argument('--project', type=pathlib.Path, default=here.parents[3] if len(here.parents) >= 4 else None)
    root = parser.parse_args().project
    if not root or not (root / 'Assets/SantaGiftStreet/Runtime/GiftBook.cs').is_file():
        parser.error('Supply --project with the path to the patched SantaEndless root.')
    if not shutil.which('dotnet'):
        parser.error('Install .NET 8 SDK or use the included native Editor accounting checks.')
    with tempfile.TemporaryDirectory(prefix='SantaGiftTests_') as name:
        folder = pathlib.Path(name)
        for filename in ['Program.cs','Doubles.cs','FlowQA.csproj']:
            shutil.copyfile(here / (filename + '.txt'), folder / filename)
        subprocess.run(['dotnet', 'build', 'FlowQA.csproj', '-p:GameRoot='+str(root.resolve()),
                        '--nologo','--verbosity','quiet'],check=True,cwd=folder)
        subprocess.run(['dotnet',str(folder/'bin/Debug/net8.0/FlowQA.dll')],check=True,cwd=folder)

if __name__=='__main__':
    main()
