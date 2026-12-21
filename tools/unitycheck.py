#!/usr/bin/env python3
"""Compile the Unity scripts in a lesson against tools/stubs/*.cs (a model of the Unity API and the DOTS packages).

  python3 tools/unitycheck.py unity-basics ...

A fence written as ```csharp unity is a complete Unity script; all of a lesson's unity fences are
compiled together as C# 9 (the version Unity uses), warnings as errors. Other fences are ignored.
The stub only has the shapes of Unity's types, so this proves the code compiles, not that it behaves.
"""
import re, shutil, subprocess, sys, tempfile, pathlib
ROOT = pathlib.Path(__file__).resolve().parent.parent
STUB = ROOT / 'tools/stubs/Unity.cs'
FENCE = re.compile(r'```csharp unity[^\n]*\n(.*?)\n```', re.S)
CSPROJ = '''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework><OutputType>Library</OutputType><LangVersion>9.0</LangVersion>
    <Nullable>disable</Nullable><ImplicitUsings>disable</ImplicitUsings><TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
    <NoWarn>CS0649;CS0414;CS0169;CS8632</NoWarn><DefineConstants>$(DefineConstants);UNITY_EDITOR</DefineConstants>
  </PropertyGroup>
</Project>'''
bad = 0
for slug in sys.argv[1:]:
    src = (ROOT / f'src/pages/lessons/{slug}.mdx').read_text()
    blocks = FENCE.findall(src)
    work = pathlib.Path(tempfile.gettempdir()) / f'koc-unity-{slug}'
    shutil.rmtree(work, ignore_errors=True); work.mkdir(parents=True)
    (work / 'Check.csproj').write_text(CSPROJ)
    for stub in sorted(STUB.parent.glob('*.cs')): shutil.copy(stub, work / stub.name)
    for i, b in enumerate(blocks): (work / f'Script{i + 1}.cs').write_text(b)
    r = subprocess.run(['dotnet', 'build', '-nologo', '-v', 'q', '-clp:NoSummary'], cwd=work, capture_output=True, text=True)
    errs = sorted(set(l.strip().replace(str(work) + '/', '') for l in r.stdout.splitlines() if ': error' in l or ': warning' in l))
    print(f'{slug}: {len(blocks)} Unity scripts, {"ok" if r.returncode == 0 and not errs else "FAILED"}')
    for e in errs: print('  ', e)
    bad += r.returncode != 0
sys.exit(1 if bad else 0)
