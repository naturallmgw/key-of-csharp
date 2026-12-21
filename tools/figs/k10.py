from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'Each core has its own cache; barriers decide when writes become visible', size=14, weight=700, mono=False)
for i, (n, col) in enumerate([('core 1', 'a'), ('core 2', 'o')]):
    x = 60 + i * 420
    f.rect(x, 60, 300, 60, fill=col, stroke=col, op=.14); f.text(x + 150, 96, n + ' registers', size=13, weight=700, anchor='middle')
    f.rect(x, 130, 300, 50, fill=col, stroke=col, op=.08); f.text(x + 150, 160, 'L1 / L2 cache', size=12, anchor='middle')
    f.arrow(x + 150, 182, x + 150 + (210 - 150 - i * 420 + 300 if False else 0), 210)
f.rect(60, 212, 720, 40, fill='k', stroke='k', op=.12); f.text(420, 237, 'main memory (and shared L3)', size=12.5, anchor='middle')
f.text(24, 280, 'lock, Interlocked and Volatile add barriers: writes before them are visible to other cores after them.', size=12)
f.save('k10-memory-model')
