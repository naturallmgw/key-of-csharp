#!/usr/bin/env python3
"""Build and run every <Run> block in the lessons with the real .NET 10 SDK and compare with the output shown.

  python3 tools/check.py                 # all lessons
  python3 tools/check.py linq ...        # only these slugs
  python3 tools/check.py --fill linq     # write real output into output fences that say FILL

A <Run> holds a ```csharp fence, then a ```text fence with what it prints.
Props read here: stdin ("\\n" between lines), check ("skip" to only build, "nowarn" to allow warnings, "release" for Release builds).
Each program is built as a .NET 10 file-based app (top-level statements, implicit usings, nullable on).
Also checks that every <Fig name> exists and every <Quiz> answer index is in range, and counts exercises and solutions.
"""
import json, os, re, subprocess, sys, tempfile, pathlib, concurrent.futures as cf
FILL = '--fill' in sys.argv
ROOT = pathlib.Path(__file__).resolve().parent.parent
LES = ROOT / 'src/pages/lessons'
FIGS = ROOT / 'src/figs'
RUN = re.compile(r'<Run\b((?:[^>"\']|"[^"]*"|\'[^\']*\')*)>(.*?)</Run>', re.S)
PROP = re.compile(r'(\w+)=(?:"([^"]*)"|\'([^\']*)\')')
FENCE = re.compile(r'```(\w+)[^\n]*\n(.*?)\n```', re.S)

def run_one(code, props):
    """Returns (error or None, output text, exit code)."""
    with tempfile.TemporaryDirectory() as d:
        f = os.path.join(d, 'Program.cs')
        open(f, 'w').write(code + '\n')
        # Behave like a normal `dotnet new console` project, not a file-based app (which turns on Native AOT checks).
        open(os.path.join(d, 'Directory.Build.props'), 'w').write('<Project><PropertyGroup><PublishAot>false</PublishAot></PropertyGroup></Project>')
        cfg = ['-c', 'Release'] if 'release' in props.get('check', '') else []
        r = subprocess.run(['dotnet', 'build', f] + cfg, capture_output=True, text=True, cwd=d)
        msgs = sorted(set(l.strip().split(' [')[0].replace(d + '/', '') for l in (r.stdout + r.stderr).splitlines() if re.search(r'(warning|error) [A-Z]+\d+', l)))
        dll = re.search(r'Program -> (\S+\.dll)', r.stdout)
        if r.returncode:
            return ('does not build\n' + ('\n'.join(msgs) or (r.stdout + r.stderr)[-1500:]), '', 0)
        if msgs and 'nowarn' not in props.get('check', ''):
            return ('warnings\n' + '\n'.join(msgs), '', 0)
        if props.get('check', '').startswith('skip'):
            return (None, None, 0)
        try:
            p = subprocess.run(['dotnet', dll.group(1)], input=props.get('stdin', '').replace('\\n', '\n'),
                               capture_output=True, text=True, timeout=60, cwd=d, env={**os.environ, 'DOTNET_CLI_TELEMETRY_OPTOUT': '1'})
        except subprocess.TimeoutExpired:
            return ('timed out', '', 0)
        got = (p.stdout + p.stderr).rstrip().replace(f, 'Program.cs').replace(d + '/', '')
        subprocess.run(['rm', '-rf', os.path.dirname(os.path.dirname(os.path.dirname(dll.group(1))))])
        return (None, got, p.returncode)

def check_file(path):
    src = path.read_text()
    errs, fills, jobs = [], [], []
    for m in RUN.finditer(src):
        props = {k: a or b for k, a, b in PROP.findall(m.group(1))}
        fences = FENCE.findall(m.group(2))
        title = props.get('title', '?')
        if len(fences) < 2 or fences[0][0] != 'csharp':
            errs.append(f'{title}: needs a ```csharp fence and an output fence'); continue
        jobs.append((m, props, title, fences[0][1], fences[1][1]))
    with cf.ThreadPoolExecutor(4) as ex:
        results = list(ex.map(lambda j: run_one(j[3], j[1]), jobs))
    for (m, props, title, code, want), (err, got, rc) in zip(jobs, results):
        if err: errs.append(f'{title}: {err}'); continue
        if got is None:
            if want.strip() == 'FILL': errs.append(f'{title}: check="skip" output must be written by hand')
            continue
        if FILL and want.strip() == 'FILL':
            fills.append((m.group(0), m.group(0).replace('```text\nFILL\n```', '```text\n' + got + '\n```', 1)))
            print(f'--- {title} (exit {rc})\n{got}')
        elif got != want.rstrip():
            errs.append(f'{title}: output differs (exit {rc})\n--- shown\n{want.rstrip()}\n--- got\n{got}')
    for block in re.findall(r'<Callout[^>]*>(.*?)</Callout>', src, re.S):
        if re.search(r'[{}]', block): errs.append('a Callout contains { or }: write &#123; and &#125; instead')
    for cap in re.findall(r'caption="([^"]*)"', src):
        if re.search(r'[{}]', cap): errs.append('a Fig caption contains { or }')
    for name in re.findall(r'<Fig name="([^"]+)"', src):
        if not (FIGS / f'{name}.svg').exists(): errs.append(f'missing figure {name}')
    nq = 0
    for q in re.findall(r'<Quiz q=\{(\[.*?\])\}\s*/>', src, re.S):
        try:
            data = json.loads(subprocess.run(['node', '-e', f'process.stdout.write(JSON.stringify({q}))'], capture_output=True, text=True).stdout)
            for x in data:
                nq += 1
                if not (0 <= x['a'] < len(x['o'])): errs.append(f'quiz answer out of range: {x["q"]}')
        except Exception as e:
            errs.append(f'quiz does not parse: {e}')
    if fills:
        for a, b in fills: src = src.replace(a, b, 1)
        path.write_text(src)
    return len(jobs), nq, src.count('<div class="ex">'), src.count('<details>'), errs

def main():
    only = set(a for a in sys.argv[1:] if not a.startswith('--'))
    bad = 0
    for path in sorted(LES.glob('*.mdx')):
        if only and path.stem not in only: continue
        n, nq, nex, sol, errs = check_file(path)
        print(f'{path.stem}: {n} programs, {nq} quiz questions, {nex} exercises, {sol} solutions, {len(errs)} problems')
        for e in errs: print('  ' + e.replace('\n', '\n    '))
        bad += len(errs)
    sys.exit(1 if bad else 0)

main()
