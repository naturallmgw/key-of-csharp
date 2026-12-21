from svg import Fig
f = Fig(880, 400)
f.text(20, 28, 'Every built-in type is a fixed number of bytes, and the type decides what those bytes mean', size=14, weight=700, mono=False)
rows = [('byte', 1, '0 to 255', 'f'), ('short', 2, '±32 thousand', 'f'), ('int', 4, '±2.1 billion', 'f'), ('long', 8, '±9.2 × 10^18', 'f'),
        ('float', 4, '~7 digits, binary', 'o'), ('double', 8, '~15-16 digits, binary', 'o'), ('decimal', 16, '28-29 digits, base ten', 'a'),
        ('bool', 1, 'true or false', 'k'), ('char', 2, 'one UTF-16 unit', 'k')]
x0, unit = 110, 30
for i, (name, b, rng, col) in enumerate(rows):
    y = 52 + i * 34
    f.text(x0 - 12, y + 19, name, size=13, anchor='end', weight=700)
    for k in range(b):
        f.rect(x0 + k * unit, y, unit - 4, 26, fill=col, stroke=col, op=.18, r=4)
    f.text(x0 + b * unit + 8, y + 18, f'{b} byte' + ('s' if b > 1 else ''), size=11.5, fill='mute')
    f.text(x0 + 16 * unit + 64, y + 18, rng, size=12)
f.text(20, 372, 'string', size=13, weight=700)
f.rect(x0, 356, unit * 2 - 4, 26, fill='u', stroke='u', op=.18, r=4)
f.text(x0 + unit * 2 + 8, 374, 'a reference (8 bytes) to text stored on the heap, any length', size=11.5, fill='mute')
f.text(x0 + 16 * unit + 64, 34 + 8, 'holds', size=11, fill='mute')
f.save('f2-types')
