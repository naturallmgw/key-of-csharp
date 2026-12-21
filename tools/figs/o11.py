from svg import Fig
f = Fig(880, 300)
f.text(20, 28, 'Operators are methods with symbols for names', size=14, weight=700, mono=False)
rows = [('a + b', 'Money.op_Addition(a, b)', 'public static Money operator +(Money a, Money b)'),
        ('a == b', 'Money.op_Equality(a, b)', 'public static bool operator ==(Money a, Money b)'),
        ('grid[2, 3]', 'grid.get_Item(2, 3)', 'public Cell this[int row, int col] { get; set; }'),
        ('(decimal)m', 'Money.op_Explicit(m)', 'public static explicit operator decimal(Money m)'),
        ('var (x, y) = p', 'p.Deconstruct(out x, out y)', 'public void Deconstruct(out double x, out double y)')]
f.text(20, 60, 'you write', size=11.5, fill='mute'); f.text(170, 60, 'the compiler calls', size=11.5, fill='mute'); f.text(420, 60, 'which you declare as', size=11.5, fill='mute')
for i, (a, b, c) in enumerate(rows):
    y = 80 + i * 40
    f.rect(16, y, 846, 32, fill='o' if i % 2 == 0 else 'a', stroke='none', op=.07, r=6)
    f.text(24, y + 21, a, size=12.5, weight=700); f.text(170, y + 21, b, size=11.5, fill='vio'); f.text(420, y + 21, c, size=11)
f.text(20, 292, 'Overload an operator only when its meaning is obvious: + on Money, never + on a Customer.', size=12)
f.save('o11-operators')
