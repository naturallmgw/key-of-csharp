from svg import Fig
f = Fig(880, 280)
f.text(20, 28, 'An object with a finalizer takes the long way out', size=14, weight=700, mono=False)
steps = [('allocated', 'registered in the\nfinalization list', 'a'), ('unreachable', 'GC finds it dead, but\nmoves it to the f-reachable queue', 'o'), ('finalizer thread', 'runs ~Finalize(),\nsome time later', 'f'), ('next GC', 'only now is the\nmemory reclaimed', 'k')]
for i, (n, sub, col) in enumerate(steps):
    x = 24 + i * 215
    f.rect(x, 64, 190, 120, fill=col, stroke=col, op=.12)
    f.text(x + 95, 94, n, size=13.5, weight=700, anchor='middle')
    for j, line in enumerate(sub.split('\n')): f.text(x + 95, 128 + j * 18, line, size=10.5, anchor='middle', fill='mute')
    if i: f.arrow(x - 25, 124, x - 2, 124)
f.text(24, 226, 'Dispose plus GC.SuppressFinalize skips all of this: the object dies in one collection like any other.', size=12)
f.text(24, 250, 'Weak references let you point at an object without keeping it alive.', size=12)
f.save('k6-finalization')
