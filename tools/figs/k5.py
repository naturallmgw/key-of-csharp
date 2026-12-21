from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'Generations: most objects die young, so collect the young ones often', size=14, weight=700, mono=False)
gens = [('gen 0', 'new objects', 'collected very often,\nin well under a millisecond', 'a', 200), ('gen 1', 'survived once', 'a buffer between\nyoung and old', 'o', 170), ('gen 2', 'long-lived', 'collected rarely;\nfull GC is the costly one', 'f', 260), ('LOH', '85,000 bytes and up', 'collected with gen 2,\nnot compacted by default', 'k', 190)]
x = 24
for n, sub, note, col, w in gens:
    f.rect(x, 64, w, 120, fill=col, stroke=col, op=.12)
    f.text(x + w / 2, 94, n, size=14, weight=700, anchor='middle')
    f.text(x + w / 2, 116, sub, size=11, anchor='middle', fill='mute')
    for j, line in enumerate(note.split('\n')): f.text(x + w / 2, 148 + j * 17, line, size=10.5, anchor='middle')
    x += w + 12
f.text(24, 226, 'Allocation is a pointer bump in gen 0. A collection marks what is reachable from roots (stack, statics, handles),', size=12)
f.text(24, 248, 'compacts survivors together, and promotes them one generation. Dead objects cost nothing to collect.', size=12)
f.text(24, 278, 'What costs time is what survives: the GC has to trace and move live objects.', size=12, weight=700)
f.save('k5-gc')
