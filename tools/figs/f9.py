from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'From objects in memory to bytes on disk and back', size=14, weight=700, mono=False)
boxes = [(20, 'objects', 'List<Note>', 'f'), (230, 'text', 'JSON string', 'o'), (440, 'bytes', 'UTF-8 stream', 'a'), (650, 'disk', 'notes.json', 'k')]
for x, top, sub, col in boxes:
    f.box(x, 60, 190, 70, top, col=col, sub=sub)
for x in (212, 422, 632):
    f.arrow(x, 86, x + 16, 86, stroke='ink'); f.arrow(x + 16, 104, x, 104, stroke='mute')
f.text(212, 160, 'JsonSerializer.Serialize', size=11.5); f.text(212, 176, 'JsonSerializer.Deserialize', size=11.5, fill='mute')
f.text(440, 160, 'StreamWriter / Reader', size=11.5); f.text(440, 176, 'encode / decode text', size=11.5, fill='mute')
f.text(650, 160, 'FileStream', size=11.5); f.text(650, 176, 'the OS reads and writes', size=11.5, fill='mute')
f.text(20, 220, 'One line does it all for small files:', size=12.5, weight=700)
f.text(20, 244, 'File.WriteAllText(path, JsonSerializer.Serialize(notes));', size=12.5)
f.text(20, 266, 'var notes = JsonSerializer.Deserialize<List<Note>>(File.ReadAllText(path));', size=12.5)
f.text(20, 290, 'Streams matter when files are big: read a line or a block at a time instead of all at once.', size=12, fill='mute')
f.save('f9-io')
