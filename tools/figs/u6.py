from svg import Fig
f = Fig(880, 280)
f.text(20, 28, 'EF Core turns LINQ into SQL, and rows back into tracked objects', size=14, weight=700, mono=False)
steps = [('LINQ query', 'db.Scores.Where(..)', 'a'), ('expression tree', 'not compiled code', 'k'), ('SQL', 'SELECT ... WHERE', 'o'), ('database', 'runs it, returns rows', 'line'), ('objects', 'Score instances', 'u')]
for i, (n, s, col) in enumerate(steps):
    x = 20 + i * 172
    f.box(x, 60, 150, 70, n, col=col, sub=s, size=13)
    if i: f.arrow(x - 20, 95, x - 2, 95)
f.rect(560, 160, 300, 74, fill='u', stroke='u', op=.06, dash='5 4')
f.text(574, 184, 'change tracker remembers each object;', size=12)
f.text(574, 204, 'SaveChanges() writes only what changed,', size=12)
f.text(574, 224, 'as INSERT, UPDATE and DELETE', size=12)
f.arrow(795, 132, 760, 158)
f.text(20, 184, 'A migration is C# that changes the schema.', size=12)
f.text(20, 204, 'dotnet ef migrations add, then database update.', size=12)
f.text(20, 260, 'Anything EF can\'t translate to SQL is an error, not a silent slow path (since EF Core 3).', size=12, fill='mute')
f.save('u6-ef')
