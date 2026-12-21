from svg import Fig
f = Fig(880, 330)
f.text(20, 28, 'How C# reads  total = price + price * tip / 100 > limit ? 1 : 0', size=14, weight=700, mono=False)
levels = [('primary', 'x.y  f(x)  a[i]  x++  new', 'f'), ('unary', '+x  -x  !x  ++x  (int)x', 'f'),
          ('multiplicative', '*  /  %', 'o'), ('additive', '+  -', 'o'), ('relational', '<  >  <=  >=  is  as', 'a'),
          ('equality', '==  !=', 'a'), ('logical AND', '&&', 'k'), ('logical OR', '||', 'k'),
          ('null-coalescing', '??', 'u'), ('conditional', '?:', 'u'), ('assignment', '=  +=  -=  ??=  =>', 'mute')]
for i, (name, ops, col) in enumerate(levels):
    y = 46 + i * 24
    w = 520 - i * 30
    f.rect(20, y, w, 20, fill=col, stroke=col, op=.16, r=4)
    f.text(30, y + 14.5, name, size=11.5, weight=700)
    f.text(170, y + 14.5, ops, size=11.5)
f.text(560, 70, 'binds tighter', size=12, fill='mute')
f.arrow(600, 80, 600, 300, stroke='mute')
f.text(560, 318, 'binds looser', size=12, fill='mute')
f.text(640, 120, 'price * tip / 100', size=12.5)
f.text(640, 140, 'is worked out first,', size=12, fill='mute')
f.text(640, 170, 'then  price + ...', size=12.5)
f.text(640, 200, 'then  ... > limit', size=12.5)
f.text(640, 230, 'then  ? 1 : 0', size=12.5)
f.text(640, 260, 'then  total = ...', size=12.5)
f.text(640, 296, 'Not sure? Add brackets.', size=12, fill='mute')
f.save('f3-precedence')
