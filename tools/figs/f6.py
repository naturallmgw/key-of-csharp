from svg import Fig
f = Fig(880, 330)
f.text(20, 28, 'Strings never change. "Changing" one makes a new string; StringBuilder edits one buffer instead', size=14, weight=700, mono=False)
f.text(20, 62, 'string s = "key";  s = s + " of";  s = s + " C#";', size=12.5)
xs = [('"key"', 20, 'f'), ('"key of"', 200, 'f'), ('"key of C#"', 420, 'f')]
for i, (t, x, col) in enumerate(xs):
    f.rect(x, 80, 60 + 30 * i * 1.6, 36, fill=col, stroke=col, op=.14 if i == 2 else .06, r=6)
    f.text(x + 10, 103, t, size=12.5)
    f.text(x + 4, 134, 'garbage' if i < 2 else 's points here', size=11, fill='mute' if i < 2 else 'ink')
f.arrow(92, 98, 196, 98, stroke='mute'); f.arrow(310, 98, 416, 98, stroke='mute')
f.text(20, 160, 'Each + copies every character so far: n joins in a loop copy about n²/2 characters.', size=12, fill='mute')
f.text(20, 200, 'var sb = new StringBuilder();  sb.Append("key").Append(" of").Append(" C#");', size=12.5)
cells = list('key of C#') + [''] * 7
f.cells(20, 216, cells, w=34, col='a', hi=range(9))
f.text(20, 278, 'one growing buffer of chars; ToString() copies it out once at the end', size=12, fill='mute')
f.text(20, 306, 'Use + or $"..." for a few pieces, StringBuilder (or string.Join) inside loops.', size=12.5)
f.save('f6-strings')
