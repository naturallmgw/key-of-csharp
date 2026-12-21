from svg import Fig
f = Fig(880, 330)
f.text(20, 28, 'Calling a method: the argument is copied in, unless you pass the variable itself with ref or out', size=14, weight=700, mono=False)
# left: by value
f.text(20, 64, 'Double(score)', size=13, weight=700); f.text(170, 64, 'by value: a copy', size=12, fill='mute')
f.rect(20, 80, 180, 90, fill='f', stroke='f', op=.08); f.text(32, 100, 'Main', size=12, fill='mute')
f.cells(40, 116, ['10'], w=60, col='f'); f.text(110, 138, 'score', size=12)
f.rect(240, 80, 180, 90, fill='o', stroke='o', op=.08); f.text(252, 100, 'Double', size=12, fill='mute')
f.cells(260, 116, ['10 → 20'], w=100, col='o'); f.text(370, 138, 'n', size=12)
f.arrow(102, 112, 258, 112, stroke='mute'); f.text(140, 106, 'copy', size=11, fill='mute')
f.text(20, 196, 'score is still 10 afterwards', size=12)
# right: by ref
f.text(470, 64, 'Double(ref score)', size=13, weight=700); f.text(640, 64, 'by reference: an alias', size=12, fill='mute')
f.rect(470, 80, 180, 90, fill='f', stroke='f', op=.08); f.text(482, 100, 'Main', size=12, fill='mute')
f.cells(490, 116, ['10 → 20'], w=100, col='f'); f.text(596, 138, 'score', size=12)
f.rect(690, 80, 170, 90, fill='a', stroke='a', op=.08); f.text(702, 100, 'Double', size=12, fill='mute')
f.text(712, 138, 'ref n', size=12.5, weight=700)
f.path('M710 132 C 660 120 640 150 594 136', stroke='a', sw=2, arrow=True)
f.text(470, 196, 'score is 20 afterwards: n was another name for it', size=12)
rows = [('in', 'read-only reference: no copy, no changes'), ('ref', 'the method may read and change the caller\'s variable'),
        ('out', 'the method must assign it before returning (TryParse)'), ('params', 'any number of arguments arrive as an array')]
for i, (k, d) in enumerate(rows):
    f.text(20, 236 + i * 22, k, size=12.5, weight=700, fill='vio'); f.text(90, 236 + i * 22, d, size=12.5)
f.save('f5-params')
