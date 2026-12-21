from svg import Fig
f = Fig(880, 330)
f.text(20, 28, 'Inheritance: a derived class is a base class, plus more', size=14, weight=700, mono=False)
f.box(330, 50, 220, 70, 'object', col='mute', sub='ToString  Equals  GetHashCode')
f.box(330, 150, 220, 70, 'abstract class Shape', col='o', sub='Name   abstract Area()   virtual Describe()')
for i, (n, sub) in enumerate([('Circle', 'Radius   override Area()'), ('Rectangle', 'W, H   override Area()'), ('Triangle', 'Base, Height   override Area()')]):
    x = 40 + i * 280
    f.box(x, 250, 240, 62, n, col='a', sub=sub)
    f.arrow(x + 120, 248, 440, 224, stroke='ink')
f.arrow(440, 148, 440, 124, stroke='ink')
f.text(600, 78, 'every class derives from object,', size=11.5, fill='mute'); f.text(600, 94, 'directly or through its base', size=11.5, fill='mute')
f.text(600, 176, 'List<Shape> can hold all three;', size=11.5, fill='mute'); f.text(600, 192, 'shape.Area() calls the right one', size=11.5, fill='mute')
f.save('o4-inheritance')
