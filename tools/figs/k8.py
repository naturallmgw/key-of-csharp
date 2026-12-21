from svg import Fig
f = Fig(880, 290)
f.text(20, 28, 'Lowering: the compiler rewrites high-level C# into plainer C# before emitting IL', size=14, weight=700, mono=False)
pairs = [('foreach (var x in list)', 'var e = list.GetEnumerator(); while (e.MoveNext()) ...'), ('using var f = Open();', 'try { ... } finally { f?.Dispose(); }'), ('x => x * factor', 'class <>c__DisplayClass { int factor; int <M>b__0(int x) }'), ('$"{a} + {b}"', 'DefaultInterpolatedStringHandler h; h.AppendFormatted(a); ...'), ('record Point(int X, int Y)', 'class Point : IEquatable<Point> { Equals, GetHashCode, ToString, <Clone>$ ... }')]
for i, (a, b) in enumerate(pairs):
    y = 56 + i * 44
    f.rect(16, y, 848, 36, fill='a' if i % 2 == 0 else 'o', stroke='none', op=.07, r=6)
    f.text(28, y + 23, a, size=12, weight=700); f.text(300, y + 23, b, size=11, fill='vio')
f.text(20, 280, 'None of this is magic: every feature becomes ordinary classes, fields and method calls.', size=12)
f.save('k8-lowering')
