from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'count++ is three steps, and two threads can interleave them', size=14, weight=700, mono=False)
f.text(60, 64, 'thread 1', size=12.5, weight=700); f.text(330, 64, 'thread 2', size=12.5, weight=700); f.text(600, 64, 'count in memory', size=12.5, weight=700)
steps = [('read count (5)', '', '5'), ('', 'read count (5)', '5'), ('add 1 -> 6', '', '5'), ('', 'add 1 -> 6', '5'), ('write 6', '', '6'), ('', 'write 6', '6  (should be 7)')]
for i, (a, b, m) in enumerate(steps):
    y = 80 + i * 28
    if a: f.rect(50, y, 220, 22, fill='a', stroke='a', op=.12, r=4); f.text(60, y + 16, a, size=11.5)
    if b: f.rect(320, y, 220, 22, fill='o', stroke='o', op=.12, r=4); f.text(330, y + 16, b, size=11.5)
    f.text(600, y + 16, m, size=11.5, fill='bad' if 'should' in m else 'ink')
f.text(24, 268, 'One update is lost. lock or Interlocked.Increment makes the three steps happen as one.', size=12)
f.save('a9-race')
