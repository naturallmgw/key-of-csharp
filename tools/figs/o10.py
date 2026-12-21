from svg import Fig
f = Fig(880, 330)
f.text(20, 28, 'A pattern asks a question about a value\'s shape; the first arm that matches wins', size=14, weight=700, mono=False)
f.text(20, 62, 'string reply = shape switch', size=13, weight=700); f.text(20, 82, '{', size=13)
arms = [('Circle { Radius: 0 }', 'property pattern', 'f'), ('Circle c', 'type pattern + variable', 'o'),
        ('Rect (var w, var h) when w == h', 'positional + guard', 'a'), ('Rect { Width: > 100 }', 'relational', 'k'),
        ('null', 'constant', 'u'), ('_', 'discard: anything else', 'mute')]
for i, (p, kind, col) in enumerate(arms):
    y = 96 + i * 32
    f.rect(40, y, 330, 26, fill=col, stroke=col, op=.12, r=5)
    f.text(52, y + 18, p + '  => ...,', size=12)
    f.text(390, y + 18, kind, size=11.5, fill='mute')
f.text(20, 304, '};', size=13)
f.arrow(560, 104, 560, 280, stroke='mute'); f.text(575, 190, 'tried top to bottom', size=11.5, fill='mute')
f.text(640, 110, 'and  or  not', size=12.5, weight=700); f.text(640, 130, 'combine patterns', size=11.5, fill='mute')
f.text(640, 170, '[1, 2, .. var rest]', size=12.5, weight=700); f.text(640, 190, 'list patterns', size=11.5, fill='mute')
f.text(640, 230, 'x is not null', size=12.5, weight=700); f.text(640, 250, 'patterns work with is too', size=11.5, fill='mute')
f.save('o10-patterns')
