from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'IL is a stack machine: push operands, then an instruction consumes them', size=14, weight=700, mono=False)
f.text(30, 64, 'C#:  return a * b + 1;', size=13, weight=700)
ins = [('ldarg.0', ['a']), ('ldarg.1', ['a', 'b']), ('mul', ['a*b']), ('ldc.i4.1', ['a*b', '1']), ('add', ['a*b+1']), ('ret', [])]
for i, (op, stack) in enumerate(ins):
    x = 24 + i * 142
    f.text(x + 60, 100, op, size=12.5, weight=700, anchor='middle', fill='vio')
    for j, v in enumerate(stack):
        y = 220 - j * 34
        f.rect(x + 15, y, 90, 28, fill='a', stroke='a', op=.15, r=4)
        f.text(x + 60, y + 19, v, size=12, anchor='middle')
    f.line(x + 10, 252, x + 110, 252, stroke='mute')
f.text(24, 284, 'The evaluation stack is a model for the JIT, not real memory: the JIT turns it into registers.', size=12)
f.save('k2-il')
