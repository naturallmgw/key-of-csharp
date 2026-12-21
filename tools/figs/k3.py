from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'A value is the data; a reference is an arrow to data on the heap', size=14, weight=700, mono=False)
f.text(30, 62, 'stack frame of Main', size=12, fill='mute')
f.rect(24, 70, 260, 190, fill='a', stroke='a', op=.08)
rows = [('int n', '42'), ('Point p (struct)', 'X=1 Y=2'), ('Player pl', 'ref'), ('object o = n', 'ref')]
for i, (n, v) in enumerate(rows):
    y = 84 + i * 42
    f.text(36, y + 20, n, size=12)
    f.rect(180, y, 92, 30, fill='a', stroke='a', op=.18, r=4); f.text(226, y + 20, v, size=11.5, anchor='middle')
f.text(420, 62, 'managed heap', size=12, fill='mute')
f.rect(410, 70, 450, 190, fill='o', stroke='o', op=.06)
f.rect(430, 90, 300, 62, fill='o', stroke='o', op=.16, r=6)
f.text(442, 112, 'Player object', size=12, weight=700); f.text(442, 136, 'header | MT ptr | Name | Hp', size=11.5)
f.rect(430, 178, 300, 62, fill='k', stroke='k', op=.16, r=6)
f.text(442, 200, 'boxed int', size=12, weight=700); f.text(442, 224, 'header | MT ptr | 42', size=11.5)
f.arrow(272, 183, 428, 121); f.arrow(272, 225, 428, 209)
f.text(24, 288, 'Copying a struct copies the data. Copying a reference copies the arrow. Boxing copies a value onto the heap.', size=12)
f.save('k3-memory')
