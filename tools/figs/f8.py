from svg import Fig
f = Fig(880, 340)
f.text(20, 28, 'A thrown exception climbs the call stack until a matching catch is found; finally blocks run on the way', size=14, weight=700, mono=False)
frames = [('Main', 'try { LoadGame(); } catch (FormatException e) { ... }', 'a', 'caught here'),
          ('LoadGame', 'try { ReadSave(path); } finally { CloseLog(); }', 'k', 'finally runs, keeps climbing'),
          ('ReadSave', 'int level = int.Parse(text);', 'o', 'no try: passes it up'),
          ('int.Parse', 'throw new FormatException(...)', 'bad', 'thrown here')]
for i, (name, code, col, note) in enumerate(frames):
    y = 50 + i * 62
    f.rect(60, y, 560, 48, fill=col, stroke=col, op=.10, r=8)
    f.text(76, y + 20, name, size=12.5, weight=700)
    f.text(76, y + 38, code, size=11.5)
    f.text(640, y + 30, note, size=12, fill='ink' if i in (0, 3) else 'mute')
f.path('M40 278 L40 74', stroke='bad', sw=2.5, arrow=True)
f.text(20, 318, 'No catch anywhere? The program stops and prints the exception and its stack trace.', size=12.5)
f.save('f8-exceptions')
