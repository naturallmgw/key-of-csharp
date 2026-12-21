from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'A generic type is a template with a type-shaped hole; T is filled in at each use', size=14, weight=700, mono=False)
f.rect(20, 50, 300, 150, fill='f', stroke='f', op=.08, r=12, dash='6 4')
f.text(36, 76, 'class Box<T>', size=13, weight=700)
f.text(48, 104, 'T value;', size=12.5); f.text(48, 128, 'T Get() => value;', size=12.5); f.text(48, 152, 'void Put(T v) => value = v;', size=12.5)
f.text(36, 184, 'where T : ... can limit what T may be', size=11, fill='mute')
uses = [('Box<int>', 'value is an int', 'a'), ('Box<string>', 'value is a string', 'o'), ('Box<Player>', 'value is a Player', 'k')]
for i, (n, d, col) in enumerate(uses):
    y = 54 + i * 52
    f.box(520, y, 220, 42, n, col=col, size=12.5)
    f.text(752, y + 26, d, size=11.5, fill='mute')
    f.arrow(322, 125, 516, y + 21, stroke='mute')
f.text(20, 240, 'One definition, checked by the compiler for every T:', size=12.5, weight=700)
f.text(20, 264, 'Box<int> b = new(); b.Put("hi");  is a compile error, not a crash at run time', size=12.5)
f.save('o8-generics')
