from svg import Fig
f = Fig(880, 280)
f.text(20, 28, 'A source generator is your code running inside the compiler', size=14, weight=700, mono=False)
stages = [('your .cs files', 'mute'), ('parse: syntax trees', 'a'), ('bind: semantic model', 'a'), ('generators add .cs', 'o'), ('compile to IL', 'k')]
for i, (n, col) in enumerate(stages):
    x = 20 + i * 172
    f.rect(x, 70, 150, 56, fill=col, stroke=col, op=.12)
    f.text(x + 75, 103, n, size=12, anchor='middle', weight=700)
    if i: f.arrow(x - 20, 98, x - 2, 98)
f.path('M 620 130 C 620 190, 500 190, 380 130', stroke='o', arrow=True, dash='5 4')
f.text(500, 200, 'new code is fed back in and compiled with yours', size=11.5, anchor='middle', fill='o')
f.text(20, 240, 'Generators can only add files, never change yours. Analyzers read the same trees and report warnings.', size=12)
f.text(20, 262, 'Work that reflection does at run time, a generator can do once at build time.', size=12)
f.save('a12-generators')
