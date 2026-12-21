from svg import Fig
f = Fig(880, 310)
f.text(20, 28, 'The compiler tracks, line by line, whether each variable might be null', size=14, weight=700, mono=False)
rows = [('string? name = Find(id);', 'maybe null', 'o'), ('name.Length', 'warning CS8602: possible null', 'bad'),
        ('if (name is null) return;', 'check', 'a'), ('name.Length', 'not null here: no warning', 'ok'),
        ('string s = name ?? "anon";', 'never null', 'ok')]
for i, (code, state, col) in enumerate(rows):
    y = 54 + i * 44
    f.text(30, y + 22, code, size=13)
    f.rect(400, y + 4, 300, 28, fill=col, stroke=col, op=.14, r=6)
    f.text(414, y + 23, state, size=12)
f.path('M380 58 L380 270', stroke='mute', dash='4 4')
f.text(720, 80, 'null-state', size=12, fill='mute'); f.text(720, 96, 'as the compiler', size=12, fill='mute'); f.text(720, 112, 'sees it', size=12, fill='mute')
f.text(20, 296, 'string means "never null". string? means "might be null". The checks cost nothing at run time.', size=12)
f.save('o9-nullability')
