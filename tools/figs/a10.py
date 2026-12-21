from svg import Fig
f = Fig(880, 260)
f.text(20, 28, 'A span is a window onto memory that already exists: no copy', size=14, weight=700, mono=False)
txt = 'ana,42,Dhaka'
f.cells(40, 70, list(txt), w=40, h=38, col='a', hi=(4, 5))
f.text(40, 64, 'string line (one allocation)', size=11.5, fill='mute')
f.path('M 200 112 L 200 140 L 240 140 L 240 112', stroke='o', sw=2)
f.text(220, 160, 'line.AsSpan(4, 2)', size=12, anchor='middle', fill='o')
f.text(220, 180, 'points at "42", allocates nothing', size=11, anchor='middle', fill='mute')
f.text(560, 100, 'line.Substring(4, 2)', size=12, fill='bad')
f.text(560, 120, 'copies "42" into a new string', size=11, fill='mute')
f.text(40, 232, 'Span<T> works over arrays, strings, stackalloc memory and native memory, with bounds checks.', size=12)
f.save('a10-spans')
