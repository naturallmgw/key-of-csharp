from svg import Fig
f = Fig(880, 290)
f.text(20, 28, 'A query is a chain of wrappers; nothing runs until something pulls', size=14, weight=700, mono=False)
stages = [('games', 'source', 'mute'), ('Where', 'deferred', 'a'), ('OrderBy', 'deferred, buffers', 'o'), ('Select', 'deferred', 'a'), ('ToList()', 'runs it now', 'k')]
for i, (n, s, col) in enumerate(stages):
    x = 24 + i * 172
    f.rect(x, 70, 148, 70, fill=col, stroke=col, op=.12)
    f.text(x + 74, 100, n, size=14, weight=700, anchor='middle')
    f.text(x + 74, 122, s, size=11, anchor='middle', fill='mute')
    if i: f.arrow(x - 24, 105, x - 2, 105)
f.path('M 790 150 C 790 200, 120 200, 100 150', stroke='vio', arrow=True, dash='5 4')
f.text(445, 214, 'pull: ToList asks Select, Select asks OrderBy, ... back to the source, one item at a time', size=11.5, anchor='middle', fill='vio')
f.text(24, 252, 'Operators that return IEnumerable<T> are deferred. Count, Sum, First, Any and ToList run the query at once.', size=12)
f.text(24, 274, 'Every new enumeration starts again from the source.', size=12)
f.save('a4-linq')
