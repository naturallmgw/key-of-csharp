"""Refresh the sample output of check="skip" programs from a real local run.
Usage: python3 tools/fillskip.py <lesson-slug> [title-prefix ...]   (no titles = every skipped program)"""
import re, subprocess, sys
slug, wanted = sys.argv[1], sys.argv[2:]
path = f'src/pages/lessons/{slug}.mdx'
src = open(path).read()
pat = re.compile(r'<Run title="([^"]*)" check="skip">(.*?)```text\n.*?```', re.S)
titles = []
def repl(m):
    t = m.group(1)
    if wanted and not any(t.startswith(w) for w in wanted): return m.group(0)
    titles.append(t)
    return f'<Run title="{t}">{m.group(2)}```text\nFILL\n```'
open(path, 'w').write(pat.sub(repl, src))
out = subprocess.run(['python3', 'tools/check.py', '--fill', slug], capture_output=True, text=True).stdout
src = open(path).read()
for t in titles: src = src.replace(f'<Run title="{t}">', f'<Run title="{t}" check="skip">')
open(path, 'w').write(src)
print(out[-3000:])
