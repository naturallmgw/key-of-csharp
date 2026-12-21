#!/usr/bin/env python3
"""After adding lessons: put each written lesson's slug on the course map (src/data/curriculum.js)
and point every lesson's Next button at the next written lesson in course order."""
import pathlib, re
ROOT = pathlib.Path(__file__).resolve().parent.parent
SLUGS = dict(x.split() for x in '''
f1 hello
f2 variables-and-types
f3 operators-and-expressions
f4 control-flow
f5 methods
f6 strings-and-text
f7 arrays-and-collections
f8 exceptions
f9 files-and-io
f10 projects-and-debugging
o1 classes-and-objects
o2 properties-and-encapsulation
o3 static-and-namespaces
o4 inheritance
o5 interfaces-and-polymorphism
o6 structs-and-enums
o7 records-and-equality
o8 generics
o9 nullability
o10 pattern-matching
o11 operators-and-conversions
a1 delegates-and-lambdas
a2 events
a3 iterators
a4 linq
a5 extension-methods
a6 collections-in-depth
a7 resource-management
a8 async-await
a9 threads-and-parallelism
a10 spans-and-memory
a11 attributes-and-reflection
a12 source-generators
a13 unsafe-and-interop
a14 testing
k1 what-dotnet-is
k2 csharp-to-il
k3 value-reference
k4 the-jit
k5 garbage-collector
k6 finalization-and-lifetime
k7 runtime-type-system
k8 compiler-lowering
k9 how-async-works
k10 memory-model-and-locks
k11 assemblies-and-loading
k12 measuring-performance
u1 unity-basics
u2 unity-performance
u3 unity-coroutines-async
u4 jobs-burst-ecs
u5 aspnet-core-apis
u6 ef-core
u7 desktop-apps
u8 shipping
'''.split('\n') if x.strip())
LES = ROOT / 'src/pages/lessons'
cur = ROOT / 'src/data/curriculum.js'
src = cur.read_text()
order = re.findall(r"\['(\w+)','((?:[^'\\]|\\.)*)'", src)
titles = dict(order)
written = [m for m, _ in order if (LES / f'{SLUGS[m]}.mdx').exists()]
# course map: set the sixth field of each module row to its slug (or null)
def fix(m):
    row = m.group(0)
    mid = re.match(r"\['(\w+)'", row).group(1)
    parts = re.match(r"(\['\w+','(?:[^'\\]|\\.)*','\w','(?:[^'\\]|\\.)*','(?:[^'\\]|\\.)*')(?:,(?:'[^']*'|null))?(,'[^']*')?\]", row)
    if not parts: raise SystemExit('cannot parse row ' + row[:60])
    slug = f"'{SLUGS[mid]}'" if mid in written else 'null'
    tail = parts.group(2) or ''
    if not tail and slug == 'null': return parts.group(1) + ']'
    return parts.group(1) + ',' + slug + tail + ']'
src = re.sub(r"\['\w+','(?:[^'\\]|\\.)*','\w','(?:[^'\\]|\\.)*','(?:[^'\\]|\\.)*'(?:,(?:'[^']*'|null))?(?:,'[^']*')?\]", fix, src)
cur.write_text(src)
# next buttons
for i, m in enumerate(written):
    p = LES / f'{SLUGS[m]}.mdx'
    t = p.read_text()
    if i + 1 < len(written):
        n = written[i + 1]
        nb = f'next:\n  href: lessons/{SLUGS[n]}/\n  label: "Next: {titles[n].replace(chr(92), "")}"\n'
    else:
        nb = 'next:\n  href: ""\n  label: "Back to the score"\n'
    t2 = re.sub(r'next:\n(?:  .*\n)+', nb, t, count=1) if 'next:\n' in t else t.replace('\n---\n', '\n' + nb + '---\n', 1)
    if t2 != t: p.write_text(t2)
print(f'{len(written)} lessons written:', ' '.join(written))
